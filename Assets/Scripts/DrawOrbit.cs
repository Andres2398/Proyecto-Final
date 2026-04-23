using UnityEngine;

// Obliga a Unity a añadir un LineRenderer y también nos aseguramos de que haya un PlanetOrbit
[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(PlanetOrbit))] 
public class DrawOrbit : MonoBehaviour
{
    [Header("Ajustes Visuales")]
    public int segments = 100; // Cuantos más segmentos, más suave la curva
    public float lineWidth = 0.2f; // Grosor de la línea

    private LineRenderer line;
    private PlanetOrbit planetOrbit; // Referencia al script que mueve el planeta

    void Start()
    {
        line = GetComponent<LineRenderer>();
        // 1. Agarramos el script de movimiento de este mismo planeta
        planetOrbit = GetComponent<PlanetOrbit>(); 
        
        // Configuramos la línea
        line.positionCount = segments + 1;
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;
        line.useWorldSpace = true; 

        DrawEllipticalOrbit();
    }

    void DrawEllipticalOrbit()
    {
        // Si el planeta no tiene un Sol asignado, no dibujamos nada
        if (planetOrbit.target == null) return;

        float angle = 0f;

        for (int i = 0; i < (segments + 1); i++)
        {
            // 2. Usamos los mismos Ejes X y Z
            float x = Mathf.Cos(Mathf.Deg2Rad * angle) * planetOrbit.axisX;
            float z = Mathf.Sin(Mathf.Deg2Rad * angle) * planetOrbit.axisZ;

            // 3. Colocamos el punto alrededor de la posición del Sol (target)
            line.SetPosition(i, planetOrbit.target.position + new Vector3(x, 0, z));

            // Sumamos el ángulo para el siguiente punto
            angle += (360f / segments);
        }
    }
}