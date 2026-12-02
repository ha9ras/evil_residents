// Custom Lit Shader — Blinn-Phong + Normal Mapping + Shadow Mapping
//
// SIGN FIX: TRS().inverse puts forward at +Z, so viewPos.z is POSITIVE
// for objects in front of the light. Previous versions used -viewPos.z
// which produced NEGATIVE depth, clamped to 0 in ARGB32 textures.
// Fix: use viewPos.z directly (no negation).

Shader "Custom/CustomLit"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color Tint", Color) = (1, 1, 1, 1)
        _Glossiness ("Smoothness", Range(0, 1)) = 0.5
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _BumpScale ("Bump Scale", Float) = 1.0
    }

    SubShader
    {
        Tags { "RenderPipeline" = "CustomRenderPipeline" }

        // ========================
        // PASS 1: Forward Lit (with shadows)
        // ========================
        Pass
        {
            Name "CustomLitForward"
            Tags { "LightMode" = "CustomLit" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float _Glossiness;
            sampler2D _BumpMap;
            float _BumpScale;

            float4 _MainLightPosition;
            float4 _MainLightDirection;
            float4 _MainLightColor;
            float4 _AmbientColor;
            float4 _SpotLightParams; // x: innerCos, y: outerCos, z: 1/rangeSq, w: range

            sampler2D _ShadowMap;
            float4x4 _LightViewMatrix;
            float4x4 _LightViewProjection;
            float _LightFarPlane;
            float _ShadowBias;
            float _ShadowStrength;
            float _ShadowMapResolution;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 tangent : TANGENT;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
                float3 worldTangent : TEXCOORD3;
                float3 worldBitangent : TEXCOORD4;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = normalize(UnityObjectToWorldNormal(v.normal));
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                
                o.worldTangent = UnityObjectToWorldDir(v.tangent.xyz);
                float tangentSign = v.tangent.w * unity_WorldTransformParams.w;
                o.worldBitangent = cross(o.worldNormal, o.worldTangent) * tangentSign;
                
                return o;
            }

            float SampleShadow(float3 worldPos)
            {
                // Linear depth — viewPos.z is POSITIVE for objects in front of light
                float4 viewPos = mul(_LightViewMatrix, float4(worldPos, 1.0));
                float linearDepth = viewPos.z / _LightFarPlane; // NO NEGATION — z is already positive

                // Shadow UV from GPU-adjusted VP (Perspective Division!)
                float4 clipPos = mul(_LightViewProjection, float4(worldPos, 1.0));
                
                // If behind the light, no shadow projection
                if (clipPos.w <= 0.0) return 1.0;
                
                float3 ndc = clipPos.xyz / clipPos.w;
                float2 shadowUV = ndc.xy * 0.5 + 0.5;

                // Bounds check - if outside the flashlight projection, treat as no shadow
                // (Attenuation will darken it anyway)
                if (shadowUV.x < 0.0 || shadowUV.x > 1.0 ||
                    shadowUV.y < 0.0 || shadowUV.y > 1.0 ||
                    linearDepth < 0.0 || linearDepth > 1.0)
                    return 1.0;

                // PCF 3x3
                float texelSize = 1.0 / _ShadowMapResolution;
                float shadow = 0.0;
                for (int x = -1; x <= 1; x++)
                {
                    for (int y = -1; y <= 1; y++)
                    {
                        float mapDepth = tex2D(_ShadowMap, shadowUV + float2(x, y) * texelSize).r;
                        shadow += (linearDepth - _ShadowBias > mapDepth) ? (1.0 - _ShadowStrength) : 1.0;
                    }
                }
                return shadow / 9.0;
            }

            float4 frag(v2f i) : SV_Target
            {
                float4 albedo = tex2D(_MainTex, i.uv) * _Color;
                
                float3 unpackedNormal = UnpackNormal(tex2D(_BumpMap, i.uv));
                unpackedNormal.xy *= _BumpScale;
                unpackedNormal.z = sqrt(1.0 - saturate(dot(unpackedNormal.xy, unpackedNormal.xy)));
                
                float3x3 TBN = float3x3(normalize(i.worldTangent), normalize(i.worldBitangent), normalize(i.worldNormal));
                float3 N = normalize(mul(unpackedNormal, TBN));
                
                // Spotlight calculations
                float3 lightVec = _MainLightPosition.xyz - i.worldPos;
                float distance = length(lightVec);
                float3 L = lightVec / distance;

                float NdotL = max(0, dot(N, L));
                
                // Flashlight Cone Attenuation
                float dirDot = dot(-L, _MainLightDirection.xyz);
                float innerCos = _SpotLightParams.x;
                float outerCos = _SpotLightParams.y;
                float spotFalloff = saturate((dirDot - outerCos) / (innerCos - outerCos));
                
                // Distance Attenuation
                float range = _SpotLightParams.w;
                float distFalloff = saturate(1.0 - (distance / range));
                
                float attenuation = spotFalloff * spotFalloff * distFalloff;

                float3 diffuse = albedo.rgb * _MainLightColor.rgb * NdotL * attenuation;

                float3 V = normalize(_WorldSpaceCameraPos.xyz - i.worldPos);
                float3 H = normalize(L + V);
                float NdotH = max(0, dot(N, H));
                
                // Convert Unity's 0-1 Smoothness to actual Glossiness power
                float actualGloss = exp2(10.0 * _Glossiness + 1.0);
                float3 specColor = _MainLightColor.rgb * pow(NdotH, actualGloss) * NdotL * attenuation;

                float3 ambient = albedo.rgb * _AmbientColor.rgb;
                float shadow = SampleShadow(i.worldPos);
                float3 finalColor = ambient + (diffuse + specColor) * shadow;

                return float4(finalColor, albedo.a);
            }
            ENDHLSL
        }

        // ========================
        // PASS 2: Shadow Caster — writes depth to color (NO ColorMask 0!)
        // ========================
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            // NO ColorMask 0 — we NEED to write color (depth value) to the shadow map!

            HLSLPROGRAM
            #pragma vertex vertShadow
            #pragma fragment fragShadow
            #include "UnityCG.cginc"

            float4x4 _LightViewMatrix;
            float _LightFarPlane;

            struct appdata_shadow
            {
                float4 vertex : POSITION;
            };

            struct v2f_shadow
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
            };

            v2f_shadow vertShadow(appdata_shadow v)
            {
                v2f_shadow o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            float4 fragShadow(v2f_shadow i) : SV_Target
            {
                // SIGN FIX: viewPos.z is POSITIVE for objects in front of light
                float4 viewPos = mul(_LightViewMatrix, float4(i.worldPos, 1.0));
                float depth = viewPos.z / _LightFarPlane; // NO NEGATION!
                return float4(depth, depth, depth, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack "Diffuse"
}
