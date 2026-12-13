Shader "CG/Final/Firefly"
{
 SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent"}Pass{
 ZWrite Off Cull Off Blend One One
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct A{float3 p:POSITION;float2 uv:TEXCOORD0;float4 c:COLOR;};
 struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float4 c:COLOR;};
 V vert(A i){V o;o.p=TransformObjectToHClip(i.p);o.uv=i.uv;o.c=i.c;return o;}
 half4 frag(V i):SV_Target{return half4(i.c.rgb*exp(-dot(i.uv,i.uv)*5),1);}
 ENDHLSL
 }}
}
