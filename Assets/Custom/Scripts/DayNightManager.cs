using UnityEngine;

/**
 * From my Zen Garden project, courtesy of this tutorial: https://www.youtube.com/watch?v=m9hj9PdO328&t=35s
 * 
 * Watching it taught me about Scriptable Objects, lighting mechanics and saving elements between scenes.
 * I definitely couldn't have figured this out on my own.
 */

[ExecuteAlways] // Lets me test out Update() and Start() methods in edit mode
public class DayNightManager : MonoBehaviour
{
    // References
    [SerializeField] private Light DirectionalLight;
    [SerializeField] private DayNightPreset Preset;
    // Variables
    [SerializeField, Range(0, 24)] private float TimeOfDay;

    // Adjusts Unity's built-in lighting based on the TimeOfDay range value
    private void UpdateLighting(float timePercent)
    {
        RenderSettings.ambientLight = Preset.AmbientColor.Evaluate(timePercent);
        RenderSettings.fogColor = Preset.FogColor.Evaluate(timePercent);

        // Find a DirectionalLight if there isn't one already set
        if (DirectionalLight != null)
        {
            DirectionalLight.color = Preset.DirectionalColor.Evaluate(timePercent);
            DirectionalLight.transform.localRotation = Quaternion.Euler(new Vector3((timePercent * 360f) - 90f, 170, 0));
        }
    }

    private void Update()
    {
        if (Preset == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            TimeOfDay += Time.deltaTime; // DeltaTime instead of frame updates
            TimeOfDay %= 24; // The ever-confounding modulo
            UpdateLighting(TimeOfDay / 24f);
        }
        else
        {
            UpdateLighting(TimeOfDay / 24f);
        }
    }
}
