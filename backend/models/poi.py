from enum import IntEnum


class POIState(IntEnum):
    # Hidden -> waiting -> carried -> on the train or lost
    HIDDEN = 0  # Hidden POI
    WAITING = 1  # Face up
    CARRIED = 2  # Carried by a player
    ON_TRAIN = 3  # Rescued
    LOST = 4  # Lost


class POI:
    # Drunk or false alarm
    def __init__(self, is_drunk):
        self.is_drunk = is_drunk
        self.state = POIState.HIDDEN
