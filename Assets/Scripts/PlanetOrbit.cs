using UnityEngine;

public class PlanetOrbit : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform target; // El Sol

    [Header("Forma de la Órbita")]
    [Tooltip("Distancia X (Ancho)")]
    public float axisX = 10f; 
    [Tooltip("Distancia Z (Profundidad)")]
    public float axisZ = 10f; // Si X y Z son iguales, es un círculo. Si son diferentes, es elipse.

    [Header("Ajustes")]
    public float orbitSpeed = 1f; // Velocidad base

    // Aquí guardamos el ángulo actual del planeta
    private float currentAngle = 0f;

    void Start()
    {
        // 1. Elegimos un ángulo al azar al empezar (en radianes, que es como funcionan las matemáticas espaciales)
        currentAngle = Random.Range(0f, Mathf.PI * 2f); 
    }

    void Update()
    {
        if (target != null)
        {
            // 2. Gestionamos tu máquina del tiempo exactamente igual que hiciste tú
            float currentMultiplier = 1f; 
            if (TimeManager.instance != null)
            {
                currentMultiplier = TimeManager.instance.timeMultiplier;
            }

            // 3. Avanzamos el ángulo (Velocidad * Tiempo * Multiplicador)
            currentAngle += orbitSpeed * currentMultiplier * Time.deltaTime;

            // 4. Magia matemática: Calculamos la X y la Z para hacer la elipse
            float x = Mathf.Cos(currentAngle) * axisX;
            float z = Mathf.Sin(currentAngle) * axisZ;

            // 5. Colocamos el planeta en esa posición
            transform.position = target.position + new Vector3(x, 0f, z);
        }
    }
}