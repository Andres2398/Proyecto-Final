using UnityEngine;
using UnityEngine.SceneManagement; 

public class NavigationManager : MonoBehaviour
{
    [Header("Menú Lateral")]
    public GameObject sideMenuPanel;
    public GameObject menuToggleButton; // Aquí guardaremos tu botón ≡

    [Header("Secciones")]
    public GameObject viewEducational;
    public GameObject viewQuiz;
    public GameObject viewSimulator;

    // Esta función ahora abre el menú y Oculta el botón
    public void ToggleMenu()
    {
        sideMenuPanel.SetActive(true);       // Enciende el menú
        menuToggleButton.SetActive(false);   // Apaga el botón ≡
    }

    private void HideAllViews()
    {
        viewEducational.SetActive(false);
        viewQuiz.SetActive(false);
        viewSimulator.SetActive(false);
    }

    // Al entrar en una sección: cerramos el menú y VOLVEMOS A ENCENDER el botón ≡
    public void ShowEducational() 
    { 
        HideAllViews(); 
        viewEducational.SetActive(true); 
        sideMenuPanel.SetActive(false); 
        menuToggleButton.SetActive(true); 
    }
    
    public void ShowQuiz() 
    { 
        HideAllViews(); 
        viewQuiz.SetActive(true); 
        sideMenuPanel.SetActive(false); 
        menuToggleButton.SetActive(true); 
    }
    
    public void ShowSimulator() 
    { 
        HideAllViews(); 
        viewSimulator.SetActive(true); 
        sideMenuPanel.SetActive(false); 
        menuToggleButton.SetActive(true); 
    }

    
    public void ExitToMainMenu()
    {
        Debug.Log("Regresando al Menú Principal desde el Sistema Solar...");
        SceneManager.LoadScene(0); // Cargamos la escena 0 (MainMenu)
    }
}