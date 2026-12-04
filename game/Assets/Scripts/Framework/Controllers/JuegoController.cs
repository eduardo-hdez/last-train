using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Starts a game on the server when the start screen picks a strategy and runs it phase by phase,
/// keeping the latest state so the board can draw it.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public class JuegoController : MonoBehaviour
{
    public float segundosPorPaso = 0.3f;  // Pause between steps, after the board finishes animating
    public TableroController tablero;
    public string estrategia = Constants.ESTRATEGIA_ROLES;

    public EstadoJuego Estado { get; private set; }
    public event Action<EstadoJuego> EstadoCambiado;

    /// <summary>
    /// Raised when a new game replaces the current one, before its first state arrives.
    /// </summary>
    public event Action PartidaReiniciada;

    /// <summary>
    /// Raised when the game is stopped without starting another one, so the start screen comes back.
    /// </summary>
    public event Action PartidaDetenida;

    /// <summary>
    /// Raised when the server does not answer or answers with an error, with the reason.
    /// </summary>
    public event Action<string> FalloServidor;

    private readonly IJuegoRepository repositorio = new JuegoApi();
    private bool fallo;
    private Coroutine partida;

    /// <summary>
    /// Finds the board. No game starts until the start screen calls NuevaPartida.
    /// </summary>
    void Start()
    {
        if (tablero == null)
        {
            tablero = FindAnyObjectByType<TableroController>();
        }
    }

    /// <summary>
    /// Drops the current game and starts a new one with the given strategy.
    /// </summary>
    /// <param name="nuevaEstrategia">Constants.ESTRATEGIA_ROLES or Constants.ESTRATEGIA_ALEATORIA.</param>
    public void NuevaPartida(string nuevaEstrategia)
    {
        if (partida != null)
        {
            StopCoroutine(partida);
        }
        estrategia = nuevaEstrategia;
        fallo = false;
        PartidaReiniciada?.Invoke();
        partida = StartCoroutine(Jugar());
    }

    /// <summary>
    /// Stops the current game without starting another one.
    /// </summary>
    public void Detener()
    {
        if (partida != null)
        {
            StopCoroutine(partida);
            partida = null;
        }
        PartidaDetenida?.Invoke();
    }

    /// <summary>
    /// Creates the game and asks for one more phase once the board has animated the last one,
    /// until the game ends or the server fails.
    /// </summary>
    private IEnumerator Jugar()
    {
        Debug.Log($"New game · strategy {estrategia}");
        yield return repositorio.NuevoJuego(estrategia, Recibir, Fallar);
        if (fallo)
        {
            yield break;
        }
        Debug.Assert(Estado.cells.Length == Constants.ANCHO * Constants.ALTO, "The server board does not match Constants.ANCHO x ALTO");

        while (Estado.running && !fallo)
        {
            yield return new WaitUntil(() => tablero == null || !tablero.Animando);
            yield return new WaitForSeconds(segundosPorPaso);
            yield return repositorio.Paso(Recibir, Fallar);
        }

        if (!fallo)
        {
            Debug.Log($"Game over: {Estado.outcome}");
        }
    }

    /// <summary>
    /// Keeps the new state, logs a summary and tells whoever listens.
    /// </summary>
    private void Recibir(EstadoJuego estado)
    {
        Estado = estado;
        Debug.Log($"Turn {estado.turn} · phase {estado.phase} · player {estado.current_player} · rescued {estado.rescued} · lost {estado.lost} · damage {estado.damage}");
        EstadoCambiado?.Invoke(estado);
    }

    /// <summary>
    /// Stops the loop and reports why.
    /// </summary>
    private void Fallar(string error)
    {
        fallo = true;
        Debug.LogError($"Server error: {error}");
        FalloServidor?.Invoke(error);
    }
}
