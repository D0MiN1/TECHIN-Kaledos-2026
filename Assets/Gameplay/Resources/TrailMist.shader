Shader "TECHIN/Trail Mist"
{
    Properties { _BaseColor ("Tint", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Back
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END
            struct Varyings { float4 clipPos : SV_POSITION; float3 world : TEXCOORD0; half3 normal : TEXCOORD1; };
            Varyings Vert(float3 position : POSITION, float3 normal : NORMAL)
            {
                Varyings o;
                o.world = TransformObjectToWorld(position);
                o.clipPos = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(normal);
                return o;
            }
            float Noise(float3 p)
            {
                float3 seed=frac(p*float3(.1031,.11369,.13787));
                seed+=dot(seed,seed.yzx+19.19);
                return frac((seed.x+seed.y)*seed.z);
            }
            float Plume(float3 samplePos)
            {
                float3 p=floor(samplePos), u=frac(samplePos);
                u=u*u*(3-2*u);
                float bottom=lerp(lerp(Noise(p),Noise(p+float3(1,0,0)),u.x),
                    lerp(Noise(p+float3(0,1,0)),Noise(p+float3(1,1,0)),u.x),u.y);
                p.z+=1;
                float top=lerp(lerp(Noise(p),Noise(p+float3(1,0,0)),u.x),
                    lerp(Noise(p+float3(0,1,0)),Noise(p+float3(1,1,0)),u.x),u.y);
                return lerp(bottom,top,u.z);
            }
            half4 Frag(Varyings i) : SV_Target
            {
                half facing = saturate(dot(normalize(i.normal), GetWorldSpaceNormalizeViewDir(i.world)));
                float t=_Time.y;
                float3 p=i.world*float3(1.7,2.4,1.7)+float3(.37,-.91,.16)*t;
                half drift=Plume(p);
                half veil=smoothstep(.1,.94,facing+.49*(drift-.52));
                half fold=smoothstep(.27,.78,drift);
                half3 soot=lerp(half3(.009,.007,.021),half3(.106,.09,.133),fold*.77);
                half3 magic=_BaseColor.rgb*(.24+.57*fold)+half3(.029,.283,.176)*saturate(1-facing);
                return half4(lerp(soot,magic,saturate(_BaseColor.g*6)),veil*(.39+.32*fold));
            }
            ENDHLSL
        }
    }
}
