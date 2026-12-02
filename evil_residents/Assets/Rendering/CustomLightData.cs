using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Packages light properties and sends them to the GPU as global shader properties.
/// 
/// This script sits in the scene and feeds light data (position, direction, color, etc.)
/// to our custom shaders every frame. It supports:
/// - One directional light (moonlight) for the outdoor ambient
/// - One spotlight (flashlight) for the player's flashlight
/// 
/// Attach this to any GameObject in the scene (or let the pipeline manage it).
/// </summary>
public class CustomLightData : MonoBehaviour
{
    [Header("Directional Light (Moon)")]
    [Tooltip("Assign the scene's directional light here")]
    public Light directionalLight;

    [Header("Spotlight (Flashlight)")]
    [Tooltip("Assign the player's flashlight spotlight here")]
    public Light spotLight;

    /// <summary>
    /// Sends all light data to the GPU. Called by CustomRenderPipeline each frame.
    /// </summary>
    public void SetupLightData(CommandBuffer cmd)
    {
        // --- DIRECTIONAL LIGHT (Moon) ---
        if (directionalLight != null && directionalLight.type == LightType.Directional)
        {
            // Light shines in the -forward direction of its transform
            Vector4 dir = -directionalLight.transform.forward;
            cmd.SetGlobalVector("_MainLightDirection", dir);
            cmd.SetGlobalColor("_MainLightColor", directionalLight.color * directionalLight.intensity);
        }
        else
        {
            // Default fallback: slight downward moonlight
            cmd.SetGlobalVector("_MainLightDirection", new Vector4(0.3f, 0.8f, 0.2f, 0f));
            cmd.SetGlobalColor("_MainLightColor", new Color(0.3f, 0.35f, 0.5f) * 0.4f);
        }

        // --- SPOTLIGHT (Flashlight) ---
        if (spotLight != null && spotLight.type == LightType.Spot)
        {
            cmd.SetGlobalVector("_SpotLightPosition", spotLight.transform.position);
            cmd.SetGlobalVector("_SpotLightDirection", -spotLight.transform.forward);
            cmd.SetGlobalColor("_SpotLightColor", spotLight.color * spotLight.intensity);
            cmd.SetGlobalFloat("_SpotLightRange", spotLight.range);
            cmd.SetGlobalFloat("_SpotLightAngle", spotLight.spotAngle * Mathf.Deg2Rad);

            // Light-space matrices for shadow mapping
            Matrix4x4 lightView = Matrix4x4.TRS(
                spotLight.transform.position,
                spotLight.transform.rotation,
                Vector3.one
            ).inverse;

            Matrix4x4 lightProj = Matrix4x4.Perspective(
                spotLight.spotAngle,
                1f, // square shadow map
                spotLight.shadowNearPlane > 0 ? spotLight.shadowNearPlane : 0.1f,
                spotLight.range
            );

            Matrix4x4 lightVP = lightProj * lightView;
            cmd.SetGlobalMatrix("_SpotLightViewProjection", lightVP);
        }
    }

    /// <summary>
    /// Gets the directional light's view-projection matrix for shadow mapping.
    /// </summary>
    public Matrix4x4 GetDirectionalLightVP(Camera camera)
    {
        if (directionalLight == null) return Matrix4x4.identity;

        // Create an orthographic projection from the directional light's perspective
        // covering the area around the camera
        Vector3 lightDir = directionalLight.transform.forward;
        Vector3 lightPos = camera.transform.position - lightDir * 50f; // 50 units behind

        Matrix4x4 lightView = Matrix4x4.TRS(lightPos, directionalLight.transform.rotation, Vector3.one).inverse;

        // Orthographic projection for directional light (covers a 60x60 unit area)
        float orthoSize = 30f;
        Matrix4x4 lightProj = Matrix4x4.Ortho(
            -orthoSize, orthoSize,
            -orthoSize, orthoSize,
            0.1f, 100f
        );

        return lightProj * lightView;
    }
}
