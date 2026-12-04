# Board: hazards, walls/doors and POIs

import numpy as np

import config
from models.hazard import Hazard
from models.wall import DIRECTIONS, Wall

# Cells are (row, col) tuples

# Floor plan of the Unity board (game/Assets/Scripts/Data/Model/EstadoTablero.cs), with
# row = 9 - z and col = x. Edges with nothing listed are open.
WALLS = [
    # Around the zone
    ((0, 1), (1, 1)), ((0, 2), (1, 2)), ((0, 3), (1, 3)), ((0, 5), (1, 5)), ((0, 6), (1, 6)),
    ((8, 1), (9, 1)), ((8, 2), (9, 2)), ((8, 4), (9, 4)), ((8, 5), (9, 5)), ((8, 6), (9, 6)),
    ((1, 0), (1, 1)), ((2, 0), (2, 1)), ((4, 0), (4, 1)), ((5, 0), (5, 1)), ((6, 0), (6, 1)),
    ((7, 0), (7, 1)), ((8, 0), (8, 1)),
    ((1, 6), (1, 7)), ((2, 6), (2, 7)), ((3, 6), (3, 7)), ((4, 6), (4, 7)), ((5, 6), (5, 7)),
    ((7, 6), (7, 7)), ((8, 6), (8, 7)),
    # Between rooms
    ((1, 2), (1, 3)), ((2, 2), (2, 3)), ((3, 2), (3, 3)), ((5, 2), (5, 3)), ((6, 2), (6, 3)),
    ((7, 2), (7, 3)), ((8, 2), (8, 3)),
    ((3, 4), (3, 5)), ((4, 4), (4, 5)), ((5, 4), (5, 5)), ((6, 4), (6, 5)), ((7, 4), (7, 5)),
    ((2, 3), (3, 3)), ((3, 5), (4, 5)), ((5, 2), (6, 2)), ((5, 6), (6, 6)), ((6, 4), (7, 4)),
    ((7, 2), (8, 2)),
]
DOORS_CLOSED = [  # Shoji doors between rooms
    ((2, 4), (3, 4)), ((3, 6), (4, 6)), ((4, 2), (4, 3)), ((5, 1), (6, 1)),
    ((5, 5), (6, 5)), ((6, 3), (7, 3)), ((7, 1), (8, 1)), ((8, 4), (8, 5)),
]
DOORS_OPEN = [  # Noren doors to the street, next to the subway stairs
    ((0, 4), (1, 4)), ((3, 0), (3, 1)), ((6, 6), (6, 7)), ((8, 3), (9, 3)),
]
# Only for drawing the board
STAIRS = [(0, 4), (3, 0), (6, 7), (9, 3)]
TATAMI = [(6, 1), (6, 2), (6, 5), (6, 6), (7, 1), (7, 2), (7, 3), (7, 4), (7, 5), (7, 6),
          (8, 3), (8, 4), (8, 5), (8, 6)]
TILES = [(3, 3), (3, 4), (4, 3), (4, 4), (4, 5), (4, 6), (5, 3), (5, 4), (5, 5), (5, 6),
         (6, 3), (6, 4), (8, 1), (8, 2)]


class Board:
    def __init__(self):
        self.hazard = np.zeros((config.ROWS, config.COLS), dtype=int)
        self.grid_data = np.zeros((config.ROWS, config.COLS, 4), dtype=int)
        self.pois = {}

        all_cells = [(r, c) for r in range(config.ROWS) for c in range(config.COLS)]
        self.street_cells = [cell for cell in all_cells if self.is_street(cell)]
        self.zone_cells = [cell for cell in all_cells if not self.is_street(cell)]
        self.build_layout()

    def build_layout(self):
        for edges, value in ((WALLS, Wall.INTACT), (DOORS_CLOSED, Wall.DOOR_CLOSED), (DOORS_OPEN, Wall.DOOR_OPEN)):
            for a, b in edges:
                self.set_wall(a, b, value)

    def is_street(self, cell):
        r, c = cell
        return r in (0, config.ROWS - 1) or c in (0, config.COLS - 1)

    def neighbors(self, cell):
        r, c = cell
        candidates = [(r + dr, c + dc) for dr, dc in DIRECTIONS]
        return [(nr, nc) for nr, nc in candidates if 0 <= nr < config.ROWS and 0 <= nc < config.COLS]

    def direction(self, a, b):
        # Index of the direction from a to b
        return DIRECTIONS.index((b[0] - a[0], b[1] - a[1]))

    def wall(self, a, b):
        return Wall(self.grid_data[a[0], a[1], self.direction(a, b)])

    def set_wall(self, a, b, value):
        self.grid_data[a[0], a[1], self.direction(a, b)] = value
        self.grid_data[b[0], b[1], self.direction(b, a)] = value

    def is_door(self, a, b):
        return self.wall(a, b) in (Wall.DOOR_OPEN, Wall.DOOR_CLOSED)

    def blocks(self, a, b):
        return self.wall(a, b) in (Wall.DAMAGED, Wall.INTACT, Wall.DOOR_CLOSED)

    def is_passable(self, a, b):
        return not self.blocks(a, b)

    def damage_wall(self, a, b):
        # A wall loses 1 hit point, a door is destroyed
        self.set_wall(a, b, Wall.NONE if self.is_door(a, b) else self.wall(a, b) - 1)

    def is_fight(self, cell):
        return self.hazard[cell] == Hazard.FIGHT

