using UnityEngine;

/// <summary>
/// Places the city decoration that repeats many times: the windows on the front of every building.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public class CiudadController : MonoBehaviour
{
    public GameObject ventanaPrefab;
    public Transform[] edificios;
    public float[] profundidades;
    public int[] columnasVentanas;
    public int[] filasVentanas;

    /// <summary>
    /// Builds the windows once, when the scene starts.
    /// </summary>
    void Start()
    {
        CrearVentanas();
    }

    /// <summary>
    /// Fills the front of each building with a grid of windows, centered on the building.
    /// </summary>
    private void CrearVentanas()
    {
        for (int i = 0; i < edificios.Length; i++)
        {
            Vector3 centro = edificios[i].position;
            float fachada = centro.z - profundidades[i] / 2;
            float primeraColumna = centro.x - (columnasVentanas[i] - 1) * Constants.SEPARACION_VENTANAS_X / 2;

            for (int fila = 0; fila < filasVentanas[i]; fila++)
            {
                for (int columna = 0; columna < columnasVentanas[i]; columna++)
                {
                    float x = primeraColumna + columna * Constants.SEPARACION_VENTANAS_X;
                    float y = Constants.ALTURA_PRIMERA_VENTANA + fila * Constants.SEPARACION_VENTANAS_Y;
                    Instantiate(ventanaPrefab, new Vector3(x, y, fachada), Quaternion.identity, edificios[i]);
                }
            }
        }
    }
}
