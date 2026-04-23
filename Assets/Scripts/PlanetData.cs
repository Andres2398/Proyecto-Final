using System;
using System.Collections.Generic;

[Serializable]
public class PlanetInfo
{
    public string position;
    public string name;
    public string image;
    public string velocity;
    public string distance;
    public string mass;
    public string diameter;
    public string description;
    
    // Como las lunas son una lista de textos en el JSON, usamos List<string>
    // Le ponemos = new List<string>() para que no dé error si un planeta no tiene lunas (como Mercurio o Venus)
    public List<string> moons = new List<string>(); 
}

[Serializable]
public class PlanetList
{
    // Esta palabra "planets" debe coincidir con la que pusimos al principio del archivo JSON
    public PlanetInfo[] planets;
}