using UnityEngine;

/// <summary>
/// Example state of the izakaya board for the interface prototype: J1's turn.
/// Holds the floor plan (walls, cracks, doors, tatami, tiles and subway stairs) and where the
/// players, tokens, drunk, mess and fights are. These are sample values: when the agents model
/// sends the real map, only these lists change.
/// Standard coding documentation can be found in
/// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments
/// </summary>
public static class EstadoTablero
{
    public static Vector3[] murosVerticales = new Vector3[]
    {
        new Vector3(0.5f, 0.35f, 1f),
        new Vector3(0.5f, 0.35f, 2f),
        new Vector3(0.5f, 0.35f, 3f),
        new Vector3(0.5f, 0.35f, 4f),
        new Vector3(0.5f, 0.35f, 5f),
        new Vector3(0.5f, 0.35f, 7f),
        new Vector3(0.5f, 0.35f, 8f),
        new Vector3(6.5f, 0.35f, 1f),
        new Vector3(6.5f, 0.35f, 2f),
        new Vector3(6.5f, 0.35f, 4f),
        new Vector3(6.5f, 0.35f, 5f),
        new Vector3(6.5f, 0.35f, 6f),
        new Vector3(6.5f, 0.35f, 7f),
        new Vector3(6.5f, 0.35f, 8f),
        new Vector3(2.5f, 0.35f, 8f),
        new Vector3(2.5f, 0.35f, 7f),
        new Vector3(2.5f, 0.35f, 6f),
        new Vector3(2.5f, 0.35f, 4f),
        new Vector3(2.5f, 0.35f, 3f),
        new Vector3(2.5f, 0.35f, 2f),
        new Vector3(2.5f, 0.35f, 1f),
        new Vector3(4.5f, 0.35f, 6f),
        new Vector3(4.5f, 0.35f, 5f),
        new Vector3(4.5f, 0.35f, 4f),
        new Vector3(4.5f, 0.35f, 3f),
        new Vector3(4.5f, 0.35f, 2f)
    };

    public static Vector3[] murosHorizontales = new Vector3[]
    {
        new Vector3(1f, 0.35f, 0.5f),
        new Vector3(2f, 0.35f, 0.5f),
        new Vector3(4f, 0.35f, 0.5f),
        new Vector3(5f, 0.35f, 0.5f),
        new Vector3(6f, 0.35f, 0.5f),
        new Vector3(1f, 0.35f, 8.5f),
        new Vector3(2f, 0.35f, 8.5f),
        new Vector3(3f, 0.35f, 8.5f),
        new Vector3(5f, 0.35f, 8.5f),
        new Vector3(6f, 0.35f, 8.5f),
        new Vector3(3f, 0.35f, 6.5f),
        new Vector3(5f, 0.35f, 5.5f),
        new Vector3(2f, 0.35f, 3.5f),
        new Vector3(6f, 0.35f, 3.5f),
        new Vector3(4f, 0.35f, 2.5f),
        new Vector3(2f, 0.35f, 1.5f)
    };

    public static Vector3[] grietasVerticales = new Vector3[0];

    public static Vector3[] grietasHorizontales = new Vector3[0];

    public static Vector3[] puertasVerticales = new Vector3[]
    {
        new Vector3(2.5f, 0.35f, 5f),
        new Vector3(4.5f, 0.35f, 1f)
    };

    public static Vector3[] puertasHorizontales = new Vector3[]
    {
        new Vector3(4f, 0.35f, 6.5f),
        new Vector3(6f, 0.35f, 5.5f),
        new Vector3(1f, 0.35f, 3.5f),
        new Vector3(5f, 0.35f, 3.5f),
        new Vector3(3f, 0.35f, 2.5f),
        new Vector3(1f, 0.35f, 1.5f)
    };

    public static Vector3[] puertasAbiertasVerticales = new Vector3[]
    {
        new Vector3(0.5f, 0.35f, 6f),
        new Vector3(6.5f, 0.35f, 3f)
    };

