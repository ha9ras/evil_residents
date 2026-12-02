using UnityEngine;
using UnityEngine.Rendering;

public class CustomPostProcessProfile : MonoBehaviour
{
    [Header("Cinematic Grading")]
    [Range(0f, 2f)] public float contrast = 1.2f;
    
    [Header("Film Grain")]
    [Range(0f, 1f)] public float grainAmount = 0.08f;
    
    [Header("Claustrophobia Vignette")]
    [Range(0f, 2f)] public float vignetteIntensity = 0.8f;
    [Range(0f, 1f)] public float vignetteSharpness = 0.2f;
}
