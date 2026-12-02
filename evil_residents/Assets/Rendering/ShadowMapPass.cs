using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Shadow Map Pass — Final (Bulletproof Manual Projection)
/// Bypasses unity projection matrices to guarantee shadow rendering.
/// Diagnostic debug overlay is now disabled for normal gameplay.
/// </summary>
public class ShadowMapPass
{
    private RenderTexture shadowMap;
    private int resolution;
    private float shadowBias;
    private Material shadowDepthMaterial;
    private Material debugMaterial;

    public ShadowMapPass(int resolution, float shadowBias)
    {
        this.resolution = resolution;
        this.shadowBias = shadowBias;
        CreateShadowMap();
    }

    private void CreateShadowMap()
    {
        if (shadowMap != null) shadowMap.Release();
        // ARGB32 for maximum compatibility across platforms
        shadowMap = new RenderTexture(resolution, resolution, 16, RenderTextureFormat.ARGB32);
        shadowMap.name = "ShadowMap";
        shadowMap.filterMode = FilterMode.Bilinear;
        shadowMap.wrapMode = TextureWrapMode.Clamp;
        shadowMap.Create();
    }

    private void EnsureMaterials()
    {
        if (shadowDepthMaterial == null)
        {
            Shader s = Shader.Find("Hidden/ShadowDepth");
            if (s != null) shadowDepthMaterial = new Material(s);
        }
        if (debugMaterial == null)
        {
            Shader s = Shader.Find("Hidden/ShadowDebug");
            if (s != null) debugMaterial = new Material(s);
        }
    }

    public void RenderSpotlightShadows(
        ScriptableRenderContext context,
        CullingResults cullingResults,
        Light spotLight)
    {
        if (spotLight == null || spotLight.type != LightType.Spot) return;
        EnsureMaterials();
        if (shadowDepthMaterial == null) return;

        // Calculate manual view matrix
        Vector3 lightPos = spotLight.transform.position;
        Matrix4x4 lightView = Matrix4x4.TRS(
            lightPos, spotLight.transform.rotation, Vector3.one
        ).inverse;

        float farPlane = spotLight.range;
        // The spotlight angle is the full cone angle
        float fov = spotLight.spotAngle; 
        
        // Matrix4x4.Perspective takes (fov, aspect, near, far)
        // We use an aspect ratio of 1.0 because the shadow map is square
        Matrix4x4 lightProjRaw = Matrix4x4.Perspective(fov, 1.0f, 0.1f, farPlane);
        Matrix4x4 lightProjGPU = GL.GetGPUProjectionMatrix(lightProjRaw, true);

        CommandBuffer cmd = new CommandBuffer { name = "Shadow Map (Spotlight)" };
        cmd.DisableShaderKeyword("SRP_BATCHER"); // Needs to be disabled for manual DrawMesh

        // Set globals for both the shadow depth shader and the forward lit shader
        cmd.SetGlobalMatrix("_CustomLightView", lightView);
        cmd.SetGlobalMatrix("_CustomLightProj", lightProjRaw); // Passing raw proj for manual shader math
        cmd.SetGlobalMatrix("_LightViewMatrix", lightView);
        cmd.SetGlobalMatrix("_LightViewProjection", lightProjGPU * lightView);
        cmd.SetGlobalFloat("_LightFarPlane", farPlane);
        cmd.SetGlobalFloat("_ShadowBias", shadowBias);
        cmd.SetGlobalFloat("_ShadowStrength", 0.8f); // Darker shadow for flashlight indoors
        cmd.SetGlobalFloat("_ShadowMapResolution", resolution);

        cmd.SetRenderTarget(shadowMap);
        // Clear to WHITE (1.0 = maximum depth = no shadow)
        cmd.ClearRenderTarget(true, true, Color.white);

        // Draw every mesh explicitly into the shadow map
        MeshFilter[] meshFilters = Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None);
        foreach (MeshFilter mf in meshFilters)
        {
            if (mf == null || mf.sharedMesh == null || !mf.gameObject.activeInHierarchy) continue;

            cmd.DrawMesh(
                mf.sharedMesh,
                mf.transform.localToWorldMatrix,
                shadowDepthMaterial,
                0, 0 // submesh 0, pass 0
            );
        }

        // Restore global shadow map
        cmd.SetGlobalTexture("_ShadowMap", shadowMap);

        context.ExecuteCommandBuffer(cmd);
        cmd.Release();
    }

    public void DrawDebugOverlay(ScriptableRenderContext context, Camera camera)
    {
        // Debug overlay disabled for production
    }

    public void Cleanup()
    {
        if (shadowMap != null) { shadowMap.Release(); shadowMap = null; }
        if (shadowDepthMaterial != null) Object.DestroyImmediate(shadowDepthMaterial);
        if (debugMaterial != null) Object.DestroyImmediate(debugMaterial);
    }
}
