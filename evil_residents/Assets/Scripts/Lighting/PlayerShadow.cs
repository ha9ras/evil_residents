using UnityEngine;

/// <summary>
/// Ensures the player model is included in the shadow caster pass.
/// 
/// When the moonlight (directional light) shines, the player's shadow should be
/// visible on the ground and walls. This script makes sure the player's Renderer
/// components are set up to cast shadows.
/// 
/// Attach this to the Player GameObject (or any object that should cast shadows).
/// </summary>
public class PlayerShadow : MonoBehaviour
{
    [Header("Shadow Settings")]
    [Tooltip("Should this object cast shadows?")]
    public bool castShadows = true;

    [Tooltip("Should this object receive shadows from other objects?")]
    public bool receiveShadows = true;

    private void Start()
    {
        SetupShadows();
    }

    /// <summary>
    /// Configures all Renderer components on this object (and children) to cast shadows.
    /// </summary>
    public void SetupShadows()
    {
        // Get all renderers on this object and its children (arms, body, weapon, etc.)
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            if (castShadows)
            {
                // ShadowCastingMode.On means this object will appear in the shadow map
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            else
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            renderer.receiveShadows = receiveShadows;
        }
    }

    // If settings change in the Inspector, reapply them
    private void OnValidate()
    {
        if (Application.isPlaying)
        {
            SetupShadows();
        }
    }
}
