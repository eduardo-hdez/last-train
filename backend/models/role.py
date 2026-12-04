# Roles: same actions, different weights when picking a target

from enum import Enum


class Role(Enum):
    EXPLORER = "Explorador"  # Reveals POIs
    CARRIER = "Cargador"  # Carries drunks to the street
    PACIFIER = "Pacificador"  # Breaks up fights and clears disorder
    SUPPORT = "Apoyo"  # Covers whatever is missing


class Goal(Enum):
    RESCUE = "rescatar"
    REVEAL = "voltear ficha"
    CONTAIN = "contener"


# Rescue > reveal > contain (lower weight = higher priority)
PRIORITY_WEIGHT = {Goal.RESCUE: 1.0, Goal.REVEAL: 1.5, Goal.CONTAIN: 2.0}

ROLE_WEIGHT = {
    Role.EXPLORER: {Goal.RESCUE: 1.0, Goal.REVEAL: 0.5, Goal.CONTAIN: 1.2},
    Role.CARRIER: {Goal.RESCUE: 0.5, Goal.REVEAL: 1.0, Goal.CONTAIN: 1.5},
    Role.PACIFIER: {Goal.RESCUE: 1.2, Goal.REVEAL: 1.2, Goal.CONTAIN: 0.4},
    Role.SUPPORT: {Goal.RESCUE: 1.0, Goal.REVEAL: 1.0, Goal.CONTAIN: 1.0},
}

# With 6 players some roles repeat
DEFAULT_ROLES = [Role.EXPLORER, Role.CARRIER, Role.PACIFIER, Role.SUPPORT, Role.CARRIER, Role.PACIFIER]


def goal_weight(role, goal, damage, lost, damage_limit):
    weight = PRIORITY_WEIGHT[goal] * ROLE_WEIGHT[role][goal]
    if role is Role.SUPPORT:
        # Support: contains more as damage grows, rescues more as drunks are lost
        if goal is Goal.CONTAIN:
            weight *= 1 - 0.6 * damage / damage_limit
        elif goal is Goal.RESCUE:
            weight *= 1 - 0.15 * lost
    return weight
