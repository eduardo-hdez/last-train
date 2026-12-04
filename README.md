# Last Train

A multi-agent simulation (Python + Mesa) served over HTTP and visualized in Unity.

- `backend/` — the Mesa model and a FastAPI server
- `game/` — the Unity project that shows the game

## Requirements

- Python 3
- Unity 6.6

## Install

```bash
cd backend
python3 -m venv .venv
source .venv/bin/activate   # Windows: .venv\Scripts\activate
pip install -r requirements.txt
nbstripout --install          # strips notebook outputs on commit (once per clone)
```

## Run

### 1. Start the server

```bash
cd backend
source .venv/bin/activate
python server.py
```

The server listens on `http://localhost:8585`:

| Method | Route                          | Description                                           |
|--------|--------------------------------|-------------------------------------------------------|
| POST   | `/new_game?strategy=roles`     | Start a game (`roles` is the default, or `random`)    |
| POST   | `/step`                        | Run one phase and return the new state                |
| GET    | `/state`                       | Return the current state                              |

### 2. Open the game

1. In Unity Hub, click **Add** and select the `game/` folder.
2. Open the project and the scene `Assets/Scenes/Tablero.unity`.
3. Press **Play**. The game connects to the server at `http://localhost:8585` (set in `Assets/Scripts/Utils/Constants.cs`).

## Notebook

The strategy comparison lives in `backend/last_train.ipynb`:

```bash
cd backend
jupyter notebook last_train.ipynb
```