    public static Vector3[] puertasAbiertasHorizontales = new Vector3[]
    {
        new Vector3(4f, 0.35f, 8.5f),
        new Vector3(3f, 0.35f, 0.5f)
    };

    public static Vector3[] escaleras = new Vector3[]
    {
        new Vector3(4f, 0f, 9f),
        new Vector3(0f, 0f, 6f),
        new Vector3(7f, 0f, 3f),
        new Vector3(3f, 0f, 0f)
    };

    public static Vector3[] pisosTatami = new Vector3[]
    {
        new Vector3(1f, 0f, 3f),
        new Vector3(2f, 0f, 3f),
        new Vector3(1f, 0f, 2f),
        new Vector3(2f, 0f, 2f),
        new Vector3(3f, 0f, 2f),
        new Vector3(4f, 0f, 2f),
        new Vector3(3f, 0f, 1f),
        new Vector3(4f, 0f, 1f),
        new Vector3(5f, 0f, 3f),
        new Vector3(6f, 0f, 3f),
        new Vector3(5f, 0f, 2f),
        new Vector3(6f, 0f, 2f),
        new Vector3(5f, 0f, 1f),
        new Vector3(6f, 0f, 1f)
    };

    public static Vector3[] pisosAzulejo = new Vector3[]
    {
        new Vector3(3f, 0f, 6f),
        new Vector3(4f, 0f, 6f),
        new Vector3(3f, 0f, 5f),
        new Vector3(4f, 0f, 5f),
        new Vector3(3f, 0f, 4f),
        new Vector3(4f, 0f, 4f),
        new Vector3(3f, 0f, 3f),
        new Vector3(4f, 0f, 3f),
        new Vector3(5f, 0f, 5f),
        new Vector3(6f, 0f, 5f),
        new Vector3(5f, 0f, 4f),
        new Vector3(6f, 0f, 4f),
        new Vector3(1f, 0f, 1f),
        new Vector3(2f, 0f, 1f)
    };

    public static Vector3[] posicionesJugadores = new Vector3[]
    {
        new Vector3(3f, 0f, 3f),
        new Vector3(1f, 0f, 4f),
        new Vector3(5f, 0f, 7f),
        new Vector3(7f, 0f, 5f),
        new Vector3(2f, 0f, 7f),
        new Vector3(4f, 0f, 0f)
    };

    public static int jugadorEnTurno = 0;

    public static Vector3[] fichas = new Vector3[]
    {
        new Vector3(1f, 0f, 2f),
        new Vector3(6f, 0f, 7f)
    };

    public static Vector3[] borrachos = new Vector3[]
    {
        new Vector3(4f, 0f, 6f)
    };

    public static Vector3[] desordenes = new Vector3[]
    {
        new Vector3(5f, 0f, 3f),
        new Vector3(2f, 0f, 1f)
    };

    public static Vector3[] peleas = new Vector3[]
    {
        new Vector3(5f, 0f, 4f),
        new Vector3(1f, 0f, 7f)
    };

    public static Vector3[] casillasAlcance = new Vector3[]
    {
        new Vector3(3f, 0f, 0f),
        new Vector3(3f, 0f, 1f),
        new Vector3(4f, 0f, 1f),
        new Vector3(3f, 0f, 2f),
        new Vector3(4f, 0f, 2f),
        new Vector3(4f, 0f, 3f),
        new Vector3(3f, 0f, 4f),
        new Vector3(4f, 0f, 4f),
        new Vector3(2f, 0f, 5f),
        new Vector3(3f, 0f, 5f),
        new Vector3(4f, 0f, 5f),
        new Vector3(3f, 0f, 6f),
        new Vector3(4f, 0f, 6f)
    };

    public static Vector3[] ruta = new Vector3[]
    {
        new Vector3(3f, 0.06f, 4f),
        new Vector3(3f, 0.06f, 5f)
    };

    public static int costoRuta = 2;
}
