using UnityEngine;
using UnityEngine.SceneManagement; // Línea obligatoria para poder viajar entre escenas

public class MainMenuController : MonoBehaviour
{
    [Header("Ajustes de Escena")]
    [Tooltip("Escribir aqui el nombre exacto de la escena del sistema solar")]
    public string sceneToLoad = "SampleScene"; 

    // Esta función la llamaremos desde el botón "Jugar"
    public void StartSimulation()
    {
        Debug.Log("Iniciando viaje a la escena: " + sceneToLoad);
        SceneManager.LoadScene(sceneToLoad);
    }

    // Esta función la llamaremos desde el botón "Salir"
    public void QuitApp()
    {
        Debug.Log("Cerrando la aplicación...");
        // Application.Quit() cierra el juego, pero NO funciona dentro del editor de Unity, solo cuando lo exportas a PC/Móvil.
        Application.Quit(); 
    }
    public void StartQuiz()
    {
        
        Debug.Log("Viajando al Modo Quiz...");
        SceneManager.LoadScene("Quizz"); 
    }
    
}