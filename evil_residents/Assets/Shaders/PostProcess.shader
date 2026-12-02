Shader "Hidden/CustomPostProcess"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _VignetteIntensity ("Vignette Intensity", Float) = 0.5
        _VignetteSharpness ("Vignette Sharpness", Float) = 0.5
        _GrainAmount ("Grain Amount", Range(0, 1)) = 0.1
        _Contrast ("Contrast", Float) = 1.0
    }
    SubShader
    {
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            sampler2D _MainTex;
            float _VignetteIntensity;
            float _VignetteSharpness;
            float _GrainAmount;
            float _Contrast;
            float _TimeY; // Passed manually from C#

            // Basic hash function for grain
            float hash(float2 p)
            {
                return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453123);
            }

            float4 frag (v2f i) : SV_Target
            {
                float4 col = tex2D(_MainTex, i.uv);

                // Contrast
                col.rgb = (col.rgb - 0.5) * _Contrast + 0.5;

                // Film Grain
                float grain = hash(i.uv * _TimeY) * 2.0 - 1.0; 
                col.rgb += grain * _GrainAmount;

                // Vignette
                float2 centerUV = i.uv - 0.5;
                float dist = length(centerUV);
                // _VignetteSharpness acts as the inner radius (where fading starts)
                // _VignetteIntensity acts as the outer radius (where it becomes pitch black)
                float vignette = 1.0 - smoothstep(_VignetteSharpness, _VignetteIntensity, dist);
                col.rgb *= vignette;

                return col;
            }
            ENDHLSL
        }
    }
}
