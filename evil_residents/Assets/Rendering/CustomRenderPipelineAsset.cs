using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Asset that tells Unity to use our custom render pipeline.
/// Create via: Right-click in Project → Create → Rendering → Custom Render Pipeline Asset
/// Then assign it in: Edit → Project Settings → Graphics → Scriptable Render Pipeline Settings
/// </summary>
[CreateAssetMenu(menuName = "Rendering/Custom Render Pipeline Asset")]
public class CustomRenderPipelineAsset : RenderPipelineAsset<CustomRenderPipeline>
{
    // --- Configurable settings (shown in Inspector when you click the asset) ---

    [Header("Lighting Settings")]
    [Tooltip("Ambient light color — the base light that fills all shadows so they're not pitch black.")]
    public Color ambientColor = new Color(0.05f, 0.05f, 0.1f, 1f); // dark blue-gray

    [Header("Flashlight Shadow Settings")]
    [Tooltip("Resolution of the shadow map texture. Higher = sharper shadows, but slower.")]
    public ShadowMapResolution shadowMapResolution = ShadowMapResolution._2048;

    [Tooltip("Small offset to prevent shadow acne artifacts.")]
    [Range(0.001f, 0.05f)]
    public float shadowBias = 0.005f;

    /// <summary>
    /// Unity calls this to create our pipeline. This is the entry point.
    /// </summary>
    protected override RenderPipeline CreatePipeline()
    {
        return new CustomRenderPipeline(this);
    }

    /// <summary>
    /// Shadow map resolution options.
    /// </summary>
    public enum ShadowMapResolution
    {
        _1024 = 1024,
        _2048 = 2048,
        _4096 = 4096
    }
}
