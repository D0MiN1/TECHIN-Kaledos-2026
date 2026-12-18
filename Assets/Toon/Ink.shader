Shader "TECHIN/Toon/Silhouette"
{
    Properties
    {
        _Color("Ink",Color)=(.09,.08,.23,1)
        _Width("Pixels",Range(0,4))=1.35
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Geometry+25"}
        Pass
        {
            Tags {"LightMode"="SRPDefaultUnlit"}
            Cull Front ZWrite Off Offset 1,1
            HLSLPROGRAM
            #pragma vertex Edge
            #pragma fragment Ink
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color; float _Width;
            CBUFFER_END
            float _ToonInk;
            struct V {float4 p:SV_POSITION; half fog:TEXCOORD0;};
            V Edge(float3 p:POSITION,float3 n:NORMAL)
            {
                V o;
                o.p=TransformObjectToHClip(p);
                float2 dir=TransformWorldToViewDir(TransformObjectToWorldNormal(n)).xy;
                o.p.xy+=dir*rsqrt(dot(dir,dir)+.001)*_Width*_ToonInk*2*o.p.w/_ScaledScreenParams.xy*saturate(10/max(.1,o.p.w));
                o.fog=ComputeFogFactor(o.p.z);
                return o;
            }
            half4 Ink(V i):SV_Target {clip(_ToonInk-.01); return half4(MixFog(_Color.rgb,i.fog),1);}
            ENDHLSL
        }
    }
}
