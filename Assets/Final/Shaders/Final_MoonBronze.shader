Shader "CG/Final/MoonBronze"
{
 Properties
 {
  _BaseMap("Base Map",2D)="white"{} _BumpMap("Normal Map",2D)="bump"{} _OcclusionMap("Occlusion Map",2D)="white"{}
  _BaseColor("Bronze Tint",Color)=(.4,.25,.1,1)
  _RimColor("Moon Rim",Color)=(.12,.3,.4,1)
  _Shininess("Blinn exponent",Range(8,128))=48
  _BumpScale("Normal strength",Range(0,2))=1
 }
 SubShader
 {
  Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
  Pass
  {
   Tags{"LightMode"="UniversalForwardOnly"}
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
   #pragma multi_compile _ _SHADOWS_SOFT
   #pragma multi_compile _ _ADDITIONAL_LIGHTS
   #pragma multi_compile _ _REFLECTION_PROBE_BLENDING
   #pragma multi_compile _ _REFLECTION_PROBE_BOX_PROJECTION
   #pragma multi_compile_fog
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
   TEXTURE2D(_BumpMap);SAMPLER(sampler_BumpMap);
   TEXTURE2D(_OcclusionMap);SAMPLER(sampler_OcclusionMap);
   CBUFFER_START(UnityPerMaterial)
   float4 _BaseColor,_RimColor,_BaseMap_ST;float _Shininess,_BumpScale;
   CBUFFER_END
   struct A{float4 p:POSITION;float3 n:NORMAL;float4 t:TANGENT;float2 uv:TEXCOORD0;};
   struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float4 t:TEXCOORD2;float2 uv:TEXCOORD3;float fog:TEXCOORD4;};
   V vert(A i){V o;o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);o.t=float4(TransformObjectToWorldDir(i.t.xyz),i.t.w*GetOddNegativeScale());o.uv=TRANSFORM_TEX(i.uv,_BaseMap);o.fog=ComputeFogFactor(o.p.z);return o;}
   float3 Direct(Light l,float3 n,float3 v,float3 albedo)
   {
    float diffuse=saturate(dot(n,l.direction));
    float3 h=SafeNormalize(l.direction+v);
    float specular=pow(saturate(dot(n,h)),_Shininess)*diffuse;
    return (albedo*diffuse+float3(.9,.65,.28)*specular)*l.color*l.distanceAttenuation*l.shadowAttenuation;
   }
   half4 frag(V i):SV_Target
   {
    float3 n=normalize(i.n),t=normalize(i.t.xyz);float3 b=cross(n,t)*i.t.w;
    float3 nt=UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv),_BumpScale);
    n=normalize(nt.x*t+nt.y*b+nt.z*n);
    float3 v=SafeNormalize(GetCameraPositionWS()-i.w);
    float3 albedo=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb*_BaseColor.rgb;
    float ao=SAMPLE_TEXTURE2D(_OcclusionMap,sampler_OcclusionMap,i.uv).r;
    float3 color=albedo*(float3(.35,.30,.25)+max(0,SampleSH(n)))*ao;
    color+=Direct(GetMainLight(TransformWorldToShadowCoord(i.w)),n,v,albedo);
    #ifdef _ADDITIONAL_LIGHTS
    for(uint k=0;k<GetAdditionalLightsCount();k++)color+=Direct(GetAdditionalLight(k,i.w),n,v,albedo);
    #endif
    float fresnel=.08+.92*pow(1-saturate(dot(n,v)),5);
    color+=GlossyEnvironmentReflection(reflect(-v,n),i.w,.22,ao)*fresnel*.65;
    color+=_RimColor.rgb*pow(1-saturate(dot(n,v)),3)*ao;
    return half4(MixFog(color,i.fog),1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
