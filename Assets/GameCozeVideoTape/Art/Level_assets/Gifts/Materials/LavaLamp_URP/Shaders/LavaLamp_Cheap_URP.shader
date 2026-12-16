Shader "SortTheTapes/LavaLamp_Cheap_URP"
{
    Properties
    {
        [NoScaleOffset] _FieldTex ("Field Texture", 2D) = "black" {}
        _FlowTiling ("Flow Tiling - keep X an integer", Vector) = (1,1,0,0)
        _Speed ("Speed", Range(0,3)) = 1
        _Phase ("Phase Seconds", Float) = 0
        _Threshold ("Threshold - lower adds wax", Range(0.35,1.2)) = 0.72
        _Softness ("Edge Softness", Range(0.01,0.12)) = 0.035
        _BottomPool ("Bottom Pool", Range(0,1.5)) = 0.9
        _WaxBrightness ("Wax Brightness", Range(0,4)) = 1.15
        _RimStrength ("Rim Strength", Range(0,1)) = 0.55
        _LiquidColor ("Liquid Color", Color) = (0.206,0.349,0.373,1)
        _WaxEdgeColor ("Wax Edge Color", Color) = (0.964,0.473,0.304,1)
        _WaxCoreColor ("Wax Core Color", Color) = (1,0.809,0.556,1)
        _RimColor ("Glass Rim Color", Color) = (0.60,0.79,0.78,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Back
        ZWrite On
        ZTest LEqual

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _FlowTiling;
            float _Speed;
            float _Phase;
            float _Threshold;
            float _Softness;
            float _BottomPool;
            float _WaxBrightness;
            float _RimStrength;
            float4 _LiquidColor;
            float4 _WaxEdgeColor;
            float4 _WaxCoreColor;
            float4 _RimColor;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "LavaUnlit"
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex LavaVertex
            #pragma fragment LavaFragment
            #pragma multi_compile_fog
            TEXTURE2D(_FieldTex);
            SAMPLER(sampler_FieldTex);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 flowUV : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float3 viewDirWS : TEXCOORD2;
                float2 heightFog : TEXCOORD3;
            };

            Varyings LavaVertex(Attributes IN)
            {
                Varyings OUT;
                float3 positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionCS = TransformWorldToHClip(positionWS);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = GetWorldSpaceViewDir(positionWS);
                // Float time and UVs avoid the visibly coarse motion of half time.
                // Offsets are constant across the mesh: do this work per vertex.
                float t = _Time.y * _Speed + _Phase;
                float2 uv = IN.uv * _FlowTiling.xy;
                OUT.flowUV.xy = uv + t * float2(0.006, -0.025);
                OUT.flowUV.zw = uv + float2(0.37, 0.19) + t * float2(-0.004, 0.017);
                OUT.heightFog = float2(IN.uv.y, ComputeFogFactor(OUT.positionCS.z));
                return OUT;
            }

            half4 LavaFragment(Varyings IN) : SV_Target
            {
                half a = SAMPLE_TEXTURE2D(_FieldTex, sampler_FieldTex, IN.flowUV.xy).r;
                half b = SAMPLE_TEXTURE2D(_FieldTex, sampler_FieldTex, IN.flowUV.zw).r;
                half pool = _BottomPool * (1.0h - smoothstep(0.015h, 0.10h, (half)IN.heightFog.x));
                half field = a + 0.72h * b + pool;
                half waxMask = smoothstep(_Threshold - _Softness, _Threshold + _Softness, field);
                half hotCenter = smoothstep(_Threshold, _Threshold + 0.55h, field);
                half3 wax = lerp(_WaxEdgeColor.rgb, _WaxCoreColor.rgb, hotCenter) * _WaxBrightness;
                half3 color = lerp(_LiquidColor.rgb, wax, waxMask);
                half ndv = saturate(dot(normalize(IN.normalWS), (half3)normalize(IN.viewDirWS)));
                half f = 1.0h - ndv;
                half rim = f * f * f * _RimStrength;
                color = lerp(color, _RimColor.rgb, rim);
                return half4(MixFog(color, IN.heightFog.y), 1.0h);
            }
            ENDHLSL
        }

        // An inexpensive depth-only pass for cameras using a depth prepass.
        // There is no wax computation or texture sampling in this pass.
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex DepthVertex
            #pragma fragment DepthFragment
            struct Attributes { float4 positionOS : POSITION; };
            float4 DepthVertex(Attributes IN) : SV_POSITION
            {
                return TransformObjectToHClip(IN.positionOS.xyz);
            }
            half4 DepthFragment() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormalsOnly"
            Tags { "LightMode"="DepthNormalsOnly" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex NormalsVertex
            #pragma fragment NormalsFragment
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Packing.hlsl"
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; half3 normalWS : TEXCOORD0; };
            Varyings NormalsVertex(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }
            half4 NormalsFragment(Varyings IN) : SV_Target
            {
                float3 n = normalize(IN.normalWS);
                #if defined(_GBUFFER_NORMALS_OCT)
                    float2 oct = saturate(PackNormalOctQuadEncode(n) * 0.5 + 0.5);
                    return half4(PackFloat2To888(oct), 0);
                #else
                    return half4(n, 0);
                #endif
            }
            ENDHLSL
        }
    }
    FallBack Off
}
