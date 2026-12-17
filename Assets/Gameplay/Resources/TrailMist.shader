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
            half4 Frag(Varyings i) : SV_Target
            {
                half facing = saturate(dot(normalize(i.normal), GetWorldSpaceNormalizeViewDir(i.world)));
                return half4(_BaseColor.rgb, .7h * facing * facing);
            }
            ENDHLSL
        }
    }
}
