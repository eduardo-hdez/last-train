# POST /new_game?strategy=random  Start a game (strategy is "roles" for our strategy, the default, or "random" for random players)
# POST /step             Run one phase and return the new state
# GET  /state            Return the current state

from typing import Literal

import uvicorn
from fastapi import FastAPI

import config
from models.last_train_model import LastTrainModel
from models.poi import POIState

app = FastAPI()

model = LastTrainModel()


def poi_name(poi):
    if poi is None:
        return "none"
    return "hidden" if poi.state == POIState.HIDDEN else "drunk"


def game_state():
    # Flat lists so Unity's JsonUtility can read them
    board = model.board
    cells = []
    for r in range(config.ROWS):
        for c in range(config.COLS):
            cells.append({
                "row": r,
                "col": c,
                "street": board.is_street((r, c)),
                "hazard": int(board.hazard[r, c]),  # 0 empty, 1 disorder, 2 fight
                "walls": [int(w) for w in board.grid_data[r, c]],  # Up, right, down, left
                "poi": poi_name(board.pois.get((r, c))),
            })
    players = []
    for p in model.players:
        players.append({
            "id": p.unique_id,
            "role": p.role.value if p.role else "Aleatorio",  # Random players have no role
            "row": p.pos[0],
            "col": p.pos[1],
            "ap": p.ap,
            "carrying": p.carrying is not None,
            # Cells entered in this step, in order, with the AP left on arrival, so Unity can walk the
            # player through them and count the AP down
            "path": [{"row": int(r), "col": int(c), "ap": int(ap)} for (r, c), ap in p.path],
        })
    return {
        "phase": model.phase,
        "turn": model.turns,
        "current_player": model.current_player().unique_id,
        "rescued": model.rescued,
        "lost": model.lost,
        "damage": model.damage,
        "running": model.running,
        "outcome": model.outcome or "",
        "cells": cells,
        "players": players,
    }


# strategy is "roles" (our strategy) or "random" (random players)
def new_game(strategy: Literal["roles", "random"] = "roles"):
    global model
    model = LastTrainModel(strategy=strategy)
    return game_state()


def step():
    if model.running:
        model.step()
    return game_state()


def state():
    return game_state()


app.add_api_route("/new_game", new_game, methods=["POST"])
app.add_api_route("/step", step, methods=["POST"])
app.add_api_route("/state", state, methods=["GET"])

if __name__ == "__main__":
    uvicorn.run(app, host="0.0.0.0", port=8585)
