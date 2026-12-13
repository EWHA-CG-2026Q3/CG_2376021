// S19 Phong + S20 Rim and vertex color, adapted for narrow double-sided leaves.
Shader "CG/Final/IrisLeaf"
{
 Properties {
  _BaseColor("Leaf tint",Color)=(.3,.65,.26,1)
  _TipColor("Leaf tip",Color)=(.55,.76,.30,1)
  _RimColor("Moonlit edge",Color)=(.12,.24,.25,1)
  _Shininess("Shininess",Range(8,128))=36
  _RimPower("Rim power",Range(1,8))=4
 }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
  Cull Off
  Pass {
   Tags {"LightMode"="UniversalForwardOnly"}
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ _ADDITIONAL_LIGHTS
   #pragma multi_compile_fog
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   CBUFFER_START(UnityPerMaterial)
   float4 _BaseColor,_TipColor,_RimColor;float _Shininess,_RimPower;
   CBUFFER_END
   struct A {float3 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;float4 color:COLOR;};
   struct V {float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float4 color:COLOR;float fog:TEXCOORD3;};
   V vert(A i){V o;o.w=TransformObjectToWorld(i.p);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);o.uv=i.uv;o.color=i.color;o.fog=ComputeFogFactor(o.p.z);return o;}
   float3 LeafLight(Light l,float3 n,float3 v,float3 base)
   {
    float d=saturate(dot(n,l.direction));
    float spec=pow(saturate(dot(reflect(-l.direction,n),v)),_Shininess);
    return (base*d+float3(.32,.38,.25)*spec*.22)*l.color*min(l.distanceAttenuation,1.5);
   }
   half4 frag(V i,bool front:SV_IsFrontFace):SV_Target
   {
    float3 n=normalize(i.n)*(front?1:-1),v=SafeNormalize(GetCameraPositionWS()-i.w);
    float3 base=lerp(_BaseColor.rgb,_TipColor.rgb,i.uv.y*.72)*i.color.rgb;
    // A narrow pale midrib and darker edges use mesh UVs, without an external map.
    float midrib=pow(saturate(1-abs(i.uv.x*2-1)),18);
    base*=.8+.2*sin(i.uv.x*3.14159265);base+=float3(.06,.08,.025)*midrib;
    float3 color=base*.34+LeafLight(GetMainLight(),n,v,base);
    #ifdef _ADDITIONAL_LIGHTS
    for(uint k=0;k<GetAdditionalLightsCount();k++)color+=LeafLight(GetAdditionalLight(k,i.w),n,v,base);
    #endif
    color+=_RimColor.rgb*pow(1-saturate(dot(n,v)),_RimPower)*.35;
    return half4(MixFog(min(color,1.2),i.fog),1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"
 }
}
