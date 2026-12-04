using System;
using System.Collections;

/// <summary>
/// Where the game state comes from. Each call is a coroutine that ends by calling
/// alTerminar with the new state or alFallar with the error.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public interface IJuegoRepository
{
    /// <summary>
    /// Starts a new game.
    /// </summary>
    /// <param name="estrategia">Constants.ESTRATEGIA_ROLES (roles and Dijkstra) or Constants.ESTRATEGIA_ALEATORIA.</param>
    IEnumerator NuevoJuego(string estrategia, Action<EstadoJuego> alTerminar, Action<string> alFallar);

    /// <summary>
    /// Runs one phase of the game.
    /// </summary>
    IEnumerator Paso(Action<EstadoJuego> alTerminar, Action<string> alFallar);

    /// <summary>
    /// Reads the current state without changing it.
    /// </summary>
    IEnumerator Estado(Action<EstadoJuego> alTerminar, Action<string> alFallar);
}
