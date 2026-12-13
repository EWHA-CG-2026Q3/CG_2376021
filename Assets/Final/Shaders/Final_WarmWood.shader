Shader "CG/Final/WarmWood"
{
 Properties
 {
  _BaseMap("Wood Grain",2D)="white"{}
  _BaseColor("Wood Tint",Color)=(.6,.3,.12,1)
  _ShadowColor("Cool shadow pigment",Color)=(.055,.10,.20,1)
  _WarmColor("Warm light pigment",Color)=(1,.66,.3,1)
  _Wrap("Diffuse wrap",Range(0,.8))=.4
 }
 SubShader
 {
  Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
  Pass
  {
   Tags{"LightMode"="UniversalForwardOnly"} Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
   #pragma multi_compile _ _SHADOWS_SOFT
   #pragma multi_compile _ _ADDITIONAL_LIGHTS
   #pragma multi_compile_fog
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
   CBUFFER_START(UnityPerMaterial)
   float4 _BaseMap_ST,_BaseColor,_ShadowColor,_WarmColor;float _Wrap;
   CBUFFER_END
   struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;};
   struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float fog:TEXCOORD3;};
   V vert(A i){V o;o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);o.uv=TRANSFORM_TEX(i.uv,_BaseMap);o.fog=ComputeFogFactor(o.p.z);return o;}
   float3 Wrapped(Light l,float3 n,float3 grain)
   {
    float w=saturate((dot(n,l.direction)+_Wrap)/(1+_Wrap));
    float band=smoothstep(.2,.7,w);
    float3 pigment=lerp(_ShadowColor.rgb,_WarmColor.rgb,band);
    return grain*pigment*w*l.color*l.distanceAttenuation*l.shadowAttenuation;
   }
   half4 frag(V i):SV_Target
   {
    float3 n=normalize(i.n);
    float3 grain=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb*_BaseColor.rgb;
    float3 color=grain*float3(.16,.18,.25);
    color+=Wrapped(GetMainLight(TransformWorldToShadowCoord(i.w)),n,grain);
    #ifdef _ADDITIONAL_LIGHTS
    for(uint k=0;k<GetAdditionalLightsCount();k++)color+=Wrapped(GetAdditionalLight(k,i.w),n,grain);
    #endif
    return half4(MixFog(color,i.fog),1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
