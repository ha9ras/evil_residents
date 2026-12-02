using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Custom Scriptable Render Pipeline (SRP).
/// Includes custom Blinn-Phong lighting, spotlight shadow mapping, and post-processing.
/// </summary>
public class CustomRenderPipeline : RenderPipeline
{
    private CustomRenderPipelineAsset pipelineAsset;
    private ShadowMapPass shadowMapPass;

    private ShaderTagId customLitShaderTag = new ShaderTagId("CustomLit");
    private ShaderTagId unlitShaderTag = new ShaderTagId("SRPDefaultUnlit");

    private Material postProcessMaterial;

    public CustomRenderPipeline(CustomRenderPipelineAsset asset)
    {
        pipelineAsset = asset;
        Shader.SetGlobalColor("_AmbientColor", pipelineAsset.ambientColor);
        GraphicsSettings.useScriptableRenderPipelineBatching = true;

        shadowMapPass = new ShadowMapPass(
            (int)pipelineAsset.shadowMapResolution,
            pipelineAsset.shadowBias
        );

        Shader ppShader = Shader.Find("Hidden/CustomPostProcess");
        if (ppShader != null) postProcessMaterial = new Material(ppShader);
    }

    protected override void Render(ScriptableRenderContext context, Camera[] cameras)
    {
        foreach (Camera camera in cameras)
        {
            RenderCamera(context, camera);
        }
    }

    private void RenderCamera(ScriptableRenderContext context, Camera camera)
    {
        context.SetupCameraProperties(camera);

        if (!camera.TryGetCullingParameters(out ScriptableCullingParameters cullingParams))
            return;
        CullingResults cullingResults = context.Cull(ref cullingParams);

        // Setup Post-Processing Render Target if active
        CustomPostProcessProfile profile = camera.GetComponent<CustomPostProcessProfile>();
        bool usePostProcess = profile != null && postProcessMaterial != null && camera.cameraType == CameraType.Game;
        int colorBufferId = Shader.PropertyToID("_CameraColorTexture");

        CommandBuffer cmd = new CommandBuffer { name = "Render Camera" };

        if (usePostProcess)
        {
            cmd.GetTemporaryRT(colorBufferId, camera.pixelWidth, camera.pixelHeight, 24, FilterMode.Bilinear, RenderTextureFormat.Default);
            cmd.SetRenderTarget(colorBufferId);
        }
        else
        {
            cmd.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
        }

        CameraClearFlags clearFlags = camera.clearFlags;
        cmd.ClearRenderTarget(true, clearFlags <= CameraClearFlags.Color, camera.backgroundColor.linear);
        context.ExecuteCommandBuffer(cmd);
        cmd.Clear();

        // Shadow map pass
        // --- Shadow Pass ---
        // Find the active Spotlight (Flashlight)
        Light shadowCaster = null;
        foreach (Light light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (light.type == LightType.Spot && light.isActiveAndEnabled)
            {
                shadowCaster = light;
                break; // Just grab the first active spotlight we find
            }
        }

        shadowMapPass.RenderSpotlightShadows(context, cullingResults, shadowCaster);
        // Restore camera after shadow pass changed view/proj matrices
        context.SetupCameraProperties(camera);

        // --- CRITICAL FIX: Re-bind the color target because ShadowMapPass hijacked it! ---
        if (usePostProcess)
        {
            cmd.SetRenderTarget(colorBufferId);
        }
        else
        {
            cmd.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
        }
        context.ExecuteCommandBuffer(cmd);
        cmd.Clear();

        // Find the active Spotlight (Flashlight) for main lighting
        Light spotLight = null;
        foreach (Light light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (light.type == LightType.Spot && light.isActiveAndEnabled)
            {
                spotLight = light;
                break;
            }
        }

        if (spotLight != null)
        {
            // Inject Spotlight data for lighting calculations
            cmd.SetGlobalVector("_MainLightPosition", spotLight.transform.position);
            cmd.SetGlobalVector("_MainLightDirection", spotLight.transform.forward);
            cmd.SetGlobalColor("_MainLightColor", spotLight.color * spotLight.intensity);
            
            // Send spotlight specific parameters for attenuation
            // X = Cos(inner angle), Y = Cos(outer angle), Z = 1/range^2
            float innerCos = Mathf.Cos(spotLight.innerSpotAngle * 0.5f * Mathf.Deg2Rad);
            float outerCos = Mathf.Cos(spotLight.spotAngle * 0.5f * Mathf.Deg2Rad);
            float rangeSq = spotLight.range * spotLight.range;
            cmd.SetGlobalVector("_SpotLightParams", new Vector4(innerCos, outerCos, 1.0f / rangeSq, spotLight.range));
        }
        else
        {
            // Fallback
            cmd.SetGlobalColor("_MainLightColor", Color.black);
            cmd.SetGlobalVector("_SpotLightParams", Vector4.zero);
        }

        // Force pitch-black survival horror lighting regardless of inspector settings!
        cmd.SetGlobalColor("_AmbientColor", Color.black);

        context.ExecuteCommandBuffer(cmd);
        cmd.Clear();

        // Draw opaques
        DrawOpaque(context, cullingResults, camera);

        // Skybox
        if (clearFlags == CameraClearFlags.Skybox && RenderSettings.skybox != null)
            context.DrawSkybox(camera);

        // Draw transparents
        DrawTransparent(context, cullingResults, camera);

        // --- Execute Post Processing ---
        if (usePostProcess)
        {
            postProcessMaterial.SetFloat("_VignetteIntensity", profile.vignetteIntensity);
            postProcessMaterial.SetFloat("_VignetteSharpness", profile.vignetteSharpness);
            postProcessMaterial.SetFloat("_GrainAmount", profile.grainAmount);
            postProcessMaterial.SetFloat("_Contrast", profile.contrast);
            postProcessMaterial.SetFloat("_TimeY", Time.time);

            cmd.Blit(colorBufferId, BuiltinRenderTextureType.CameraTarget, postProcessMaterial);
            cmd.ReleaseTemporaryRT(colorBufferId);
            context.ExecuteCommandBuffer(cmd);
            cmd.Clear();
        }

        // Shadow debug overlay (shows shadow map in bottom-left corner)
        shadowMapPass.DrawDebugOverlay(context, camera);

#if UNITY_EDITOR
        if (UnityEditor.Handles.ShouldRenderGizmos())
        {
            context.DrawGizmos(camera, GizmoSubset.PreImageEffects);
            context.DrawGizmos(camera, GizmoSubset.PostImageEffects);
        }
        if (camera.cameraType == CameraType.SceneView)
            ScriptableRenderContext.EmitWorldGeometryForSceneView(camera);
#endif

        cmd.Release();
        context.Submit();
    }

