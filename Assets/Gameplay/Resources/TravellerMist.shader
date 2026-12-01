Shader "TECHIN/Traveller Mist"
{
    Properties
    {
        [HideInInspector] _DepthTest ("Depth test", Float) = 5
        [HideInInspector] _ColorMask ("Color mask", Float) = 15
        [HideInInspector] _StencilTest ("Stencil test", Float) = 8
        [HideInInspector] _StencilPass ("Stencil operation", Float) = 0
        [HideInInspector] _Cloud ("Cloud", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+50" }
        Pass
        {
            Cull Off ZWrite Off ZTest [_DepthTest]
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask [_ColorMask]
            Stencil { Ref 1 ReadMask 1 WriteMask 1 Comp [_StencilTest] Pass [_StencilPass] }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float3 pos : POSITION; float2 uv : TEXCOORD0; float3 normal : NORMAL; };
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 normal : TEXCOORD1; };
            float _Cloud;
            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(v.pos);
                o.uv = v.uv;
                o.normal = TransformObjectToWorldNormal(v.normal);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                if (_Cloud > .5)
                {
                    float2 p = i.uv * 2 - 1;
                    float t = _Time.y * .65;
                    float waves = sin(11*p.x + 3*p.y + t) * sin(7*p.y - t)
                                + .5*sin(9*p.y + 4*p.x + t);
                    float mist = 1 - smoothstep(.34, .94, length(p) + .075 * waves);
                    return half4(.47,.80,.91, mist * (.27 + .05 * waves));
                }
                float lit = saturate(dot(normalize(i.normal), normalize(float3(-.4,.85,-.3))) * .5 + .5);
                return half4(lerp(half3(.24,.57,.67), half3(.91,.97,.88), lit), .91);
            }
            ENDHLSL
        }
    }
}
