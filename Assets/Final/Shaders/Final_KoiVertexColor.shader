// S19/S20 Phong and vertex colors. The koi markings are stored in the mesh.
Shader "CG/Final/KoiVertexColor"
{
 Properties {_Shininess("Wet skin highlight",Range(8,128))=56}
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
   float _Shininess;
   CBUFFER_END
   struct A {float3 p:POSITION;float3 n:NORMAL;float4 c:COLOR;};
   struct V {float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;float fog:TEXCOORD2;};
   V vert(A i){V o;o.w=TransformObjectToWorld(i.p);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);o.c=i.c;o.fog=ComputeFogFactor(o.p.z);return o;}
   float3 FishLight(Light l,float3 n,float3 v,float3 c){float d=saturate(dot(n,l.direction));float s=pow(saturate(dot(n,SafeNormalize(l.direction+v))),_Shininess);return(c*d+s*.18)*l.color*min(l.distanceAttenuation,1.5);}
   half4 frag(V i,bool front:SV_IsFrontFace):SV_Target {
    float3 n=normalize(i.n)*(front?1:-1),v=SafeNormalize(GetCameraPositionWS()-i.w);
    float3 col=i.c.rgb*.48+FishLight(GetMainLight(),n,v,i.c.rgb);
    #ifdef _ADDITIONAL_LIGHTS
    for(uint k=0;k<GetAdditionalLightsCount();k++)col+=FishLight(GetAdditionalLight(k,i.w),n,v,i.c.rgb);
    #endif
    return half4(MixFog(min(col,1.25),i.fog),1);
   }
   ENDHLSL
  }
 }
}
