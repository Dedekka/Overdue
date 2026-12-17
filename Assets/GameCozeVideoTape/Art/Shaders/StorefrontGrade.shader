Shader "Hidden/Overdue/StorefrontGrade"
{
    Properties
    {
        _EntranceCenter ("Entrance Center", Vector) = (0.94, 1.35, 11.65, 0)
        _EntranceExtents ("Entrance Half Size", Vector) = (2.35, 2.05, 1.7, 0)
        _LeftWindowCenter ("Left Window Center", Vector) = (-3.13, 1.35, 11.65, 0)
        _LeftWindowExtents ("Left Window Half Size", Vector) = (2.8, 2.05, 1.55, 0)
        _RightWindowCenter ("Right Window Center", Vector) = (7.46, 1.35, 11.65, 0)
        _RightWindowExtents ("Right Window Half Size", Vector) = (3.15, 2.05, 1.55, 0)
        _Feather ("Edge Feather (World Units)", Float) = 0.75
        _Strength ("Strength", Range(0, 1)) = 1
        _ShadowLift ("Shadow Lift", Range(0, 0.08)) = 0.018
        _HighlightCompression ("Highlight Compression", Range(0, 0.4)) = 0.12
        _Saturation ("Saturation", Range(0, 1)) = 0.94
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Storefront Grade"
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _EntranceCenter, _EntranceExtents;
                float4 _LeftWindowCenter, _LeftWindowExtents;
                float4 _RightWindowCenter, _RightWindowExtents;
                float _Feather, _Strength, _ShadowLift, _HighlightCompression, _Saturation;
            CBUFFER_END

            float ZoneWeight(float3 positionWS, float3 center, float3 halfSize)
            {
                float3 distanceToEdge = halfSize - abs(positionWS - center);
                return smoothstep(0.0, max(0.001, _Feather),
                    min(distanceToEdge.x, min(distanceToEdge.y, distanceToEdge.z)));
            }

            float4 Fragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float4 source = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, input.texcoord);
                float2 screenUV = input.positionCS.xy / _ScaledScreenParams.xy;
                float depth = SampleSceneDepth(screenUV);

                #if UNITY_REVERSED_Z
                    if (depth <= 0.0)
                        return source;
                #else
                    if (depth >= 1.0)
                        return source;
                    depth = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, depth);
                #endif

                float3 positionWS = ComputeWorldSpacePosition(screenUV, depth, UNITY_MATRIX_I_VP);
                float entrance = ZoneWeight(positionWS, _EntranceCenter.xyz, _EntranceExtents.xyz);
                float leftWindow = ZoneWeight(positionWS, _LeftWindowCenter.xyz, _LeftWindowExtents.xyz);
                float rightWindow = ZoneWeight(positionWS, _RightWindowCenter.xyz, _RightWindowExtents.xyz);
                float weight = _Strength * max(entrance, max(leftWindow, rightWindow));

                float luminance = dot(source.rgb, float3(0.2126, 0.7152, 0.0722));
                float shadowLift = _ShadowLift * (1.0 - smoothstep(0.0, 0.20, luminance));
                float highlightScale = 1.0 - _HighlightCompression * smoothstep(0.20, 1.10, luminance);
                float3 softened = lerp(luminance.xxx, source.rgb, _Saturation) * highlightScale + shadowLift;
                return float4(lerp(source.rgb, softened, weight), source.a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
