Shader "Overdue/Maple Crossing - backdrop"
{
 Properties { _Tint ("Surface", Color)=(1,1,1,1)
  _MainTex ("Shop sign", 2D) = "white" {}
  _Sign ("Sign scale", Vector)=(0,0,0,0) }
 SubShader {
 Tags { "Queue"="Geometry" "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
 Pass {
  Name "Street"
  Tags { "LightMode"="SRPDefaultUnlit" }
  ZWrite On Cull Back
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
  CBUFFER_START(UnityPerMaterial)
    float4 _Tint;
    float4 _MainTex_ST;
    float4 _Sign;
  CBUFFER_END
  struct InP { float4 vertex : POSITION; float3 normal : NORMAL; };
  struct OutP { float4 vertex : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; float2 uv : TEXCOORD2; };
  OutP vert(InP v){
   OutP o;o.world=TransformObjectToWorld(v.vertex.xyz);o.vertex=TransformWorldToHClip(o.world);
   o.normal=TransformObjectToWorldNormal(v.normal);o.uv=v.vertex.xy*_Sign.xy+.5;return o;
  }
  half4 frag(OutP i): SV_Target{
   float3 n=normalize(i.normal);
   float3 surf=_Tint.rgb;
   if(_Sign.z>.5&&abs(n.z)>.65)surf*=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).rgb;
   float ao=lerp(.63,1,saturate((i.world.y-.22)*1.25));
   float3 light=(float3(.88,.77,.68)+float3(.42,.38,.28)*n.y + float3(.28,.23,.17)*n.x)*ao;
   float depth=distance(i.world,_WorldSpaceCameraPos);
   float haze=saturate(.07+.0052*depth+.000043*depth*depth);
   float3 c=lerp(surf*light,float3(1,.64,.34),min(haze,.96));
   return half4(c,1);
  }
  ENDHLSL
 }
 }
 Fallback Off
}
