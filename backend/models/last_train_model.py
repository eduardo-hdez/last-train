# Game model. Each step() is one phase: a player's turn or the end of turn.

from mesa import Model
from mesa.datacollection import DataCollector

import config
from models.board import Board
from models.friend_agent import FriendAgent, RandomAgent
from models.hazard import Hazard
from models.poi import POI, POIState
from models.role import DEFAULT_ROLES
from models.wall import Wall

PHASE_TURN = "turno"
PHASE_END_OF_TURN = "fin de turno"

STRATEGIES = ("roles", "random")
# Fixed first fights, from the printed board: top left, top right and bottom right rooms
INITIAL_FIGHTS = [(2, 2), (3, 5), (6, 4)]
# Outcome -> (Result, Reason) for the data collector
OUTCOME_SUMMARY = {
    None: (None, None),
    "victoria": ("win", "rescued"),
    "derrota: perdidos": ("lose", "lost"),
    "derrota: colapso": ("lose", "collapse"),
    "tiempo": ("lose", "timeout"),
}


class LastTrainModel(Model):
    def __init__(self, num_players=config.NUM_PLAYERS, strategy="roles", roles=None,
                 ap_per_turn=config.AP_PER_TURN, ap_max_saved=config.AP_MAX_SAVED,
                 start_fights=len(INITIAL_FIGHTS), pois_in_play=config.POIS_IN_PLAY,
                 damage_limit=config.DAMAGE_LIMIT, dice_rolls_per_turn=config.DICE_ROLLS_PER_TURN,
                 max_turns=1200, rng=None):
        super().__init__(rng=rng)  # Seeded so games can be repeated
        if strategy not in STRATEGIES:
            raise ValueError(f"strategy must be one of {STRATEGIES}")
        self.board = Board()
        self.num_players = num_players
        self.strategy = strategy
        self.ap_per_turn = ap_per_turn
        self.ap_max_saved = ap_max_saved
        self.start_fights = start_fights
        self.pois_target = pois_in_play
        self.damage_limit = damage_limit
        self.dice_rolls_per_turn = dice_rolls_per_turn
        self.max_turns = max_turns
        self.phase = PHASE_TURN
        self.current = 0  # Current player
        self.turns = 0  # Completed turns
        self.damage = 0
        self.rescued = 0
        self.lost = 0
        self.outcome = None  # One of: "victoria", "derrota: perdidos", "derrota: colapso", "tiempo"
        self.claims = {}  # Target of each player

        self.poi_pool = ([POI(is_drunk=True) for _ in range(config.DRUNK_POIS)]
                         + [POI(is_drunk=False) for _ in range(config.FALSE_ALARM_POIS)])
        self.random.shuffle(self.poi_pool)

        roles = roles or DEFAULT_ROLES
        starts = self.random.sample(self.board.street_cells, num_players)  # Everyone starts on the street
        if strategy == "random":
            self.players = [RandomAgent(self, starts[i]) for i in range(num_players)]
        else:
            self.players = [FriendAgent(self, roles[i % len(roles)], starts[i]) for i in range(num_players)]

        self.place_initial_fights()
        self.refill_pois()
        self.current_player().start_turn()

        self.datacollector = DataCollector(
            model_reporters={
                "Round": lambda m: m.turns // m.num_players,  # Every player played once
                "Rescued": "rescued",
                "Lost": "lost",
                "Damage": "damage",
                "Fights": lambda m: int((m.board.hazard == Hazard.FIGHT).sum()),
                "Disorders": lambda m: int((m.board.hazard == Hazard.DISORDER).sum()),
                "Result": lambda m: OUTCOME_SUMMARY[m.outcome][0],
                "Reason": lambda m: OUTCOME_SUMMARY[m.outcome][1],
                "Win": lambda m: m.outcome == "victoria",
            },
            agent_reporters={
                "Role": lambda a: a.role.value if a.role else "Aleatorio",
                "APSpent": "ap_spent",
                "APWasted": "ap_wasted",
                "Moves": "moves",
                "CarryMoves": "carry_moves",
                "RevealsDrunk": "reveals_drunk",
                "RevealsFalse": "reveals_false",
                "Rescues": "rescued",  # Not "Rescued": batch_run rows would overwrite the game's total
                "Calms": "calms",
                "DoorsUsed": "doors_used",
                "WallsPushed": "walls_pushed",
                "Knockouts": "knockouts",
                "LostCarrying": "lost",
                "Efficiency": lambda a: a.efficiency(),
            },
        )
        self.datacollector.collect(self)

    def place_initial_fights(self):
        # Like place_initial_fires from BoardGameSimulation, but in our play zone. Extra fights go to random cells
        free = [c for c in self.board.zone_cells if c not in INITIAL_FIGHTS]
        cells = INITIAL_FIGHTS[:self.start_fights] + self.random.sample(free, max(0, self.start_fights - len(INITIAL_FIGHTS)))
        for cell in cells:
            self.board.hazard[cell] = Hazard.FIGHT

    def current_player(self):
        return self.players[self.current]

    def step(self):
        for player in self.players:
            player.path = []
        if self.phase == PHASE_TURN:
            self.current_player().take_turn()
            self.phase = PHASE_END_OF_TURN
        else:
            self.end_of_turn()
            self.turns += 1
            self.current = (self.current + 1) % len(self.players)
            self.phase = PHASE_TURN
            if self.running and self.turns >= self.max_turns:
                self.finish("tiempo")
            if self.running:
                self.current_player().start_turn()
        self.datacollector.collect(self)

    def end_of_turn(self):
        for _ in range(self.dice_rolls_per_turn):
            self.roll_hazard_die()
        if not self.running:  # An explosion may have caused a collapse
            return
        self.spread_contagion()
        self.apply_consequences()
        if self.running:
            self.refill_pois()

    def roll_hazard_die(self):
        # Empty -> disorder -> fight -> explosion
        cell = self.random.choice(self.board.zone_cells)
        if self.board.hazard[cell] == Hazard.FIGHT:
            self.explode(cell)
        else:
            self.board.hazard[cell] += 1

    def explode(self, cell):
        # The blast goes through fights and stops at the first cell without a fight, wall or door
        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            current = cell
            while True:
                nxt = (current[0] + dr, current[1] + dc)
                if nxt not in self.board.neighbors(current):
                    break  # Off the board
                if self.board.wall(current, nxt) != Wall.NONE:
                    self.board.damage_wall(current, nxt)
                    self.add_damage(1)
                    break
                if self.board.is_street(nxt):
                    break  # Fights don't reach the street
                if not self.board.is_fight(nxt):
                    self.board.hazard[nxt] = Hazard.FIGHT
                    break
                current = nxt

    def spread_contagion(self):
        # Disorder next to a fight becomes a fight (flashover)
        while True:
            to_fight = [cell for cell in self.board.zone_cells
                        if self.board.hazard[cell] == Hazard.DISORDER
                        and any(self.board.is_fight(n) and self.board.is_passable(cell, n)
                                for n in self.board.neighbors(cell))]
            if not to_fight:
                return
            for cell in to_fight:
                self.board.hazard[cell] = Hazard.FIGHT

    def apply_consequences(self):
        # Players in a fight are knocked out, POIs in a fight are lost
        for player in self.players:
            if self.board.is_fight(player.pos):
                self.knock_out(player)
        for cell in [c for c in self.board.pois if self.board.is_fight(c)]:
            self.lose(self.board.pois.pop(cell))
        self.check_end()

    def knock_out(self, player):
        player.knockouts += 1
        if player.carrying:
            self.lose(player.carrying)
            player.lost += 1
            player.carrying = None
        r, c = player.pos
        player.pos = min(self.board.street_cells, key=lambda s: (abs(s[0] - r) + abs(s[1] - c), s))
        player.path.append((player.pos, player.ap))  # Unity shows it as a jump, not a walk

    def refill_pois(self):
        # Refill POIs up to 3; a new POI clears its cell
        while self.pois_in_play() < self.pois_target and self.poi_pool:
            free = [c for c in self.board.zone_cells if c not in self.board.pois]
            if not free:
                return
            cell = self.random.choice(free)
            self.board.pois[cell] = self.poi_pool.pop()
            self.board.hazard[cell] = Hazard.EMPTY
            if any(p.pos == cell for p in self.players):
                self.reveal(cell)

    def collapse(self):
        # All POIs are lost and the game ends
        for cell in list(self.board.pois):
            self.lose(self.board.pois.pop(cell))
        for player in self.players:
            if player.carrying:
                self.lose(player.carrying)
                player.lost += 1
                player.carrying = None
        self.finish("derrota: colapso")

    def add_damage(self, amount):
        self.damage += amount
        if self.damage >= self.damage_limit and self.running:
            self.collapse()

    def reveal(self, cell):
        poi = self.board.pois[cell]
        if poi.is_drunk:
            poi.state = POIState.WAITING
        else:
            del self.board.pois[cell]  # False alarm

    def rescue(self, poi, player):
        poi.state = POIState.ON_TRAIN
        self.rescued += 1
        player.rescued += 1
        self.check_end()  # Can win in the middle of a turn

    def lose(self, poi):
        poi.state = POIState.LOST
        if poi.is_drunk:
            self.lost += 1

    def claimed_targets(self, exclude):
        return {cell for pid, cell in self.claims.items() if pid != exclude.unique_id}

    def pois_in_play(self):
        return len(self.board.pois) + sum(1 for p in self.players if p.carrying)

    def check_end(self):
        if self.rescued >= config.RESCUE_GOAL:
            self.finish("victoria")
        elif self.lost >= config.LOST_LIMIT:
            self.finish("derrota: perdidos")

    def finish(self, outcome):
        self.outcome = outcome
        self.running = False
