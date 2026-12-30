Shader "TECHIN/Star glass"
{
    SubShader
    {
        Tags { "Queue"="Transparent+50" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V { float4 p:SV_POSITION; half4 color:COLOR; };
            V Vert(float3 p:POSITION,half4 color:COLOR)
            {
                V o;
                o.p=TransformObjectToHClip(p);
                o.color=color;
                return o;
            }
            half4 Frag(V i):SV_Target { return i.color; }
            ENDHLSL
        }
    }
}
