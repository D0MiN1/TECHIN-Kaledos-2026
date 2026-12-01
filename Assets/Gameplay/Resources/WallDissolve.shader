Shader "TECHIN/Wall Dissolve"
{
    Properties { _MainTex ("Revealed world", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+50" }
        Pass
        {
            Cull Off ZWrite Off ZTest Greater
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vert(float3 pos : POSITION)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(pos);
                o.uv = pos.xy + .5;
                return o;
            }
            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1,311.7))) * 43758.5453);
            }
            float Noise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = smoothstep(0, 1, frac(p));
                return lerp(lerp(Hash(cell), Hash(cell + float2(1,0)), f.x),
                            lerp(Hash(cell + float2(0,1)), Hash(cell + 1), f.x), f.y);
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.uv * 2 - 1;
                float coarse = Noise(p * 4.5);
                float grain = Noise(p * 18);
                float edge = .83 - length(p) + .21 * (coarse - .5) + .095 * (grain - .5);
                clip(edge);
                half3 scene = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).rgb;
                float rim = 1 - smoothstep(.003, .035 + .015 * grain, edge);
                return half4(lerp(scene, half3(.39,.65,.71), rim * .78), 1);
            }
            ENDHLSL
        }
    }
}
