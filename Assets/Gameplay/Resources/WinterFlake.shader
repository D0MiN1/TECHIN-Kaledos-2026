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
            struct V { float4 position : SV_POSITION; float2 uv : TEXCOORD0; half fade : TEXCOORD1; };
            V Vert(float3 position : POSITION, float2 uv : TEXCOORD0)
            {
                V o;
                o.position=TransformObjectToHClip(position);
                o.uv=uv;
                o.fade=smoothstep(.42,1.65,o.position.w)*(1-smoothstep(9,14,o.position.w));
                return o;
            }
            half4 Frag(V i) : SV_Target
            {
                float2 p = i.uv * 2 - 1;
                half2 q=abs(p);
                half ridge=min(q.x,abs(.5*q.x-.866*q.y));
                half arm=(1-smoothstep(.058,.213,ridge))*(1-smoothstep(.47,.98,length(p)));
                half powder=saturate(1-dot(p,p));
                half sharp=1-smoothstep(.12,.48,fwidth(p.x));
                return half4(.851,.936,1,lerp(powder*.76,arm*.79+powder*.2,sharp)*i.fade);
            }
            ENDHLSL
        }
    }
}
