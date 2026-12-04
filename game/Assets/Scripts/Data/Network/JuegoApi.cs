using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Talks to the Python server (backend/server.py) over HTTP and turns its JSON into EstadoJuego.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public class JuegoApi : IJuegoRepository
{
    public IEnumerator NuevoJuego(string estrategia, Action<EstadoJuego> alTerminar, Action<string> alFallar)
    {
        string ruta = $"/new_game?strategy={UnityWebRequest.EscapeURL(estrategia)}";
        return Enviar(UnityWebRequest.kHttpVerbPOST, ruta, alTerminar, alFallar);
    }

    public IEnumerator Paso(Action<EstadoJuego> alTerminar, Action<string> alFallar)
    {
        return Enviar(UnityWebRequest.kHttpVerbPOST, "/step", alTerminar, alFallar);
    }

    public IEnumerator Estado(Action<EstadoJuego> alTerminar, Action<string> alFallar)
    {
        return Enviar(UnityWebRequest.kHttpVerbGET, "/state", alTerminar, alFallar);
    }

    /// <summary>
    /// Sends one request without a body and reads the answer as the game state.
    /// </summary>
    /// <param name="metodo">HTTP method.</param>
    /// <param name="ruta">Path and query after the server URL.</param>
    private IEnumerator Enviar(string metodo, string ruta, Action<EstadoJuego> alTerminar, Action<string> alFallar)
    {
        using (UnityWebRequest www = new UnityWebRequest(Constants.URL_SERVIDOR + ruta, metodo))
        {
            www.downloadHandler = new DownloadHandlerBuffer();
            www.SetRequestHeader("Content-Type", "application/json");

            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                alFallar($"{metodo} {ruta}: {www.error} {www.downloadHandler.text}");
                yield break;
            }

            EstadoJuego estado;
            try
            {
                estado = JsonUtility.FromJson<EstadoJuego>(www.downloadHandler.text);
            }
            catch (ArgumentException e)
            {
                alFallar($"{metodo} {ruta}: invalid JSON: {e.Message}");
                yield break;
            }
            alTerminar(estado);
        }
    }
}
