/// <summary>
/// Fixed values of Last Train: board size, the limits agreed in the rules and the measures
/// used to place the repeated decoration.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public static class Constants
{
    public const string URL_SERVIDOR = "http://localhost:8585";
    // Phase the server reports right after a player's turn ran (backend PHASE_END_OF_TURN)
    public const string FASE_FIN_DE_TURNO = "fin de turno";
    // Strategies the server accepts in /new_game
    public const string ESTRATEGIA_ROLES = "roles";
    public const string ESTRATEGIA_ALEATORIA = "random";
    // Outcomes the server reports when the game ends (backend LastTrainModel.outcome); "tiempo" is a loss
    public const string RESULTADO_VICTORIA = "victoria";
    public const string RESULTADO_PERDIDOS = "derrota: perdidos";
    public const string RESULTADO_COLAPSO = "derrota: colapso";
    public const string RESULTADO_TIEMPO = "tiempo";

    public const int ANCHO = 8;
    public const int ALTO = 10;
    public const float MARGEN_NUMEROS = -0.92f;
    public const float ALTURA_MURO = 0.35f;

    public const int JUGADORES = 6;
    public const int BORRACHOS = 10;
    public const int FALSAS_ALARMAS = 5;
    public const int FICHAS_EN_JUEGO = 3;

    public const int PA_POR_TURNO = 4;
    public const int PA_GUARDADOS_MAX = 4;
    public const int PA_MAX = 8;

    public const int BORRACHOS_PARA_GANAR = 7;
    public const int PERDIDOS_PARA_PERDER = 4;
    public const int MARCADORES_PARA_COLAPSO = 24;

    public const float SEPARACION_VENTANAS_X = 0.5f;
    public const float SEPARACION_VENTANAS_Y = 0.42f;
    public const float ALTURA_PRIMERA_VENTANA = 0.45f;
}
