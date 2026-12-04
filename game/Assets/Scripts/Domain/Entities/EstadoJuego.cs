using System;

/// <summary>
/// State of a Last Train game as the server sends it after each phase.
/// Field names match the server JSON so JsonUtility can read it directly.
/// shortcut: snake_case names mirror the JSON instead of a DTO-to-entity mapper; split them if the domain grows.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
[Serializable]
public class EstadoJuego
{
    public string phase;
    public int turn;
    public int current_player;
    public int rescued;
    public int lost;
    public int damage;
    public bool running;
    public string outcome;
    public Casilla[] cells;
    public Jugador[] players;
}

/// <summary>
/// One square of the board: hazard (0 empty, 1 disorder, 2 fight), walls (up, right, down, left)
/// and its POI ("none", "hidden" or "drunk").
/// </summary>
[Serializable]
public class Casilla
{
    public int row;
    public int col;
    public bool street;
    public int hazard;
    public int[] walls;
    public string poi;
}

/// <summary>
/// One player: where it stands, its action points, whether it carries a drunk and the path it took in the last step.
/// </summary>
[Serializable]
public class Jugador
{
    public int id;
    public string role;
    public int row;
    public int col;
    public int ap;
    public bool carrying;
    public Celda[] path;
}

/// <summary>
/// One square of a player's path: the squares it entered during the last step, in order,
/// with the AP the player had left when it got there.
/// </summary>
[Serializable]
public class Celda
{
    public int row;
    public int col;
    public int ap;
}
