# Dijkstra with AP costs (walking or carrying)

import heapq

import config

INF = float("inf")


class PriorityQueue:
    # From the Path Planning notebook
    def __init__(self):
        self.data = []

    # Check if the priority queue is empty
    def empty(self):
        return not self.data

    # Clear the priority queue
    def clear(self):
        self.data.clear()

    # Insert an element into the priority queue
    def push(self, priority, value):
        heapq.heappush(self.data, (priority, value))

    # Remove the element with the highest priority (lowest number)
    def pop(self):
        if self.data:  # Not empty
            heapq.heappop(self.data)
        else:
            raise Exception("No such element")

    # Get the first element without removing it
    def top(self):
        if self.data:  # Not empty
            return self.data[0]
        else:
            raise Exception("No such element")


def step_cost(board, a, b, carrying):
    # None if the move is not allowed
    cost = 0
    if board.blocks(a, b):
        if board.is_door(a, b):
            cost += config.COST_DOOR
        else:
            pushes_left = int(board.wall(a, b))  # Wall hit points = pushes left
            cost += pushes_left * config.COST_PUSH_WALL + config.WALL_PUSH_PATH_PENALTY

    if carrying:
        return None if board.is_fight(b) else cost + config.COST_CARRY
    return cost + (config.COST_WALK_FIGHT if board.is_fight(b) else config.COST_WALK)


def dijkstra(board, src, carrying=False):
    # Same as the notebook, but with no target: it computes the cost to every cell
    dist = {src: 0}
    prev = {}
    pq = PriorityQueue()

    pq.push(0, src)
    while not pq.empty():
        current_dist, u = pq.top()
        pq.pop()

        for v in board.neighbors(u):
            cost = step_cost(board, u, v, carrying)
            if cost is not None:  # Like the != -1 in the notebook
                new_dist = dist[u] + cost

                if new_dist < dist.get(v, INF):
                    dist[v] = new_dist
                    prev[v] = u
                    pq.push(new_dist, v)

    return dist, prev


def build_path(prev, start, target):
    path = []
    cell = target
    while cell != start:
        path.append(cell)
        cell = prev[cell]
    path.reverse()
    return path


def nearest_street(board, start, carrying):
    # Cheapest street cell from start
    dist, prev = dijkstra(board, start, carrying)
    reachable = [cell for cell in board.street_cells if cell in dist]
    if not reachable:
        return None, INF, prev
    best = min(reachable, key=lambda cell: (dist[cell], cell))
    return best, dist[best], prev
