Shader "Overdue/Maple Crossing - backdrop"
{
 Properties {
  _Tint ("Surface", Color)=(1,1,1,1)
  _SideBounce ("Side bounce", Range(0,0.35)) = 0
  _FacadeFill ("Right face fill (%)", Range(0,30)) = 0
  _MainTex ("Shop sign", 2D) = "white" {}
  _Sign ("Sign scale", Vector)=(0,0,0,0)
 }
 SubShader {
  Tags { "Queue"="Geometry" "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
  HLSLINCLUDE
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
  CBUFFER_START(UnityPerMaterial)
   float4 _Tint;
   float4 _MainTex_ST;
   float4 _Sign;
   float _SideBounce;
   float _FacadeFill;
  CBUFFER_END
  // Controlled by MapleStreetShadows on the street root. Zero offset keeps the original look.
  float _OverdueMapleShadowOffset;
  half3 MapleSurface(float2 uv, half3 n){
    half3 tint=_Tint.rgb;
    if(_Sign.z>.5 && abs(n.z)>.65) tint*=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).rgb;
    return tint;
  }
  ENDHLSL
  Pass {
   Name "Street"
   Tags { "LightMode"="UniversalForwardOnly" }
   ZWrite On Cull Back
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ LIGHTMAP_ON
   #pragma multi_compile _ DYNAMICLIGHTMAP_ON
   #pragma multi_compile _ DIRLIGHTMAP_COMBINED
   #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
   #pragma multi_compile _ SHADOWS_SHADOWMASK
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
   #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
   #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
   #pragma multi_compile _ USE_LEGACY_LIGHTMAPS
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   struct Data { float4 vertex : POSITION; float3 normal : NORMAL; float2 lm:TEXCOORD1; float2 realtime:TEXCOORD2; };
   struct Pixel { float4 vertex : SV_POSITION; float3 world : TEXCOORD0; half3 normal : TEXCOORD1; float2 uv : TEXCOORD2; float2 lm:TEXCOORD3; float2 realtime:TEXCOORD4; };
   Pixel vert(Data v){
    Pixel o=(Pixel)0;
    o.world=TransformObjectToWorld(v.vertex.xyz);
    o.vertex=TransformWorldToHClip(o.world);
    o.normal=TransformObjectToWorldNormal(v.normal);
    o.uv=v.vertex.xy*_Sign.xy+.5;
    OUTPUT_LIGHTMAP_UV(v.lm, unity_LightmapST, o.lm);
    #ifdef DYNAMICLIGHTMAP_ON
    o.realtime=v.realtime*unity_DynamicLightmapST.xy+unity_DynamicLightmapST.zw;
    #endif
    return o;
   }
   half4 frag(Pixel i): SV_Target{
    half3 n=normalize(i.normal);
    half3 surf=MapleSurface(i.uv,n);
    #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
      float4 sc=ComputeScreenPos(TransformWorldToHClip(i.world));
    #else
      float4 sc=TransformWorldToShadowCoord(i.world);
    #endif
    half4 occlusion=SAMPLE_SHADOWMASK(i.lm);
    Light sun=GetMainLight(sc,i.world,occlusion);
    #if defined(LIGHTMAP_ON) || defined(DYNAMICLIGHTMAP_ON)
      half3 gi=SampleLightmap(i.lm,i.realtime,n);
    #else
      half3 gi=SampleSH(n);
    #endif
    MixRealtimeAndBakedGI(sun,n,gi);
    half3 direct=sun.color*saturate(dot(n,sun.direction))*sun.distanceAttenuation*sun.shadowAttenuation;
    // Keep baked occlusion, the main shadow and the rental's sun direction intact.
    half side=saturate(dot(n,cross(half3(0,1,0),sun.direction)));
    half3 bounce=gi*(.8h*_SideBounce*side)*half3(1,.96h,.88h);
    half3 lit=surf*(0.14h+gi*.8h+bounce+direct*.68h);
    if (_FacadeFill > 0.0 && side > 0.2h)
    {
        // Calibrated through the rental window. Linear luminance gains of
        // 0, 10, 20 and 30 percent correspond to 0, 0.92, 2.24 and 4.20.
        float3 bands = saturate(_FacadeFill * 0.1 - float3(0, 1, 2));
        float strength = dot(bands, float3(0.92, 1.32, 1.96));
        half heightBias = lerp(.62h, 1.14h, smoothstep(.7h, 7.8h, i.world.y));
        half sideMask = smoothstep(.2h,.97h,side);
        // Use the original response only to measure the selected fill luminance.
        const half3 luma = half3(.2126h, .7152h, .0722h);
        half3 response = lerp(surf, dot(surf,luma).xxx, .74h) * gi * (.8h*strength*sideMask*heightBias) * half3(1.06h,1.0h,.72h);
        half3 fill = response / (1.0h + response / max(.025h, .525h-lit));

        // Tint the bounce with the scene sun. Compensate for the amber grade
        // on warm days, then normalize so the slider and baked shading stay intact.
        half warmth = saturate((sun.color.r - sun.color.b) / max(.001h, sun.color.r));
        half3 reflected = sqrt(max(surf, 0.0h)) * sun.color;
        reflected.rb *= 1.0h - .28h * warmth;
        float reflectedY = dot(reflected, luma);
        lit += reflectedY > .0001 ? reflected * (dot(fill, luma) / max(.0001, reflectedY)) : fill;
    }
    float d=distance(i.world,_WorldSpaceCameraPos);
    half haze=min(.91h,.016h+.0026h*d+.000044h*d*d);
    // Keep the sunlit faces and the open part of the warm side fill unchanged.
    // Use the baked indirect light for contact and the sun's shadow for paving.
    half skyY = dot(gi, half3(.2126h,.7152h,.0722h));
    half up = saturate(n.y);
    half towardSun = saturate(dot(n,sun.direction) * 3.8h);
    half access = smoothstep(.05h, lerp(.78h, 1.31h, up), skyY);
    half openSide = smoothstep(.2h,.95h,side) * smoothstep(.18h,.57h,skyY) * saturate(_FacadeFill * .05h);
    float shadowDepth = saturate(0.65 + _OverdueMapleShadowOffset);
    half shade = shadowDepth * (1 - towardSun * sun.shadowAttenuation) * (1 - openSide);
    half contact = shade * (1 - access);
    half low = 1 - smoothstep(.25h, 5.2h, i.world.y);
    lit *= 1 - half3(.77h,.65h,.40h) * contact;
    lit *= 1 - .28h * shade * low * (1 - up);
    lit *= 1 - half3(.70h,.53h,.22h) * shade * up;
    haze *= 1 - .50h * shade * (1 - smoothstep(25.0h, 68.0h, d));
    return half4(lerp(lit,half3(1,.64,.34),haze),1);
   }
   ENDHLSL
  }
  Pass {
    Name "ShadowCaster"
    Tags { "LightMode"="ShadowCaster" }
    ZWrite On ZTest LEqual ColorMask 0 Cull Back
    HLSLPROGRAM
    #pragma vertex ShadowPassVertex
    #pragma fragment ShadowPassFragment
    #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
    #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
    ENDHLSL
  }
  Pass {
    Name "DepthOnly"
    Tags { "LightMode"="DepthOnly" }
    ZWrite On ColorMask R Cull Back
    HLSLPROGRAM
    #pragma vertex DepthOnlyVertex
    #pragma fragment DepthOnlyFragment
    #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
    ENDHLSL
  }
  Pass {
    Name "Meta"
    Tags { "LightMode"="Meta" }
    Cull Off
    HLSLPROGRAM
    #pragma vertex MetaV
    #pragma fragment MetaF
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/MetaInput.hlsl"
    struct MIn { float4 position:POSITION; float3 normal:NORMAL; float2 lm:TEXCOORD1; float2 rt:TEXCOORD2; };
    struct MOut { float4 position:SV_POSITION; float2 uv:TEXCOORD0; half3 normal:TEXCOORD1; };
    MOut MetaV(MIn v){
     MOut o;
     o.position=MetaVertexPosition(v.position,v.lm,v.rt,unity_LightmapST,unity_DynamicLightmapST);
     o.uv=v.position.xy*_Sign.xy+.5;
     o.normal=TransformObjectToWorldNormal(v.normal);
     return o;
    }
    half4 MetaF(MOut i):SV_TARGET{
     MetaInput meta=(MetaInput)0;
     meta.Albedo=MapleSurface(i.uv,i.normal);
     return MetaFragment(meta);
    }
    ENDHLSL
  }
 }
 Fallback Off
}
