Shader "TECHIN/Echo Light"
{
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend One One
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V {float4 position:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR;};
            V Vert(float3 center:POSITION,float2 corner:TEXCOORD0,half4 color:COLOR,float2 data:TEXCOORD1)
            {
                V o;
                float3 view=TransformWorldToView(center);
                float t=_Time.y*1.72+data.y;
                float2 delta=corner*data.x;
                view.xy+=delta;
                view.z+=.14;
                o.position=mul(UNITY_MATRIX_P,float4(view,1));
                o.color=color*(.91+.09*sin(t*2.7));
                o.uv=corner;
                return o;
            }
            half4 Frag(V i):SV_Target
            {
                float2 p=abs(i.uv);
                half falloff=saturate(1-length(p));
                half glint=pow(saturate(1-min(p.x,p.y)*38),2)*pow(falloff,5);
                return half4(i.color.rgb*(pow(falloff,3)+glint*i.color.a*12),0);
            }
            ENDHLSL
        }
    }
}
