Shader "Hidden/Overdue/StorefrontHalation"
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
        _Intensity ("Intensity", Range(0, 0.15)) = 0.035
        _Threshold ("Highlight Threshold (Linear)", Range(0, 2)) = 0.55
        _Knee ("Highlight Transition", Range(0.01, 1)) = 0.40
        _Radius ("Radius (Pixels at 1080p)", Range(0.5, 8)) = 3.5
        _Tint ("Halo Tint", Color) = (1, 0.74, 0.52, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Storefront Halation"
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
                float4 _Tint;
                float _Feather, _Intensity, _Threshold, _Knee, _Radius;
            CBUFFER_END

            float ZoneWeight(float3 positionWS, float3 center, float3 halfSize)
            {
                float3 distanceToEdge = halfSize - abs(positionWS - center);
                return smoothstep(0.0, max(0.001, _Feather),
                    min(distanceToEdge.x, min(distanceToEdge.y, distanceToEdge.z)));
            }

            float Highlight(float3 color)
            {
                float luminance = dot(color, float3(0.2126, 0.7152, 0.0722));
                return smoothstep(_Threshold, _Threshold + _Knee, luminance);
            }

            float SampleHighlight(float2 uv)
            {
                return Highlight(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb);
            }

            float4 Fragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                float4 source = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                if (_Intensity <= 0.0)
                    return source;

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
                float weight = max(entrance, max(leftWindow, rightWindow));
                float centerHighlight = Highlight(source.rgb);
                UNITY_BRANCH
                if (weight <= 0.0 || centerHighlight >= 1.0)
                    return source;

                float radiusInPixels = _Radius * (_ScaledScreenParams.y / 1080.0);
                float2 radius = radiusInPixels / _ScaledScreenParams.xy;
                float2 horizontal = float2(radius.x, 0.0);
                float2 vertical = float2(0.0, radius.y);
                float2 diagonalA = radius * 0.5;
                float2 diagonalB = diagonalA * float2(1.0, -1.0);

                float wideSamples = SampleHighlight(uv + horizontal) + SampleHighlight(uv - horizontal)
                    + SampleHighlight(uv + vertical) + SampleHighlight(uv - vertical);
                float nearSamples = SampleHighlight(uv + diagonalA) + SampleHighlight(uv - diagonalA)
                    + SampleHighlight(uv + diagonalB) + SampleHighlight(uv - diagonalB);

                // Keep the scatter on the dim side of a bright edge.
                float halo = max(0.0, wideSamples * 0.10 + nearSamples * 0.15 - centerHighlight);
                source.rgb += halo * weight * _Intensity * _Tint.rgb;
                return source;
            }
            ENDHLSL
        }
    }
    Fallback Off
}
