// Hidden/ShadowDepth — Foolproof explicit projection
// Bypasses unity_MatrixVP entirely to prevent any clipping/culling.

Shader "Hidden/ShadowDepth"
{
    SubShader
    {
        Pass
        {
            ZTest Always
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha // Just in case, overwrite with alpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4x4 _CustomLightView;
            float4x4 _CustomLightProj;
            float _LightFarPlane;

            struct appdata { float4 vertex : POSITION; };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                
                // 1. Get world position
                float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
                
                // 2. Map to light view space (Z is distance from light)
                float4 viewPos = mul(_CustomLightView, worldPos);
                
                // 3. Apply Perspective Projection manually
                float4 clipPos = mul(_CustomLightProj, viewPos);
                
                // Keep Z mapped for SV_POSITION, but let w handle perspective division
                clipPos.z = 0.5 * clipPos.w; // Avoid near/far clipping arbitrarily
                
                o.pos = clipPos;
                o.worldPos = worldPos.xyz;
                
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                // Compute linear depth matching what CustomLit.shader expects
                float4 viewPos = mul(_CustomLightView, float4(i.worldPos, 1.0));
                float depth = viewPos.z / _LightFarPlane; // Use actual flashlight range!
                depth = saturate(depth);
                
                return float4(depth, depth, depth, 1.0);
            }
            ENDCG
        }
    }
}
