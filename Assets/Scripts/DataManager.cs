using UnityEngine;
using System.Collections.Generic;

public class DataManager : MonoBehaviour
{
    // Esto permite que cualquier otro script acceda al DataManager fácilmente
    public static DataManager instance; 
    
    // Aquí guardaremos la lista de planetas leída del JSON
    public List<PlanetInfo> allPlanets;

    void Awake()
    {
        instance = this;
        LoadData();
    }

    void LoadData()
    {
        // 1. Buscamos el archivo en la carpeta Resources
        TextAsset jsonTextFile = Resources.Load<TextAsset>("planetsData");

        if (jsonTextFile != null)
        {
            // 2. Traducimos el texto JSON a nuestras clases de C#
            PlanetList data = JsonUtility.FromJson<PlanetList>(jsonTextFile.text);
            
            // 3. Lo guardamos en nuestra lista
            allPlanets = new List<PlanetInfo>(data.planets);
            Debug.Log("Datos cargados correctamente. Planetas encontrados: " + allPlanets.Count);
        }
        else
        {
            Debug.LogError("No se encontro el archivo planetsData.json en la carpeta Resources.");
        }
    }

    // Esta función la usarán los planetas para pedir su información
    public PlanetInfo GetPlanetByName(string searchName)
    {
        return allPlanets.Find(p => p.name == searchName);
    }
}