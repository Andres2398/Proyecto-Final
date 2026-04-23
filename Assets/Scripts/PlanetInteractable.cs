using UnityEngine;
using TMPro;

public class PlanetInteractable : MonoBehaviour
{   


    [Header("Lunas")]
    public GameObject moonsContainer;


    [Header("Identificador (Ej: Earth)")]
    public string planetId;

    [Header("Conexión UI")]
    public GameObject infoPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    
    // ¡Nuevos textos!
    public TextMeshProUGUI massText;
    public TextMeshProUGUI diameterText;
    public TextMeshProUGUI moonsText;


    [Header("Cámara")]
    public float focusDistance = 5f; // A qué distancia se pondrá la cámara

    public void SelectPlanet()
    {
        PlanetInfo myData = DataManager.instance.GetPlanetByName(planetId);

        if (myData != null)
        {
            infoPanel.SetActive(true);
            titleText.text = myData.name;
            descriptionText.text = myData.description;
            
            // Si conectaste los textos en el Inspector, los rellenamos:
            if(massText != null) massText.text = "Masa: " + myData.mass + " kg";
            if(diameterText != null) diameterText.text = "Diámetro: " + myData.diameter + " km";
            
            // Para las lunas, como es una lista, podemos contarlas:
            if(moonsText != null) moonsText.text = "Lunas: " + myData.moons.Count;
        }

        if (CameraController.instance != null)
        {
            CameraController.instance.FocusOnPlanet(this.transform, focusDistance);
        }

        if (moonsContainer != null)
        {
        moonsContainer.SetActive(true);
        }




    }

    void OnMouseDown()
    {
    SelectPlanet(); // Llama a la función de arriba
    }

    public void HideMoons()
    {   
    if (moonsContainer != null)
    {
        moonsContainer.SetActive(false);
    }
    }




}