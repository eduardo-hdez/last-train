using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Start screen: each ticket starts a game, one with our strategy and one with random players.
/// The HUD stays hidden while this screen is shown. The screen comes back when an "Inicio" button
/// stops the game, and when the server fails its LED board shows "Sin servicio" instead of the rules.
/// Goes on "Canvas Inicio" and finds its parts by their names in the hierarchy.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public class PantallaInicioController : MonoBehaviour
{
    public JuegoController juego;
    public GameObject hud;

    private GameObject reglas;
    private GameObject sinServicio;

    /// <summary>
    /// Finds the parts of the screen, writes the rules and starts listening to the game and the tickets.
    /// </summary>
    void Start()
    {
        reglas = Buscar("Pantalla LED/Reglas").gameObject;
        sinServicio = Buscar("Pantalla LED/Sin Servicio").gameObject;
        Buscar("Pantalla LED/Reglas/Valor Tren").GetComponent<TMP_Text>().text = $"{Constants.BORRACHOS_PARA_GANAR} = GANAN";
        Buscar("Pantalla LED/Reglas/Valor Perdidos").GetComponent<TMP_Text>().text = $"{Constants.PERDIDOS_PARA_PERDER} = PIERDEN";
        Buscar("Pantalla LED/Reglas/Valor Daño").GetComponent<TMP_Text>().text = $"{Constants.MARCADORES_PARA_COLAPSO} = COLAPSA";

        if (juego == null)
        {
            juego = FindAnyObjectByType<JuegoController>();
        }
        if (hud == null)
        {
            hud = FindAnyObjectByType<HudController>().gameObject;
        }
        juego.PartidaDetenida += Mostrar;
        juego.FalloServidor += MostrarSinServicio;

        Buscar("Maquina Boletos/Boleto Estrategia").GetComponent<Button>().onClick.AddListener(() => Jugar(Constants.ESTRATEGIA_ROLES));
        Buscar("Maquina Boletos/Boleto Aleatorio").GetComponent<Button>().onClick.AddListener(() => Jugar(Constants.ESTRATEGIA_ALEATORIA));

        Mostrar();
    }

    /// <summary>
    /// Stops listening to the game when the screen goes away.
    /// </summary>
    void OnDestroy()
    {
        if (juego != null)
        {
            juego.PartidaDetenida -= Mostrar;
            juego.FalloServidor -= MostrarSinServicio;
        }
    }

    /// <summary>
    /// Shows this screen with the rules on the LED board and hides the HUD.
    /// </summary>
    private void Mostrar()
    {
        reglas.SetActive(true);
        sinServicio.SetActive(false);
        hud.SetActive(false);
        gameObject.SetActive(true);
    }

    /// <summary>
    /// Shows this screen with "Sin servicio" on the LED board, so the players know why the game did not start.
    /// </summary>
    /// <param name="error">Reason the server gave; the game controller already logs it.</param>
    private void MostrarSinServicio(string error)
    {
        Mostrar();
        reglas.SetActive(false);
        sinServicio.SetActive(true);
    }

    /// <summary>
    /// Hides this screen, shows the HUD and starts a game with the strategy of the ticket.
    /// </summary>
    /// <param name="estrategia">Constants.ESTRATEGIA_ROLES or Constants.ESTRATEGIA_ALEATORIA.</param>
    private void Jugar(string estrategia)
    {
        hud.SetActive(true);
        gameObject.SetActive(false);
        juego.NuevaPartida(estrategia);
    }

    /// <summary>
    /// Finds a part of the screen by its path under this object, reporting the path when it is missing.
    /// Works for hidden parts too, like the "Sin servicio" message.
    /// </summary>
    private Transform Buscar(string ruta)
    {
        Transform parte = transform.Find(ruta);
        if (parte == null)
        {
            Debug.LogError($"Start screen: '{ruta}' not found under {name}");
        }
        return parte;
    }
}
