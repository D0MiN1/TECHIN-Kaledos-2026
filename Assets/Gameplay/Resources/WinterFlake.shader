Shader "TECHIN/Winter Flake"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            V Vert(float3 position : POSITION, float2 uv : TEXCOORD0)
            {
                V o; o.position = TransformObjectToHClip(position); o.uv = uv; return o;
            }
            half4 Frag(V i) : SV_Target
            {
                float2 p = i.uv * 2 - 1;
                return half4(.86,.94,1,saturate(1-dot(p,p))*.75);
            }
            ENDHLSL
        }
    }
}
