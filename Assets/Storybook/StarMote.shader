Shader "TECHIN/Storybook/Star mote"
{
 Properties { _Tint ("Magic tint",Color)=(.37,1,.62,1) }
 SubShader { Tags { "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass { ZWrite Off Cull Off Blend SrcAlpha One
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 half4 _Tint;
 CBUFFER_END
 struct V {float4 p:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0,half4 color:COLOR){V o;o.p=TransformObjectToHClip(p);o.uv=uv;o.color=color;return o;}
 half4 frag(V i):SV_Target {float2 p=abs(i.uv*2-1);float d=saturate(1-length(p));float star=saturate(1-min(p.x*7+p.y,p.y*7+p.x));return half4(_Tint.rgb,i.color.a*(star+.22*d*d));}
 ENDHLSL
 } }
}
