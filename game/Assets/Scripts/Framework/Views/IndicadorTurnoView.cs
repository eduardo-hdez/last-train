using UnityEngine;

/// <summary>
/// Moves the arrow of the turn indicator up and down over the player in turn,
/// so everyone can find whose turn it is at a glance.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public class IndicadorTurnoView : MonoBehaviour
{
    public Transform flecha;
    public float alturaBase = 2f;
    public float recorrido = 0.2f;
    public float velocidad = 0.5f;

    /// <summary>
    /// Sets the height of the arrow every frame, bouncing between the base height and the top of its path.
    /// </summary>
    void Update()
    {
        float altura = alturaBase + Mathf.PingPong(Time.time * velocidad, recorrido);
        flecha.localPosition = new Vector3(0, altura, 0);
    }
}
