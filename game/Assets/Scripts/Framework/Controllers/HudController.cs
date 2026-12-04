using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Keeps the HUD in step with the server state: the turn sign, the player cards, the round, the train,
/// lost and damage counters with their meters, and the ticket machine with the AP of the player in turn.
/// A turn starts with the saved AP plus the AP of the turn, and the count goes down square by square as the player walks.
/// Player names are picked at random from NombresJugadores at the start of each game, and each card shows the player's role.
/// The start button of the ticket machine stops the game and goes back to the start screen.
/// Goes on "Canvas HUD" and finds its texts by their names in the hierarchy.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public class HudController : MonoBehaviour
{
    public JuegoController juego;
    public TableroController tablero;
    public Color llenoTren = new Color(0.36078f, 1f, 0.47843f);
    public Color vacioTren = new Color(0.0549f, 0.16471f, 0.07843f);
    public Color llenoPeligro = new Color(1f, 0.30196f, 0.30196f);
    public Color vacioPeligro = new Color(0.16471f, 0.0549f, 0.0549f);
    public Color fondoActivo = Color.white;
    public Color fondoInactivo = new Color(0.80392f, 0.81961f, 0.84706f);

    private TMP_Text nombreTurno;
    private TMP_Text katakanaTurno;
    private TMP_Text siguiente;
    private Image rellenoTurno;
    private TMP_Text cuentaRonda;
    private TMP_Text cuentaTren;
    private TMP_Text cuentaPerdidos;
    private TMP_Text cuentaDanio;
    private Transform medidorTren;
    private Transform medidorPerdidos;
    private Transform medidorDanio;
    private TMP_Text paDisponibles;
    private TMP_Text modo;
    private TMP_Text tituloInstruccion;
    private TMP_Text detalleInstruccion;
    private Tarjeta[] tarjetas;
    private (string nombre, string katakana)[] nombres;
    private int turno;

    /// <summary>
    /// The parts of one player card.
    /// </summary>
    private class Tarjeta
    {
        public TMP_Text nombre;
        public TMP_Text pa;
        public Image fondo;
        public Image franja;
        public GameObject contorno;
    }

    /// <summary>
    /// Finds every HUD part and starts listening to the game.
    /// </summary>
    void Start()
    {
        nombreTurno = Buscar<TMP_Text>("Letrero Turno/Nombre");
        katakanaTurno = Buscar<TMP_Text>("Letrero Turno/Nombre Katakana");
        siguiente = Buscar<TMP_Text>("Letrero Turno/Siguiente");
        rellenoTurno = Buscar<Image>("Letrero Turno/Color Jugador/Relleno");
        cuentaRonda = Buscar<TMP_Text>("Marcador/Cuenta Ronda");
        cuentaTren = Buscar<TMP_Text>("Marcador/Cuenta Tren");
        cuentaPerdidos = Buscar<TMP_Text>("Marcador/Cuenta Perdidos");
        cuentaDanio = Buscar<TMP_Text>("Marcador/Cuenta Daño");
        medidorTren = Buscar<Transform>("Marcador/Medidor Tren");
        medidorPerdidos = Buscar<Transform>("Marcador/Medidor Perdidos");
        medidorDanio = Buscar<Transform>("Marcador/Medidor Daño");
        paDisponibles = Buscar<TMP_Text>("Maquina Boletos/Encabezado/PA Disponibles");
        modo = Buscar<TMP_Text>("Maquina Boletos/Encabezado/Titulo");
        tituloInstruccion = Buscar<TMP_Text>("Maquina Boletos/Instruccion/Titulo");
        detalleInstruccion = Buscar<TMP_Text>("Maquina Boletos/Instruccion/Detalle");

        tarjetas = new Tarjeta[Constants.JUGADORES];
        for (int i = 0; i < tarjetas.Length; i++)
        {
            string ruta = $"Tarjetas Jugadores/Tarjeta J{i + 1}/";
            tarjetas[i] = new Tarjeta
            {
                nombre = Buscar<TMP_Text>(ruta + "Nombre"),
                pa = Buscar<TMP_Text>(ruta + "PA"),
                fondo = Buscar<Image>(ruta + "Fondo"),
                franja = Buscar<Image>(ruta + "Franja"),
                contorno = Buscar<Transform>(ruta + "Contorno").gameObject,
            };
        }

        if (juego == null)
        {
            juego = FindAnyObjectByType<JuegoController>();
        }
        if (tablero == null)
        {
            tablero = FindAnyObjectByType<TableroController>();
        }
        // The HUD follows the board animation instead of the raw server answers, so the AP count
        // down while the player walks and the counters change when the board shows why.
        tablero.EstadoAnimado += Actualizar;
        tablero.JugadorAvanzo += MostrarPA;
        juego.PartidaReiniciada += Reiniciar;

        Buscar<Button>("Maquina Boletos/Boton Inicio").onClick.AddListener(juego.Detener);
    }

    /// <summary>
    /// Forgets the player names so the new game picks its own.
    /// </summary>
    private void Reiniciar()
    {
        nombres = null;
    }

    /// <summary>
    /// Stops listening to the game when the HUD goes away.
    /// </summary>
    void OnDestroy()
    {
        if (tablero != null)
        {
            tablero.EstadoAnimado -= Actualizar;
            tablero.JugadorAvanzo -= MostrarPA;
        }
        if (juego != null)
        {
            juego.PartidaReiniciada -= Reiniciar;
        }
    }

    /// <summary>
    /// Writes the state on the HUD. The first state of a game also picks the player names.
    /// </summary>
    /// <param name="estado">State the server just sent.</param>
    private void Actualizar(EstadoJuego estado)
    {
        if (nombres == null)
        {
            nombres = ElegirNombres(estado.players.Length);
        }

        // Server ids start at 1, like the J1..J6 cards.
        turno = estado.current_player - 1;
        int sigue = (turno + 1) % estado.players.Length;
        Jugador enTurno = estado.players[turno];

        nombreTurno.text = Etiqueta(turno);
        katakanaTurno.text = nombres[turno].katakana;
        siguiente.text = $"Sigue: {Etiqueta(sigue)}";
        rellenoTurno.color = tarjetas[turno].franja.color;

        for (int i = 0; i < estado.players.Length && i < tarjetas.Length; i++)
        {
            bool activo = i == turno;
            tarjetas[i].nombre.text = $"{Etiqueta(i)}\n<size=60%>{estado.players[i].role}</size>";
            tarjetas[i].pa.text = $"{estado.players[i].ap} PA";
            tarjetas[i].fondo.color = activo ? fondoActivo : fondoInactivo;
            tarjetas[i].contorno.SetActive(activo);
        }

        // A round ends when every player has played once, like Round in the backend notebook
        cuentaRonda.text = $"{estado.turn / estado.players.Length + 1}";
        cuentaTren.text = $"{estado.rescued} / {Constants.BORRACHOS_PARA_GANAR}";
        cuentaPerdidos.text = $"{estado.lost} / {Constants.PERDIDOS_PARA_PERDER}";
        cuentaDanio.text = $"{estado.damage} / {Constants.MARCADORES_PARA_COLAPSO}";
        Pintar(medidorTren, estado.rescued, llenoTren, vacioTren);
        Pintar(medidorPerdidos, estado.lost, llenoPeligro, vacioPeligro);
        Pintar(medidorDanio, estado.damage, llenoPeligro, vacioPeligro);

        paDisponibles.text = $"{enTurno.ap} PA";
        modo.text = juego.estrategia == Constants.ESTRATEGIA_ALEATORIA ? "ALEATORIA" : "ESTRATEGIA";
        if (!estado.running)
        {
            tituloInstruccion.text = "<b>Fin del juego</b>";
            detalleInstruccion.text = estado.outcome;
        }
        else
        {
            tituloInstruccion.text = $"<b>{enTurno.role}</b>";
            detalleInstruccion.text = enTurno.carrying ? "Lleva un borracho a la escalera" : $"Fase: {estado.phase}";
        }
    }

    /// <summary>
    /// Shows the AP a player has left on the square it just reached, on its card and, when it is
    /// the player in turn, on the ticket machine.
    /// </summary>
    /// <param name="id">Server id of the player, from 1.</param>
    /// <param name="ap">AP left on that square.</param>
    private void MostrarPA(int id, int ap)
    {
        tarjetas[id - 1].pa.text = $"{ap} PA";
        if (id - 1 == turno)
        {
            paDisponibles.text = $"{ap} PA";
        }
    }

    /// <summary>
    /// Picks different random names for every player.
    /// </summary>
    /// <param name="cantidad">How many players there are.</param>
    public static (string nombre, string katakana)[] ElegirNombres(int cantidad)
    {
        System.Random azar = new System.Random();
        (string nombre, string katakana)[] mezcla = ((string, string)[])NombresJugadores.lista.Clone();
        // Fisher-Yates shuffle, then keep the first ones
        for (int i = mezcla.Length - 1; i > 0; i--)
        {
            int j = azar.Next(i + 1);
            (mezcla[i], mezcla[j]) = (mezcla[j], mezcla[i]);
        }
        Debug.Assert(cantidad <= mezcla.Length, "Not enough names in NombresJugadores for every player");
        return mezcla[..Math.Min(cantidad, mezcla.Length)];
    }

    /// <summary>
    /// "J3 · Kenji" for the player at that index.
    /// </summary>
    private string Etiqueta(int indice)
    {
        return $"J{indice + 1} · {nombres[indice].nombre}";
    }

    /// <summary>
    /// Lights the first valor segments of a meter and dims the rest.
    /// </summary>
    private void Pintar(Transform medidor, int valor, Color lleno, Color vacio)
    {
        for (int i = 0; i < medidor.childCount; i++)
        {
            medidor.GetChild(i).GetComponent<Image>().color = i < valor ? lleno : vacio;
        }
    }

    /// <summary>
    /// Finds a part of the HUD by its path under this object, reporting the path when it is missing.
    /// </summary>
    private T Buscar<T>(string ruta) where T : Component
    {
        Transform parte = transform.Find(ruta);
        if (parte == null)
        {
            Debug.LogError($"HUD: '{ruta}' not found under {name}");
            return null;
        }
        return parte.GetComponentInChildren<T>();
    }
}
