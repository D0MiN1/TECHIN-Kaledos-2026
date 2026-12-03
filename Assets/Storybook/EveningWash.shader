Shader "TECHIN/Storybook/Evening wash"
{
 Properties { _Horizon ("Horizon", Color)=(.71,.66,.78,1) _Zenith ("Zenith", Color)=(.09,.16,.31,1) }
 SubShader { Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
 Pass { Cull Off ZWrite Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 half4 _Horizon,_Zenith;
 CBUFFER_END
 struct V {float4 p:SV_POSITION;float3 ray:TEXCOORD0;};
 V vert(float3 p:POSITION){V o;o.p=TransformObjectToHClip(p);o.ray=p;return o;}
 half4 frag(V i):SV_Target {float3 r=normalize(i.ray);float t=smoothstep(-.08,.72,r.y+.025*sin(8*r.x+3*r.z));return half4(lerp(_Horizon.rgb,_Zenith.rgb,t),1);}
 ENDHLSL
 } }
}
