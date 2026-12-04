using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// End screen: when the board finishes animating the last state of a game, it shows whether the players won
/// or why they lost, the final scoreboard and the strategy that was played, with a button to play again with
/// that strategy and one to go back to the start screen. Running out of turns counts as a loss, like in the backend.
/// The meters are built from the same segment prefab the HUD uses.
/// Goes on "Canvas Fin" and finds its parts by their names in the hierarchy.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public class PantallaFinController : MonoBehaviour
{
    public JuegoController juego;
    public TableroController tablero;
    public GameObject hud;
    public GameObject segmentoPrefab;
    public float segundosAntes = 1f;  // Pause so the last move of the game is seen on the board
    public Color colorVictoria = new Color(0.27843f, 0.78824f, 0.47843f);
    public Color colorDerrota = new Color(0.89804f, 0.28235f, 0.30196f);
    public Color llenoTren = new Color(0.36078f, 1f, 0.47843f);
    public Color vacioTren = new Color(0.0549f, 0.16471f, 0.07843f);
    public Color llenoPeligro = new Color(1f, 0.30196f, 0.30196f);
    public Color vacioPeligro = new Color(0.16471f, 0.0549f, 0.0549f);

    private GameObject contenido;
    private TMP_Text titulo;
    private TMP_Text subtitulo;
    private Image franja;
    private TMP_Text cuentaTren;
    private TMP_Text cuentaPerdidos;
    private TMP_Text cuentaDanio;
    private Transform medidorTren;
    private Transform medidorPerdidos;
    private Transform medidorDanio;
    private TMP_Text estrategia;

    /// <summary>
    /// Finds the parts of the screen, builds the meters and starts listening to the board, the game and the buttons.
    /// </summary>
    void Start()
    {
        contenido = Buscar("Contenido").gameObject;
        titulo = Buscar("Contenido/Letrero/Titulo").GetComponent<TMP_Text>();
        subtitulo = Buscar("Contenido/Letrero/Subtitulo").GetComponent<TMP_Text>();
        franja = Buscar("Contenido/Letrero/Franja").GetComponent<Image>();
        cuentaTren = Buscar("Contenido/Marcador/Cuenta Tren").GetComponent<TMP_Text>();
        cuentaPerdidos = Buscar("Contenido/Marcador/Cuenta Perdidos").GetComponent<TMP_Text>();
        cuentaDanio = Buscar("Contenido/Marcador/Cuenta Daño").GetComponent<TMP_Text>();
        medidorTren = Buscar("Contenido/Marcador/Medidor Tren");
        medidorPerdidos = Buscar("Contenido/Marcador/Medidor Perdidos");
        medidorDanio = Buscar("Contenido/Marcador/Medidor Daño");
        estrategia = Buscar("Contenido/Maquina Boletos/Encabezado/Estrategia").GetComponent<TMP_Text>();

        CrearSegmentos(medidorTren, Constants.BORRACHOS_PARA_GANAR);
        CrearSegmentos(medidorPerdidos, Constants.PERDIDOS_PARA_PERDER);
        CrearSegmentos(medidorDanio, Constants.MARCADORES_PARA_COLAPSO);

        if (juego == null)
        {
            juego = FindAnyObjectByType<JuegoController>();
        }
        if (tablero == null)
        {
            tablero = FindAnyObjectByType<TableroController>();
        }
        if (hud == null)
        {
            // The start screen may have hidden the HUD already
            hud = FindAnyObjectByType<HudController>(FindObjectsInactive.Include).gameObject;
        }
        tablero.EstadoAnimado += Revisar;
        juego.PartidaReiniciada += Ocultar;
        juego.PartidaDetenida += Ocultar;

        Buscar("Contenido/Maquina Boletos/Boton Otra Vez").GetComponent<Button>().onClick.AddListener(JugarOtraVez);
        Buscar("Contenido/Maquina Boletos/Boton Inicio").GetComponent<Button>().onClick.AddListener(juego.Detener);
    }

    /// <summary>
    /// Stops listening to the board and the game when the screen goes away.
    /// </summary>
    void OnDestroy()
    {
        if (tablero != null)
        {
            tablero.EstadoAnimado -= Revisar;
        }
        if (juego != null)
        {
            juego.PartidaReiniciada -= Ocultar;
            juego.PartidaDetenida -= Ocultar;
        }
    }

    /// <summary>
    /// Shows the screen once the board has animated the state that ended the game.
    /// </summary>
    /// <param name="estado">State the board just finished animating.</param>
    private void Revisar(EstadoJuego estado)
    {
        if (!estado.running)
        {
            StartCoroutine(Mostrar(estado));
        }
    }

    /// <summary>
    /// Waits a moment, writes the result, the final score and the strategy, and shows the screen over the board.
    /// </summary>
    private IEnumerator Mostrar(EstadoJuego estado)
    {
        yield return new WaitForSeconds(segundosAntes);

        bool gano = estado.outcome == Constants.RESULTADO_VICTORIA;
        titulo.text = gano ? "¡LLEGARON!" : "¡SE FUE EL TREN!";
        subtitulo.text = Motivo(estado.outcome);
        franja.color = gano ? colorVictoria : colorDerrota;

        cuentaTren.text = $"{estado.rescued} / {Constants.BORRACHOS_PARA_GANAR}";
        cuentaPerdidos.text = $"{estado.lost} / {Constants.PERDIDOS_PARA_PERDER}";
        cuentaDanio.text = $"{estado.damage} / {Constants.MARCADORES_PARA_COLAPSO}";
        Pintar(medidorTren, estado.rescued, llenoTren, vacioTren);
        Pintar(medidorPerdidos, estado.lost, llenoPeligro, vacioPeligro);
        Pintar(medidorDanio, estado.damage, llenoPeligro, vacioPeligro);
        estrategia.text = juego.estrategia == Constants.ESTRATEGIA_ALEATORIA ? "ALEATORIO" : "CON ESTRATEGIA";

        hud.SetActive(false);
        contenido.SetActive(true);
    }

    /// <summary>
    /// The line under the title: what happened, from the outcome the server reports.
    /// </summary>
    private string Motivo(string resultado)
    {
        switch (resultado)
        {
            case Constants.RESULTADO_VICTORIA:
                return "発車 · el tren salió con todos";
            case Constants.RESULTADO_PERDIDOS:
                return $"乗り遅れ · se perdieron {Constants.PERDIDOS_PARA_PERDER} amigos";
            case Constants.RESULTADO_COLAPSO:
                return "崩壊 · el izakaya se vino abajo";
            case Constants.RESULTADO_TIEMPO:
                return "終電 · no llegaron a tiempo";
            default:
                return resultado;
        }
    }

    /// <summary>
    /// Hides the screen, for a new game or when the game goes back to the start screen.
    /// </summary>
    private void Ocultar()
    {
        StopAllCoroutines();
        contenido.SetActive(false);
    }

    /// <summary>
    /// Starts a new game with the strategy that was just played.
    /// </summary>
    private void JugarOtraVez()
    {
        hud.SetActive(true);
        juego.NuevaPartida(juego.estrategia);
    }

    /// <summary>
    /// Fills a meter with one segment per step of the limit, side by side like the meters of the HUD.
    /// </summary>
    /// <param name="medidor">Empty row where the segments go.</param>
    /// <param name="cantidad">How many segments the meter has.</param>
    private void CrearSegmentos(Transform medidor, int cantidad)
    {
        RectTransform fila = (RectTransform)medidor;
        float separacion = cantidad > 10 ? 5.6f : 15f;
        float ancho = (fila.sizeDelta.x - separacion * (cantidad - 1)) / cantidad;
        float alto = fila.sizeDelta.y;
        for (int i = 0; i < cantidad; i++)
        {
            RectTransform segmento = (RectTransform)Instantiate(segmentoPrefab, medidor).transform;
            segmento.name = $"Segmento {i + 1}";
            segmento.sizeDelta = new Vector2(ancho, alto);
            segmento.anchoredPosition = new Vector2(ancho / 2 + i * (ancho + separacion), -alto / 2);
        }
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
    /// Finds a part of the screen by its path under this object, reporting the path when it is missing.
    /// Works for hidden parts too.
    /// </summary>
    private Transform Buscar(string ruta)
    {
        Transform parte = transform.Find(ruta);
        if (parte == null)
        {
            Debug.LogError($"End screen: '{ruta}' not found under {name}");
        }
        return parte;
    }
}