    private Light FindMainDirectionalLight()
    {
        Light mainLight = RenderSettings.sun;
        if (mainLight != null) return mainLight;
        Light[] allLights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
        foreach (Light light in allLights)
        {
            if (light.type == LightType.Directional) return light;
        }
        return null;
    }

    private void SetupLighting(CommandBuffer cmd)
    {
        Light mainLight = FindMainDirectionalLight();
        if (mainLight != null)
        {
            cmd.SetGlobalVector("_MainLightDirection", (Vector4)(-mainLight.transform.forward));
            cmd.SetGlobalColor("_MainLightColor", mainLight.color * mainLight.intensity);
        }
        else
        {
            cmd.SetGlobalVector("_MainLightDirection", new Vector4(0, 1, 0, 0));
            cmd.SetGlobalColor("_MainLightColor", Color.white * 0.5f);
        }
        cmd.SetGlobalColor("_AmbientColor", pipelineAsset.ambientColor);
    }

    private void DrawOpaque(ScriptableRenderContext context, CullingResults culling, Camera camera)
    {
        var sorting = new SortingSettings(camera) { criteria = SortingCriteria.CommonOpaque };
        var drawing = new DrawingSettings(customLitShaderTag, sorting);
        drawing.SetShaderPassName(1, unlitShaderTag);
        
        // Add fallback support for standard Unity materials from the Asset Store!
        drawing.SetShaderPassName(2, new ShaderTagId("ForwardBase"));
        drawing.SetShaderPassName(3, new ShaderTagId("PrepassBase"));
        drawing.SetShaderPassName(4, new ShaderTagId("Always"));

        var filtering = new FilteringSettings(RenderQueueRange.opaque);
        context.DrawRenderers(culling, ref drawing, ref filtering);
    }

    private void DrawTransparent(ScriptableRenderContext context, CullingResults culling, Camera camera)
    {
        var sorting = new SortingSettings(camera) { criteria = SortingCriteria.CommonTransparent };
        var drawing = new DrawingSettings(customLitShaderTag, sorting);
        drawing.SetShaderPassName(1, unlitShaderTag);
        drawing.SetShaderPassName(2, new ShaderTagId("ForwardBase"));
        drawing.SetShaderPassName(3, new ShaderTagId("PrepassBase"));
        drawing.SetShaderPassName(4, new ShaderTagId("Always"));

        var filtering = new FilteringSettings(RenderQueueRange.transparent);
        context.DrawRenderers(culling, ref drawing, ref filtering);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        shadowMapPass?.Cleanup();
    }
}
