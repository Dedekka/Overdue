Shader "GameCoze/Room/Translucent Lampshade"
{
    Properties
    {
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        _TransmissionStrength("Transmission Strength", Range(0, 4)) = 1.25
        _TransmissionTint("Transmission Tint", Color) = (1, 0.88, 0.72, 1)
        _HighlightLimit("Highlight Limit", Range(0.1, 4)) = 0.6
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _TransmissionTint;
            half _TransmissionStrength;
            float _HighlightLimit;
        CBUFFER_END
        ENDHLSL

        // No ShadowCaster pass: the light inside can illuminate the room.
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForwardOnly" }

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex ShadeVertex
            #pragma fragment ShadeFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fragment _ _LIGHT_LAYERS
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings ShadeVertex(Attributes input)
            {
                Varyings output;
                VertexPositionInputs position = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = position.positionCS;
                output.positionWS = position.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }

            float3 ShadeLight(Light light, half3 normalWS, uint meshRenderingLayers)
            {
                #if defined(_LIGHT_LAYERS)
                if (!IsMatchingLightLayer(light.layerMask, meshRenderingLayers))
                    return 0;
                #endif

                half cosine = dot(normalWS, light.direction);
                half reflected = saturate(cosine);
                half transmitted = saturate(-cosine) * _TransmissionStrength;
                return light.color * (light.distanceAttenuation * light.shadowAttenuation)
                    * (reflected + transmitted * _TransmissionTint.rgb);
            }

            half4 ShadeFragment(Varyings input, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                half3 normalWS = NormalizeNormalPerPixel(input.normalWS) * IS_FRONT_VFACE(face, 1.0h, -1.0h);
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;
                float3 lighting = SampleSH(normalWS);
                uint meshRenderingLayers = GetMeshRenderingLayer();
                const half4 shadowMask = half4(1, 1, 1, 1);

                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                lighting += ShadeLight(GetMainLight(shadowCoord, input.positionWS, shadowMask), normalWS, meshRenderingLayers);

                #if defined(_ADDITIONAL_LIGHTS) || USE_CLUSTER_LIGHT_LOOP
                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);

                #if USE_CLUSTER_LIGHT_LOOP
                [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); ++lightIndex)
                {
                    Light light = GetAdditionalLight(lightIndex, input.positionWS, shadowMask);
                    lighting += ShadeLight(light, normalWS, meshRenderingLayers);
                }
                #endif

                uint lightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(lightCount)
                    Light light = GetAdditionalLight(lightIndex, input.positionWS, shadowMask);
                    lighting += ShadeLight(light, normalWS, meshRenderingLayers);
                LIGHT_LOOP_END
                #endif

                half fogFactor = InitializeInputDataFog(float4(input.positionWS, 1.0), 0);
                float3 color = albedo * lighting;
                float peak = max(color.r, max(color.g, color.b));
                // Roll off strong highlights while keeping the hue and darker values.
                float knee = 0.5 * _HighlightLimit;
                float excess = max(peak - knee, 0.0);
                float softenedPeak = min(peak, knee) + knee * (excess / (knee + excess));
                color *= softenedPeak / max(peak, 1e-6);
                return half4(MixFog(color, fogFactor), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R
            ZWrite On

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex DepthVertex
            #pragma fragment DepthFragment

            float4 DepthVertex(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS.xyz);
            }

            half DepthFragment(float4 positionCS : SV_POSITION) : SV_Target
            {
                return positionCS.z;
            }
            ENDHLSL
        }
    }

    Fallback Off
}
