# Player agent

from mesa import Agent

import config
from models.hazard import Hazard
from models.pathfinding import INF, build_path, dijkstra, nearest_street
from models.poi import POIState
from models.role import Goal, goal_weight
from models.wall import Wall


class Plan:
    def __init__(self, goal, target, path):
        self.goal = goal
        self.target = target  # Target cell
        self.path = path  # Cells left to walk


class FriendAgent(Agent):
    def __init__(self, model, role, pos):
        super().__init__(model)
        self.board = model.board
        self.role = role
        self.pos = pos
        self.ap = 0
        self.carrying = None
        self.path = []  # (cell, AP left) entered during the current step, for Unity to animate
        # Metrics
        self.ap_spent = 0
        self.ap_wasted = 0  # AP over the max that could be saved
        self.moves = 0
        self.carry_moves = 0
        self.reveals_drunk = 0
        self.reveals_false = 0
        self.rescued = 0
        self.calms = 0
        self.doors_used = 0
        self.walls_pushed = 0
        self.knockouts = 0
        self.lost = 0  # Drunks lost while carrying them

    def efficiency(self):
        return self.rescued / self.ap_spent if self.ap_spent else 0

    def start_turn(self):
        # AP arrive when the turn starts, before acting, so Unity can show them on the player in turn
        saved = min(self.ap, self.model.ap_max_saved)
        self.ap_wasted += self.ap - saved
        self.ap = saved + self.model.ap_per_turn

    def take_turn(self):
        while self.ap > 0 and self.model.running:
            if not self.act():
                break
        # At the end, so it doesn't open and close the same door
        self.close_doors_against_contagion()

    def act(self):
        self.model.claims.pop(self.unique_id, None)  # Replan on every action
        # Can't end the turn in a fight
        if self.board.is_fight(self.pos):
            return self.calm(self.pos)

        if self.carrying:
            return self.carry_towards_street()

        poi = self.board.pois.get(self.pos)
        if poi and poi.state == POIState.HIDDEN:  # A new POI landed here
            self.reveal(self.pos)
            return True
        if poi and poi.state == POIState.WAITING:
            self.pick_up(poi)
            return True

        plan = self.choose_plan()
        if plan is None:
            return False
        if plan.goal is Goal.CONTAIN and not plan.path:
            return self.calm(plan.target)
        return self.move_one_step(plan.path)

    def choose_plan(self):
        # Dijkstra cost times the role weight, lowest wins
        dist, prev = dijkstra(self.board, self.pos)
        claimed = self.model.claimed_targets(exclude=self)
        options = []

        def add(goal, target, cost, stand):
            if cost == INF:
                return
            score = cost * goal_weight(self.role, goal, self.model.damage, self.model.lost, self.model.damage_limit)
            if target in claimed:  # Another player is already going there
                score *= config.CLAIMED_TARGET_PENALTY
            options.append((score, target, Plan(goal, target, build_path(prev, self.pos, stand))))

        for cell, poi in self.board.pois.items():
            if cell not in dist:
                continue
            if poi.state == POIState.HIDDEN:
                add(Goal.REVEAL, cell, dist[cell], cell)
            elif poi.state == POIState.WAITING:
                # Walk there + carry back
                _, return_cost, _ = nearest_street(self.board, cell, carrying=True)
                add(Goal.RESCUE, cell, dist[cell] + return_cost, cell)

        for cell in self.board.zone_cells:
            if self.board.hazard[cell] == Hazard.EMPTY:
                continue
            # Can be calmed from the same cell or a neighbor
            stands = [cell] + [n for n in self.board.neighbors(cell) if self.board.is_passable(cell, n)]
            stand = min(stands, key=lambda s: (dist.get(s, INF), s))
            add(Goal.CONTAIN, cell, dist.get(stand, INF) + config.COST_CALM, stand)

        if not options:
            return None
        _, target, plan = min(options, key=lambda option: (option[0], option[1]))
        self.model.claims[self.unique_id] = target
        return plan

    def spend(self, cost):
        self.ap -= cost
        self.ap_spent += cost

    def move_one_step(self, path):
        # Move one cell, or open the door / push the wall in the way
        if not path:
            return False
        nxt = path[0]

        if self.board.blocks(self.pos, nxt):
            is_door = self.board.is_door(self.pos, nxt)
            cost = config.COST_DOOR if is_door else config.COST_PUSH_WALL
            if self.ap < cost:
                return False
            self.spend(cost)
            if is_door:
                self.board.set_wall(self.pos, nxt, Wall.DOOR_OPEN)
                self.doors_used += 1
            else:
                self.board.damage_wall(self.pos, nxt)  # Pushing a wall adds damage
                self.walls_pushed += 1
                self.model.add_damage(1)
            return True

        if self.carrying:
            cost = config.COST_CARRY
        else:
            cost = config.COST_WALK_FIGHT if self.board.is_fight(nxt) else config.COST_WALK
        # Entering a fight needs AP left to calm it
        reserve = config.COST_CALM if self.board.is_fight(nxt) else 0
        if self.ap < cost + reserve:
            return False
        self.spend(cost)
        self.moves += 1
        if self.carrying:
            self.carry_moves += 1
        self.enter(nxt)
        return True

    def close_doors_against_contagion(self):
        # Close doors between a fight and a disorder to stop the spread
        for nxt in self.board.neighbors(self.pos):
            if self.ap < config.COST_DOOR:
                return
            if self.board.wall(self.pos, nxt) != Wall.DOOR_OPEN:
                continue
            if {self.board.hazard[self.pos], self.board.hazard[nxt]} == {Hazard.FIGHT, Hazard.DISORDER}:
                self.spend(config.COST_DOOR)
                self.board.set_wall(self.pos, nxt, Wall.DOOR_CLOSED)
                self.doors_used += 1

    def enter(self, cell):
        self.pos = cell
        self.path.append((cell, self.ap))
        if self.carrying and self.board.is_street(cell):
            self.model.rescue(self.carrying, self)
            self.carrying = None
            return
        poi = self.board.pois.get(cell)
        if poi and poi.state == POIState.HIDDEN:  # Revealing costs 0 AP
            self.reveal(cell)

    def reveal(self, cell):
        if self.board.pois[cell].is_drunk:
            self.reveals_drunk += 1
        else:
            self.reveals_false += 1
        self.model.reveal(cell)

    def pick_up(self, poi):
        del self.board.pois[self.pos]
        poi.state = POIState.CARRIED
        self.carrying = poi

    def carry_towards_street(self):
        street, cost, prev = nearest_street(self.board, self.pos, carrying=True)
        if cost == INF:
            # No path without fights, calm a neighbor
            for n in self.board.neighbors(self.pos):
                if self.board.is_fight(n) and self.board.is_passable(self.pos, n):
                    return self.calm(n)
            return False
        return self.move_one_step(build_path(prev, self.pos, street))

    def calm(self, cell):
        # Fight: remove it (2 AP) or turn it into disorder (1 AP). Disorder: clear it (1 AP)
        if self.board.is_fight(cell) and self.ap >= config.COST_REMOVE_FIGHT:
            self.spend(config.COST_REMOVE_FIGHT)
            self.board.hazard[cell] = Hazard.EMPTY
            self.calms += 1
            return True
        if self.ap < config.COST_CALM:
            return False
        self.spend(config.COST_CALM)
        self.calms += 1
        self.board.hazard[cell] -= 1
        return True


class RandomAgent(FriendAgent):
    # Baseline with no role and no Dijkstra: it only knows where the walls are
    def __init__(self, model, pos):
        super().__init__(model, None, pos)

    def act(self):
        # Same rules: can't end the turn in a fight, reveals and picks up what is on its cell
        if self.board.is_fight(self.pos):
            return self.calm(self.pos)
        poi = self.board.pois.get(self.pos)
        if poi and not self.carrying:
            if poi.state == POIState.HIDDEN:
                self.reveal(self.pos)
                return True
            if poi.state == POIState.WAITING:
                self.pick_up(poi)
                return True

        # Walls are checked again on every action: explosions break them
        options = [n for n in self.board.neighbors(self.pos)
                   if self.board.is_passable(self.pos, n) or self.board.is_door(self.pos, n)]
        if self.carrying:  # A drunk can't be carried into a fight
            options = [n for n in options if not self.board.is_fight(n)]
        if not options:
            return False
        return self.move_one_step([self.random.choice(options)])

    def close_doors_against_contagion(self):
        pass  # No strategy
