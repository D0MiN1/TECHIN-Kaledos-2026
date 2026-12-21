Shader "TECHIN/Storybook/Painted surface"
{
    Properties
    {
        _BaseColor ("Pigment", Color) = (1,1,1,1)
        _Shade ("Shadow glaze", Color) = (.53,.50,.70,1)
        _Brush ("Paper and brush marks", 2D) = "gray" {}
        _Grain ("Brush strength", Range(0,1)) = .3
        _Glow ("Luminous pigment", Range(0,2)) = 0
        [HideInInspector] _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_Brush); SAMPLER(sampler_Brush);
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor, _Shade; float _Grain, _Glow;
            CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; float4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p:SV_POSITION; float3 world:TEXCOORD0; half3 n:TEXCOORD1; half4 c:COLOR; half fog:TEXCOORD2; };
            V Vert(A a)
            {
                UNITY_SETUP_INSTANCE_ID(a);
                V o; o.world=TransformObjectToWorld(a.p.xyz);
                o.p=TransformWorldToHClip(o.world); o.n=TransformObjectToWorldNormal(a.n);
                o.c=a.c; o.fog=ComputeFogFactor(o.p.z); return o;
            }
            // MainWorld sets these only while its lighting rig is active.
            #include "Assets/Toon/BootShadow.hlsl"
            float4 _NightInk;
            float4 _ChimeWave;
            half4 Frag(V i):SV_Target
            {
                half3 n=normalize(i.n);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                half light=smoothstep(-.40,.75,dot(n,sun.direction))*lerp(.30,1,sun.shadowAttenuation);
                float2 uv=i.world.xz*.26 + float2(i.world.y*.16,i.world.y*.42);
                half brush=SAMPLE_TEXTURE2D(_Brush,sampler_Brush,uv).r-.5;
                half3 pigment=_BaseColor.rgb*i.c.rgb*(1+brush*_Grain);
                half3 rgb=pigment*(lerp(_Shade.rgb,half3(1,.97,.94),light)+_Glow);
                rgb*=lerp(half3(1,1,1),sun.color,.22*light);
                half3 baseLit=rgb;
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData=(InputData)0;
                inputData.positionWS=i.world;
                inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p);
                uint count=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light fill=GetAdditionalLight(lightIndex,i.world);
                    rgb+=pigment*fill.color*saturate(dot(n,fill.direction))*min(fill.distanceAttenuation,1);
                LIGHT_LOOP_END
                #endif
                if (_NightInk.w > 0)
                {
                    // Match the flat groups of light on the village and the traveller.
                    half face=dot(n,sun.direction);
                    half band=smoothstep(.005,.135,face)*smoothstep(.32,.68,sun.shadowAttenuation);
                    band*=.69+.31*smoothstep(.54,.65,face);
                    half3 cold=lerp(half3(.25,.36,.63),_Shade.rgb,.35);
                    half3 lightTint=lerp(cold,lerp(1,sun.color,.42),band)*_NightInk.rgb;
                    half3 local=rgb-baseLit;
                    half rim=smoothstep(.64,.76,1-saturate(dot(n,GetWorldSpaceNormalizeViewDir(i.world))));
                    rgb=pigment*(lightTint+_Glow*1.41)+local*.92;
                    rgb+=rim*saturate(n.y+.18)*half3(.031,.063,.109);
                    if (_ChimeWave.w>0)
                    {
                        float delta=abs(distance(i.world.xz,_ChimeWave.xy)-_ChimeWave.z);
                        rgb+=half3(.4,.96,1)*saturate(1-delta*2.7)*_ChimeWave.w*saturate(n.y);
                    }
                    float2 xy=i.p.xy/_ScaledScreenParams.xy-.5;
                    rgb*=BootShadow(i.world,n.y)*(1-.21*dot(xy,xy));
                }
                return half4(MixFog(rgb,i.fog),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
