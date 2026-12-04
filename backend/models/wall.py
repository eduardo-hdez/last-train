from enum import IntEnum


class Wall(IntEnum):
    # Values of grid_data; for walls the number is the hit points left
    NONE = 0  # Nothing, broken wall or destroyed door
    DAMAGED = 1  # Cracked wall (1 hit point)
    INTACT = 2  # Intact wall (2 hit points)
    DOOR_OPEN = 3
    DOOR_CLOSED = 4


# Directions of grid_data: up, right, down, left
UP, RIGHT, DOWN, LEFT = 0, 1, 2, 3
DIRECTIONS = [(-1, 0), (0, 1), (1, 0), (0, -1)]
