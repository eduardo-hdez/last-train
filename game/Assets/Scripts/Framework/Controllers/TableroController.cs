using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Builds the izakaya board when the scene starts: the street and floor squares, the tatami,
/// tiles and subway stairs, the edge numbers, the walls and doors, the pieces of the example
/// state, the turn indicator and the reach of the player in turn. When the game server sends a
/// state, the board animates it: players walk their path and pieces grow or shrink as they change.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public class TableroController : MonoBehaviour
{
    public GameObject casillaCallePrefab;
    public GameObject casillaZonaPrefab;
    public GameObject pisoTatamiPrefab;
    public GameObject pisoAzulejoPrefab;
    public GameObject escaleraPrefab;
    public GameObject numeroPrefab;
    public GameObject muroVerticalPrefab;
    public GameObject muroHorizontalPrefab;
    public GameObject muroGrietaVerticalPrefab;
    public GameObject muroGrietaHorizontalPrefab;
    public GameObject puertaVerticalPrefab;
    public GameObject puertaHorizontalPrefab;
    public GameObject puertaAbiertaVerticalPrefab;
    public GameObject puertaAbiertaHorizontalPrefab;
    public GameObject[] jugadorPrefabs;
    public GameObject indicadorTurnoPrefab;
    public GameObject fichaPrefab;
    public GameObject borrachoPrefab;
    public GameObject desordenPrefab;
    public GameObject peleaPrefab;
    public GameObject marcaAlcancePrefab;
    public GameObject puntoRutaPrefab;
    public GameObject costoRutaPrefab;
    public Transform tablero;
    public Transform units;
    public JuegoController juego;
    public float segundosPorCasilla = 0.25f;
    public float segundosAparecer = 0.2f;

    /// <summary>
    /// True while a server state is still being animated; the game waits for it before the next step.
    /// </summary>
    public bool Animando { get; private set; }

    /// <summary>
    /// Raised when a state finished animating, so the HUD changes together with the board.
    /// </summary>
    public event Action<EstadoJuego> EstadoAnimado;

    /// <summary>
    /// Raised each time a player lands on a square of its path, with its id and the AP it has left there.
    /// </summary>
    public event Action<int, int> JugadorAvanzo;

    private Transform muros;
    private readonly Dictionary<string, GameObject> piezas = new Dictionary<string, GameObject>();
    private JugadorView[] jugadores;
    private Transform indicador;
    private int jugadorEnTurno;

    /// <summary>
    /// Builds every part of the board once, when the scene starts.
    /// </summary>
    void Start()
    {
        muros = new GameObject("Muros").transform;
        muros.SetParent(tablero, false);

        CrearCasillas();
        CrearPisos();
        CrearEscaleras();
        CrearNumeros();
        CrearMuros();
        CrearPuertas();
        CrearPiezas();
        CrearMarcasDeAlcance();

        if (juego == null)
        {
            juego = FindAnyObjectByType<JuegoController>();
        }
        if (juego != null)
        {
            juego.EstadoCambiado += Dibujar;
            juego.PartidaReiniciada += Reiniciar;
        }
    }

    /// <summary>
    /// Stops listening to the game when the board goes away.
    /// </summary>
    void OnDestroy()
    {
        if (juego != null)
        {
            juego.EstadoCambiado -= Dibujar;
            juego.PartidaReiniciada -= Reiniciar;
        }
    }

    /// <summary>
    /// Plays one server state on the board. After a player's turn the player walks first and then
    /// the board changes; after the end of a turn (dice, contagion, explosions) the board changes
    /// first and then knocked out players jump to the street.
    /// The server counts rows from the north edge, so row r is z = ALTO - 1 - r and column c is x = c.
    /// </summary>
    /// <param name="estado">State the server just sent.</param>
    private void Dibujar(EstadoJuego estado)
    {
        if (jugadores == null)
        {
            CrearJugadores(estado);
        }
        StartCoroutine(Animar(estado));
    }

    /// <summary>
    /// Stops the animations and clears players and pieces, so the next game starts from an empty board.
    /// </summary>
    private void Reiniciar()
    {
        StopAllCoroutines();
        Vaciar(muros);
        Vaciar(units);
        piezas.Clear();
        jugadores = null;
        indicador = null;
        Animando = false;
    }

    /// <summary>
    /// Clears the sample pieces and creates the server players and the turn indicator once;
    /// later states only move them.
    /// </summary>
    private void CrearJugadores(EstadoJuego estado)
    {
        Vaciar(muros);
        Vaciar(units);

        jugadores = new JugadorView[estado.players.Length];
        foreach (Jugador jugador in estado.players)
        {
            // Server ids start at 1; there are as many prefabs as players.
            GameObject prefab = jugadorPrefabs[(jugador.id - 1) % jugadorPrefabs.Length];
            GameObject objeto = Instantiate(prefab, Posicion(jugador.row, jugador.col), Quaternion.identity, units);
            jugadores[jugador.id - 1] = objeto.AddComponent<JugadorView>();
        }
        indicador = Instantiate(indicadorTurnoPrefab, Vector3.zero, Quaternion.identity, units).transform;
    }

    /// <summary>
    /// Keeps the turn indicator over the player in turn, also while it walks.
    /// </summary>
    void Update()
    {
        if (indicador != null)
        {
            indicador.position = jugadores[jugadorEnTurno].transform.position;
        }
    }

    /// <summary>
    /// Runs the animations of one state in order and marks the board as busy meanwhile.
    /// </summary>
    private IEnumerator Animar(EstadoJuego estado)
    {
        Animando = true;
        jugadorEnTurno = estado.current_player - 1;
        bool despuesDeTurno = estado.phase == Constants.FASE_FIN_DE_TURNO;

        if (despuesDeTurno)
        {
            yield return MoverJugadores(estado);
        }
        ActualizarPiezas(estado);
        yield return new WaitForSeconds(segundosAparecer);
        if (!despuesDeTurno)
        {
            yield return MoverJugadores(estado);
        }
        Animando = false;
        EstadoAnimado?.Invoke(estado);
    }

    /// <summary>
    /// Walks every player through its path, waits until all arrive and then shows who carries a drunk.
    /// </summary>
    private IEnumerator MoverJugadores(EstadoJuego estado)
    {
        foreach (Jugador jugador in estado.players)
        {
            JugadorView vista = jugadores[jugador.id - 1];
            // No path: the player did not move, or the server is an older one that does not send it.
            if (jugador.path == null || jugador.path.Length == 0)
            {
                vista.transform.position = Posicion(jugador.row, jugador.col);
                continue;
            }
            Vector3[] puntos = new Vector3[jugador.path.Length];
            for (int i = 0; i < puntos.Length; i++)
            {
                puntos[i] = Posicion(jugador.path[i].row, jugador.path[i].col);
            }
            Celda[] camino = jugador.path;
            int id = jugador.id;
            vista.Recorrer(puntos, segundosPorCasilla, i => JugadorAvanzo?.Invoke(id, camino[i].ap));
        }

        yield return new WaitUntil(() => !AlgunoMoviendose());

        foreach (Jugador jugador in estado.players)
        {
            jugadores[jugador.id - 1].Cargar(jugador.carrying ? borrachoPrefab : null);
        }
    }

    /// <summary>
    /// Tells whether a player is still walking.
    /// </summary>
    private bool AlgunoMoviendose()
    {
        foreach (JugadorView vista in jugadores)
        {
            if (vista.Moviendose)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Compares the walls, doors, tokens, drunks, mess and fights of the state with the ones on the
    /// board: new pieces grow, missing ones shrink away and the rest stay untouched.
    /// A piece that changes (a door that opens, a mess that becomes a fight) is one that leaves and one that arrives.
    /// </summary>
    private void ActualizarPiezas(EstadoJuego estado)
    {
        Dictionary<string, (GameObject prefab, Vector3 posicion, Transform padre)> deseadas =
            new Dictionary<string, (GameObject, Vector3, Transform)>();

        foreach (Casilla casilla in estado.cells)
        {
            Vector3 centro = Posicion(casilla.row, casilla.col);

            // Each edge is stored in both cells: use only the right and down ones so it appears once.
            if (casilla.col < Constants.ANCHO - 1)
            {
                Agregar(deseadas, PrefabMuro(casilla.walls[1], true), centro + new Vector3(0.5f, Constants.ALTURA_MURO, 0), muros);
            }
            if (casilla.row < Constants.ALTO - 1)
            {
                Agregar(deseadas, PrefabMuro(casilla.walls[2], false), centro + new Vector3(0, Constants.ALTURA_MURO, -0.5f), muros);
            }

            Agregar(deseadas, casilla.hazard == 1 ? desordenPrefab : casilla.hazard == 2 ? peleaPrefab : null, centro, units);
            Agregar(deseadas, casilla.poi == "hidden" ? fichaPrefab : casilla.poi == "drunk" ? borrachoPrefab : null, centro, units);
        }

        foreach (string clave in new List<string>(piezas.Keys))
        {
            if (!deseadas.ContainsKey(clave))
            {
                piezas[clave].GetComponent<AparecerView>().Desaparecer();
                piezas.Remove(clave);
            }
        }

        foreach (var deseada in deseadas)
        {
            if (piezas.ContainsKey(deseada.Key))
            {
                continue;
            }
            GameObject pieza = Instantiate(deseada.Value.prefab, deseada.Value.posicion, Quaternion.identity, deseada.Value.padre);
            pieza.AddComponent<AparecerView>().duracion = segundosAparecer;
            piezas[deseada.Key] = pieza;
        }
    }

    /// <summary>
    /// Adds a piece to the list of the ones the board should show, keyed by what it is and where.
    /// </summary>
    private void Agregar(Dictionary<string, (GameObject, Vector3, Transform)> deseadas, GameObject prefab, Vector3 posicion, Transform padre)
    {
        if (prefab != null)
        {
            deseadas[$"{prefab.name}@{posicion}"] = (prefab, posicion, padre);
        }
    }

    /// <summary>
    /// Picks the piece that matches the value of one edge: crack, wall, open door or closed door.
    /// </summary>
    /// <param name="valor">Edge value from the server: 0 nothing, 1 cracked, 2 intact, 3 open door, 4 closed door.</param>
    /// <param name="vertical">True for an edge between two columns.</param>
    private GameObject PrefabMuro(int valor, bool vertical)
    {
        return valor switch
        {
            1 => vertical ? muroGrietaVerticalPrefab : muroGrietaHorizontalPrefab,
            2 => vertical ? muroVerticalPrefab : muroHorizontalPrefab,
            3 => vertical ? puertaAbiertaVerticalPrefab : puertaAbiertaHorizontalPrefab,
            4 => vertical ? puertaVerticalPrefab : puertaHorizontalPrefab,
            _ => null,
        };
    }

    /// <summary>
    /// Turns a server square into its position on the board.
    /// </summary>
    private Vector3 Posicion(int fila, int columna)
    {
        return new Vector3(columna, 0, Constants.ALTO - 1 - fila);
    }

    /// <summary>
    /// Destroys every object under a hierarchy object.
    /// </summary>
    private void Vaciar(Transform padre)
    {
        foreach (Transform hijo in padre)
        {
            Destroy(hijo.gameObject);
        }
    }

    /// <summary>
    /// Places the 80 squares: the outer ring is street and the inside is the wooden floor of the izakaya.
    /// </summary>
    private void CrearCasillas()
    {
        for (int z = 0; z < Constants.ALTO; z++)
        {
            for (int x = 0; x < Constants.ANCHO; x++)
            {
                bool esCalle = x == 0 || x == Constants.ANCHO - 1 || z == 0 || z == Constants.ALTO - 1;
                GameObject prefab = esCalle ? casillaCallePrefab : casillaZonaPrefab;
                Instantiate(prefab, new Vector3(x, 0, z), Quaternion.identity, tablero);
            }
        }
    }

    /// <summary>
    /// Lays the tatami of the private rooms and the tiles of the kitchen and the bathroom over the wooden floor.
    /// </summary>
    private void CrearPisos()
    {
        Colocar(pisoTatamiPrefab, EstadoTablero.pisosTatami, tablero);
        Colocar(pisoAzulejoPrefab, EstadoTablero.pisosAzulejo, tablero);
    }

    /// <summary>
    /// Places the stairs down to the subway, the only exits of the board.
    /// </summary>
    private void CrearEscaleras()
    {
        Colocar(escaleraPrefab, EstadoTablero.escaleras, tablero);
    }

    /// <summary>
    /// Writes the column numbers on the south edge and the row numbers on the west edge.
    /// </summary>
    private void CrearNumeros()
    {
        for (int columna = 1; columna < Constants.ANCHO - 1; columna++)
        {
            GameObject numero = Instantiate(numeroPrefab, new Vector3(columna, 0, Constants.MARGEN_NUMEROS), Quaternion.identity, tablero);
            numero.GetComponentInChildren<TextMeshPro>().text = $"{columna}";
        }

        for (int fila = 1; fila < Constants.ALTO - 1; fila++)
        {
            GameObject numero = Instantiate(numeroPrefab, new Vector3(Constants.MARGEN_NUMEROS, 0, fila), Quaternion.identity, tablero);
            // Rows count from the north edge, like the printed board.
            numero.GetComponentInChildren<TextMeshPro>().text = $"{Constants.ALTO - 1 - fila}";
        }
    }

    /// <summary>
    /// Places the intact and the cracked walls, each one in its vertical or horizontal version.
    /// </summary>
    private void CrearMuros()
    {
        Colocar(muroVerticalPrefab, EstadoTablero.murosVerticales, muros);
        Colocar(muroHorizontalPrefab, EstadoTablero.murosHorizontales, muros);
        Colocar(muroGrietaVerticalPrefab, EstadoTablero.grietasVerticales, muros);
        Colocar(muroGrietaHorizontalPrefab, EstadoTablero.grietasHorizontales, muros);
    }

    /// <summary>
    /// Places the closed shoji doors and the open doors with their noren curtain.
    /// </summary>
    private void CrearPuertas()
    {
        Colocar(puertaVerticalPrefab, EstadoTablero.puertasVerticales, muros);
        Colocar(puertaHorizontalPrefab, EstadoTablero.puertasHorizontales, muros);
        Colocar(puertaAbiertaVerticalPrefab, EstadoTablero.puertasAbiertasVerticales, muros);
        Colocar(puertaAbiertaHorizontalPrefab, EstadoTablero.puertasAbiertasHorizontales, muros);
    }

    /// <summary>
    /// Places the six players, the indicator over the player in turn, the face-down tokens,
    /// the drunk, the mess and the fights.
    /// </summary>
    private void CrearPiezas()
    {
        for (int i = 0; i < jugadorPrefabs.Length; i++)
        {
            Instantiate(jugadorPrefabs[i], EstadoTablero.posicionesJugadores[i], Quaternion.identity, units);
        }

        Vector3 posicionTurno = EstadoTablero.posicionesJugadores[EstadoTablero.jugadorEnTurno];
        Instantiate(indicadorTurnoPrefab, posicionTurno, Quaternion.identity, units);

        Colocar(fichaPrefab, EstadoTablero.fichas, units);
        Colocar(borrachoPrefab, EstadoTablero.borrachos, units);
        Colocar(desordenPrefab, EstadoTablero.desordenes, units);
        Colocar(peleaPrefab, EstadoTablero.peleas, units);
    }

    /// <summary>
    /// Outlines every square the player in turn can reach, draws the dots of the path towards
    /// the square under the cursor and marks that square with what it costs to go there.
    /// </summary>
    private void CrearMarcasDeAlcance()
    {
        Colocar(marcaAlcancePrefab, EstadoTablero.casillasAlcance, units);
        Colocar(puntoRutaPrefab, EstadoTablero.ruta, units);

        Vector3 destino = EstadoTablero.ruta[EstadoTablero.ruta.Length - 1];
        GameObject costo = Instantiate(costoRutaPrefab, destino, Quaternion.identity, units);
        costo.GetComponentInChildren<TextMeshPro>().text = $"Ir aquí: {EstadoTablero.costoRuta} PA";
    }

    /// <summary>
    /// Creates one copy of a prefab at each position of the list.
    /// </summary>
    /// <param name="prefab">Prefab to copy.</param>
    /// <param name="posiciones">Where each copy goes.</param>
    /// <param name="padre">Hierarchy object that will hold the copies.</param>
    private void Colocar(GameObject prefab, Vector3[] posiciones, Transform padre)
    {
        for (int i = 0; i < posiciones.Length; i++)
        {
            Instantiate(prefab, posiciones[i], Quaternion.identity, padre);
        }
    }
}
