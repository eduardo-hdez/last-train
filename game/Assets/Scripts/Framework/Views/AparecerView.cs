using System.Collections;
using UnityEngine;

/// <summary>
/// Makes a board piece grow from nothing when it appears and shrink before it is destroyed,
/// so changes on the board are easy to follow.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public class AparecerView : MonoBehaviour
{
    public float duracion = 0.2f;

    private Vector3 escala;

    /// <summary>
    /// Keeps the prefab scale and hides the piece until it grows.
    /// </summary>
    void Awake()
    {
        escala = transform.localScale;
        transform.localScale = Vector3.zero;
    }

    /// <summary>
    /// Grows the piece to its prefab scale.
    /// </summary>
    void Start()
    {
        StartCoroutine(Escalar(Vector3.zero, escala, false));
    }

    /// <summary>
    /// Shrinks the piece and destroys it.
    /// </summary>
    public void Desaparecer()
    {
        StopAllCoroutines();
        StartCoroutine(Escalar(transform.localScale, Vector3.zero, true));
    }

    /// <summary>
    /// Changes the scale smoothly over duracion seconds.
    /// </summary>
    private IEnumerator Escalar(Vector3 desde, Vector3 hasta, bool destruir)
    {
        for (float t = 0; t < duracion; t += Time.deltaTime)
        {
            transform.localScale = Vector3.Lerp(desde, hasta, Mathf.SmoothStep(0, 1, t / duracion));
            yield return null;
        }
        transform.localScale = hasta;
        if (destruir)
        {
            Destroy(gameObject);
        }
    }
}
