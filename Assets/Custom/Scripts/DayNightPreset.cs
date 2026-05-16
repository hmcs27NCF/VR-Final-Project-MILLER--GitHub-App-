using UnityEngine;

/**
 * From my Zen Garden project, courtesy of this tutorial: https://www.youtube.com/watch?v=m9hj9PdO328&t=35s
 * 
 * Watching it taught me about Scriptable Objects, lighting mechanics and saving elements between scenes.
 * I definitely couldn't have figured this out on my own.
 */

// ScriptableObjects are files saved between scenes afaik. This lets me right click Assets -> Create (new instance of this script).
[CreateAssetMenu(fileName = "DayNightPreset", menuName = "Scriptable Objects/DayNightPreset")]

// This lets me change variables / properties of the script in the inspector.
[System.Serializable]

public class DayNightPreset : ScriptableObject
{
    // Color gradients for lighting.
    public Gradient AmbientColor;
    public Gradient DirectionalColor;
    public Gradient FogColor;

}
