using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Walks a player through the squares the server says it entered, one hop per square,
/// and carries the drunk it is taking to the street lying over its head.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public class JugadorView : MonoBehaviour
{
    public float alturaPaso = 0.2f;
    public float alturaSaltoLargo = 1.5f;
    public Vector3 posicionCarga = new Vector3(-0.1f, 0.78f, 0f);  // Over the head, centered on it

    public bool Moviendose { get; private set; }

    private GameObject cargado;

    /// <summary>
    /// Keeps the carried drunk on the player while it moves.
    /// </summary>
    void Update()
    {
        if (cargado != null)
        {
            cargado.transform.position = transform.position + posicionCarga;
        }
    }

    /// <summary>
    /// Starts walking through the given points in order.
    /// </summary>
    /// <param name="puntos">Board positions of the squares entered, in order.</param>
    /// <param name="segundosPorCasilla">Time to go from one square to the next.</param>
    /// <param name="alLlegar">Called with the index of each point when the player lands on it.</param>
    public void Recorrer(Vector3[] puntos, float segundosPorCasilla, Action<int> alLlegar)
    {
        StopAllCoroutines();
        StartCoroutine(RecorrerCorrutina(puntos, segundosPorCasilla, alLlegar));
    }

    /// <summary>
    /// Shows or hides the drunk the player carries.
    /// </summary>
    /// <param name="prefab">Drunk prefab, or null when the player carries nothing.</param>
    public void Cargar(GameObject prefab)
    {
        if (prefab == null)
        {
            Destroy(cargado);
            cargado = null;
        }
        else if (cargado == null)
        {
            cargado = Instantiate(prefab, transform.position + posicionCarga, Quaternion.identity, transform.parent);
            // The ring marks a drunk lying on the floor, not one being carried
            cargado.transform.Find("Aro").gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Hops from square to square. A point that is not next to the previous one (a knocked out
    /// player sent to the street) is crossed with one long, high jump.
    /// </summary>
    private IEnumerator RecorrerCorrutina(Vector3[] puntos, float segundosPorCasilla, Action<int> alLlegar)
    {
        Moviendose = true;
        for (int i = 0; i < puntos.Length; i++)
        {
            Vector3 destino = puntos[i];
            Vector3 origen = transform.position;
            bool lejos = Vector3.Distance(origen, destino) > 1.5f;
            float duracion = lejos ? segundosPorCasilla * 3 : segundosPorCasilla;
            float altura = lejos ? alturaSaltoLargo : alturaPaso;

            for (float t = 0; t < duracion; t += Time.deltaTime)
            {
                float k = t / duracion;
                transform.position = Vector3.Lerp(origen, destino, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * altura;
                yield return null;
            }
            transform.position = destino;
            alLlegar?.Invoke(i);
        }
        Moviendose = false;
    }
}
