using UnityEngine;

public class TimeManager : MonoBehaviour
{
    // Hacemos que sea un Singleton para que los planetas lo encuentren al instante
    public static TimeManager instance;

    // Esta variable será la que modifique nuestro Slider (1 = Normal, 5 = Rápido, -1 = Atrás)
    public float timeMultiplier = 1f; 

    void Awake()
    {
        instance = this;
    }

    // Esta es la función que conectaremos a tu Slider en la interfaz
    public void SetTimeMultiplier(float newMultiplier)
    {
        timeMultiplier = newMultiplier;
    }
}