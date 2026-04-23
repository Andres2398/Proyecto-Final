using UnityEngine;

public class MoonOrbit : MonoBehaviour
{
    // El planeta padre (lo buscará automáticamente en el Start)
    private Transform parentPlanet; 
    
    [Header("Ajustes de órbita")]
    public float orbitSpeed = 50f; // Velocidad de la luna
    public Vector3 orbitAxis = Vector3.up; // Eje de giro (normalmente hacia arriba)

    void Start()
    {
        // Buscamos al objeto padre directo en la Jerarquía
        parentPlanet = transform.parent;

        if (parentPlanet == null)
        {
            Debug.LogError($"¡La luna {gameObject.name} no está dentro de ningún planeta en la Jerarquía!");
            enabled = false; // Desactivamos el script si no hay padre
        }
        else
        {
            // Opcional: Para que no empiecen todas en fila, les damos un ángulo aleatorio inicial
            float randomAngle = Random.Range(0f, 360f);
            transform.RotateAround(parentPlanet.position, orbitAxis, randomAngle);
        }
    }

    void Update()
    {
        // En cada fotograma, giramos alrededor de la posición del planeta padre
        if (parentPlanet != null)
        {
            transform.RotateAround(parentPlanet.position, orbitAxis, orbitSpeed * Time.deltaTime);
        }
    }
}