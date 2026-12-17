// Reconstructed from the shipped ApostateVerity build (Shader Graphs/grassshader).
// URP 14.0.12 unlit vegetation shader: alpha-clipped grass cards with vertex wind
// and the same instanced _Color / tiling / distance-tint pipeline as baseshader.
Shader "Shader Graphs/grassshader"
{
    Properties
    {
        [MainColor] _Color ("Color", Color) = (1,1,1,1)
        [MainTexture][PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [NoScaleOffset] _BaseMap ("BaseMap (Legacy)", 2D) = "white" {}
        [NoScaleOffset] _EmissionMap ("EmissionMap", 2D) = "white" {}
        [HDR] _EmissionColor ("EmissionColor", Color) = (0,0,0,0)
        _AlphaClipThreshold ("AlphaClipThreshold", Float) = 0.75
        _NearColor ("NearColor", Color) = (0,0,0,0)
        _FarColor ("FarColor", Color) = (1,1,1,0)
        _ColorDistance ("ColorDistance", Range(0, 12)) = 6
        _StartDistance ("StartDistance", Range(-15, 15)) = 1
        _TilingXZ ("TilingXZ", Vector) = (1,1,0,0)
        _grass_wave_pow ("grass_wave_pow", Range(0, 1)) = 0.2
        _grass_wave_speed ("grass_wave_speed", Range(0, 6)) = 1
        _grass_wave_wave_dir ("grass_wave_wave_dir", Range(-1, 1)) = 0
        _grass_height ("grass_height", Range(0, 2)) = 0.48
        _grass_noise_weight ("grass_noise_weight", Range(0, 1)) = 0.48
        [HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
        [HideInInspector] _QueueControl ("_QueueControl", Float) = -1
        [HideInInspector][NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
            "IgnoreProjector" = "True"
        }
        LOD 200

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        TEXTURE2D(_EmissionMap);
        SAMPLER(sampler_EmissionMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            float4 _EmissionColor;
            float4 _NearColor;
            float4 _FarColor;
            float4 _TilingXZ;
            float _AlphaClipThreshold;
            float _ColorDistance;
            float _StartDistance;
            float _grass_wave_pow;
            float _grass_wave_speed;
            float _grass_wave_wave_dir;
            float _grass_height;
            float _grass_noise_weight;
            float _QueueOffset;
            float _QueueControl;
        CBUFFER_END

        UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(float4, _InstanceColor)
        UNITY_INSTANCING_BUFFER_END(Props)

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 positionWS : TEXCOORD1;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        // Wind displacement in world space. The lower part of each blade stays
        // anchored; displacement ramps up quadratically towards the tip.
        float3 ApplyGrassWind(float3 positionWS, float3 positionOS)
        {
            float tipMask = saturate(positionOS.y / max(_grass_height, 1e-4));
            tipMask *= tipMask;

            float2 windDirection = normalize(float2(1.0, _grass_wave_wave_dir));
            float spatialNoise = frac(sin(dot(positionWS.xz, float2(12.9898, 78.233))) * 43758.5453);
            float noisePhase = (spatialNoise - 0.5) * 6.2831853 * _grass_noise_weight;
            float wavePhase = _Time.y * _grass_wave_speed
                            + dot(positionWS.xz, windDirection) * 1.7
                            + noisePhase;
            float wave = sin(wavePhase) * _grass_wave_pow;
            float bend = wave * tipMask * _grass_height;

            positionWS.xz += windDirection * bend;
            positionWS.y -= abs(bend) * 0.25;
            return positionWS;
        }

        Varyings Vert(Attributes input)
        {
            Varyings output = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input, output);

            float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
            positionWS = ApplyGrassWind(positionWS, input.positionOS.xyz);
            output.positionWS = positionWS;
            output.positionCS = TransformWorldToHClip(positionWS);
            output.uv = input.uv * _TilingXZ.xy;
            return output;
        }

        half4 Frag(Varyings input) : SV_Target
        {
            UNITY_SETUP_INSTANCE_ID(input);

            float4 baseMap = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
            float4 tint = _Color;
#ifdef UNITY_INSTANCING_ENABLED
            float4 instTint = UNITY_ACCESS_INSTANCED_PROP(Props, _InstanceColor);
            float hasInstTint = step(0.0001, instTint.r + instTint.g + instTint.b + instTint.a);
            tint *= lerp(float4(1.0, 1.0, 1.0, 1.0), instTint, hasInstTint);
#endif
            float3 emission = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, input.uv).rgb * _EmissionColor.rgb;
            float3 color = baseMap.rgb * tint.rgb + emission;

            float distanceToCamera = distance(GetCameraPositionWS(), input.positionWS);
            float distanceT = saturate((distanceToCamera - _StartDistance) / max(_ColorDistance, 1e-4));
            float distanceBlend = lerp(_NearColor.a, _FarColor.a, distanceT);
            color = lerp(color, lerp(_NearColor.rgb, _FarColor.rgb, distanceT), distanceBlend);

            float alpha = baseMap.a * tint.a;
            clip(alpha - _AlphaClipThreshold);

            return half4(color, 1.0);
        }
        ENDHLSL

        Pass
        {
            Name "Unlit"
            Tags { "LightMode" = "UniversalForwardOnly" }

            ZWrite On
            ZTest LEqual
            Cull Off
            Blend Off

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Off

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_instancing

            float3 _LightDirection;

            struct ShadowVaryings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            ShadowVaryings ShadowVert(Attributes input)
            {
                ShadowVaryings output = (ShadowVaryings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                positionWS = ApplyGrassWind(positionWS, input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection));
            #if UNITY_REVERSED_Z
                positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
            #else
                positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
            #endif
                output.positionCS = positionCS;
                output.uv = input.uv * _TilingXZ.xy;
                return output;
            }

            half4 ShadowFrag(ShadowVaryings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float4 tint = _Color;
#ifdef UNITY_INSTANCING_ENABLED
                float4 instTint = UNITY_ACCESS_INSTANCED_PROP(Props, _InstanceColor);
                float hasInstTint = step(0.0001, instTint.r + instTint.g + instTint.b + instTint.a);
                tint *= lerp(float4(1.0, 1.0, 1.0, 1.0), instTint, hasInstTint);
#endif
                float alpha = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a * tint.a;
                clip(alpha - _AlphaClipThreshold);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Off

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            #pragma multi_compile_instancing

            struct DepthVaryings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            DepthVaryings DepthVert(Attributes input)
            {
                DepthVaryings output = (DepthVaryings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                positionWS = ApplyGrassWind(positionWS, input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.uv = input.uv * _TilingXZ.xy;
                return output;
            }

            half4 DepthFrag(DepthVaryings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float4 tint = _Color;
#ifdef UNITY_INSTANCING_ENABLED
                float4 instTint = UNITY_ACCESS_INSTANCED_PROP(Props, _InstanceColor);
                float hasInstTint = step(0.0001, instTint.r + instTint.g + instTint.b + instTint.a);
                tint *= lerp(float4(1.0, 1.0, 1.0, 1.0), instTint, hasInstTint);
#endif
                float alpha = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a * tint.a;
                clip(alpha - _AlphaClipThreshold);
                return 0;
            }
            ENDHLSL
        }
    }

    Fallback "Hidden/Universal Render Pipeline/FallbackError"
}
