# Game constants

# 10x8 board, the border is the street
ROWS = 10
COLS = 8

NUM_PLAYERS = 6

# Action points (AP)
AP_PER_TURN = 4
AP_MAX_SAVED = 4  # Max AP saved for the next turn

# AP cost of each action
COST_WALK = 1  # Empty or disorder
COST_WALK_FIGHT = 2  # Fight
COST_CARRY = 2  # Carrying a drunk
COST_CALM = 1  # Fight -> disorder, or clear disorder
COST_REMOVE_FIGHT = 2  # Remove the whole fight
COST_DOOR = 1  # Open or close a door
COST_PUSH_WALL = 2  # Push a wall

# Makes Dijkstra avoid breaking walls
WALL_PUSH_PATH_PENALTY = 10

# Cost multiplier when another player already chose that target
CLAIMED_TARGET_PENALTY = 3

# POIs
DRUNK_POIS = 10
FALSE_ALARM_POIS = 5
POIS_IN_PLAY = 3

# Dice rolls at the end of each turn
DICE_ROLLS_PER_TURN = 1

# End of game
RESCUE_GOAL = 7
LOST_LIMIT = 4
DAMAGE_LIMIT = 24
