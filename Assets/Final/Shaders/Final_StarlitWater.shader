Shader "CG/Final/StarlitWater"
{
 Properties{
 _DeepColor("Deep Water",Color)=(.018,.065,.11,1)
 _WaveStrength("Ripple normal strength",Range(0,.2))=.045
 _TwinkleSpeed("Sky twinkle speed",Float)=2.2
 _TwinkleAmount("Sky twinkle amount",Range(0,1))=.55
 _GardenReflection("Garden Reflection Probe",Cube)=""{}
 _GardenReflection_HDR("Probe HDR decode",Vector)=(1,1,0,0)
 }
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass{Tags{"LightMode"="UniversalForwardOnly"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _ADDITIONAL_LIGHTS
 #pragma multi_compile _ _REFLECTION_PROBE_BOX_PROJECTION
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _DeepColor,_GardenReflection_HDR;float _WaveStrength,_TwinkleSpeed,_TwinkleAmount;
 CBUFFER_END
 TEXTURECUBE(_GardenReflection);SAMPLER(sampler_GardenReflection);
 float4 _Stars[24],_StarData[24];
 struct A{float3 p:POSITION;};
 struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;float fog:TEXCOORD1;};
 V vert(A i){V o;o.w=TransformObjectToWorld(i.p);o.p=TransformWorldToHClip(o.w);o.fog=ComputeFogFactor(o.p.z);return o;}
 float3 WaterLight(Light l,float3 n,float3 v)
 {
  float diffuse=saturate(dot(n,l.direction));
  float spec=pow(saturate(dot(reflect(-l.direction,n),v)),100);
  return (_DeepColor.rgb*diffuse+spec*.22)*l.color*min(l.distanceAttenuation,2.0);
 }
 half4 frag(V i):SV_Target
 {
  float time=_Time.y;
  float2 p=i.w.xz;
  float dx=cos(p.x*3.1+time*.8)+.4*cos(dot(p,float2(1.7,2.6))-time*1.1);
  float dz=sin(p.y*3.8-time*.7)+.4*sin(dot(p,float2(2.3,-1.8))+time);
  float3 n=normalize(float3(dx*_WaveStrength,1,dz*_WaveStrength));
  float3 v=SafeNormalize(GetCameraPositionWS()-i.w),r=reflect(-v,n);
  float fresnel=.06+.94*pow(1-saturate(dot(n,v)),5);
  float3 color=_DeepColor.rgb*.65;
  float4 probeSample=SAMPLE_TEXTURECUBE_LOD(_GardenReflection,sampler_GardenReflection,r,0);
  float3 environment=DecodeHDREnvironment(probeSample,_GardenReflection_HDR);
  color+=min(environment,2.0)*(.25+fresnel*.5);
  color+=WaterLight(GetMainLight(),n,v);
  #ifdef _ADDITIONAL_LIGHTS
  for(uint j=0;j<GetAdditionalLightsCount();j++)color+=WaterLight(GetAdditionalLight(j,i.w),n,v);
  #endif
  // Same direction, phase, frequency and clock as the actual sky mesh.
  for(int k=0;k<24;k++)
  {
   float4 d=_StarData[k];float alignment=max(0,1-dot(r,_Stars[k].xyz));
   float wave=.5+.5*sin(time*_TwinkleSpeed*(.7+d.x*.1)+d.x);
   float twinkle=lerp(1-_TwinkleAmount,1,wave);
   color+=float3(.65,.8,1)*exp(-alignment*18000)*min(d.y,1.2)*twinkle*.35;
  }
  return half4(MixFog(min(color,1.5),i.fog),1);
 }
 ENDHLSL
 }
 }
}
