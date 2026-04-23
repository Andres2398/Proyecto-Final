using UnityEngine;

public class SelfRotation : MonoBehaviour
{
    [Header("Ajustes de Rotación")]
    [Tooltip("Velocidad a la que el planeta gira sobre sí mismo (su Día)")]
    public float spinSpeed = 20f; 
    
    // El eje de rotación (por defecto es el eje Y, hacia arriba)
    public Vector3 spinAxis = Vector3.up; 

    void Update()
    {
        // Por defecto la velocidad normal es 1
        float currentMultiplier = 1f; 

        // Si el TimeManager existe en la escena, cogemos el valor de tu Slider
        if (TimeManager.instance != null)
        {
            currentMultiplier = TimeManager.instance.timeMultiplier;
        }

        // Rotamos el objeto sobre su propio eje (Space.Self) 
        transform.Rotate(spinAxis, spinSpeed * currentMultiplier * Time.deltaTime, Space.Self);
    }
}