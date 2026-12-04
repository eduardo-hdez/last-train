from enum import IntEnum


class Hazard(IntEnum):
    # Empty -> disorder -> fight (smoke and fire in Flash Point)
    EMPTY = 0
    DISORDER = 1
    FIGHT = 2
