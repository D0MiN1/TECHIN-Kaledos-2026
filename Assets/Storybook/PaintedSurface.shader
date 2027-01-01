Shader "TECHIN/Storybook/Painted surface"
{
    Properties
    {
        _BaseColor ("Pigment", Color) = (1,1,1,1)
        _Shade ("Shadow glaze", Color) = (.53,.50,.70,1)
        [ToggleUI] _Glacier ("Ice reflections", Float) = 0
        _Glow ("Luminous pigment", Range(0,2)) = 0
        [HideInInspector] _InteractionFocus ("Interaction focus", Float) = 0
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
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor, _Shade; float _Glow, _Glacier, _InteractionFocus;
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
            #include "Assets/Toon/PolarLight.hlsl"
            float4 _NightInk;
            float4 _ChimeWave;
            half4 Frag(V i):SV_Target
            {
                half3 n=normalize(i.n);
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                Light sun=GetMainLight(float4(GetNormalizedScreenSpaceUV(i.p),0,1));
                #else
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                #endif
                half face=dot(n,sun.direction);
                half upward=saturate(n.y);
                half3 pigment=_BaseColor.rgb*i.c.rgb;
                // Vertex colours carry the depth of snow and the shade under each bough.
                half direct=smoothstep(-.095,.185,face)*smoothstep(.2,.8,sun.shadowAttenuation);
                half band=direct*(.67+.33*smoothstep(.48,.72,face));
                half3 bounce=lerp(half3(.145,.195,.34),half3(.34,.48,.74),upward);
                half3 shade=lerp(bounce,_Shade.rgb,.32);
                half3 lit=lerp(shade,lerp(1,sun.color,.42),band);
                half3 local=0;
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData=(InputData)0;
                inputData.positionWS=i.world;
                inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p);
                uint count=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light fill=GetAdditionalLight(lightIndex,i.world);
                    local+=fill.color*saturate(dot(n,fill.direction)*.85+.15)*min(fill.distanceAttenuation,1);
                LIGHT_LOOP_END
                #endif
                #if defined(_SCREEN_SPACE_OCCLUSION)
                float2 screen=GetNormalizedScreenSpaceUV(i.p);
                lit*=lerp(1,GetScreenSpaceAmbientOcclusion(screen).indirectAmbientOcclusion,.72);
                #endif
                half3 tint=_NightInk.w>0 ? _NightInk.rgb : half3(1,1,1);
                half3 rgb=pigment*(lit*tint+_Glow*1.32+local*.94);
                half3 view=GetWorldSpaceNormalizeViewDir(i.world);
                if (_NightInk.w > 0)
                {
                    rgb=PolarLight(rgb,n,view,pigment,band);
                    half frost=smoothstep(.52,.785,min(pigment.b,min(pigment.g,pigment.r)));
                    rgb+=SnowCrystal(i.world,n.y)*frost*_ToonWeather.z*half3(.84,1,1.14);
                    if(_Glacier>0 && _ToonWeather.z>0)
                    {
                        // Cold sky reflected in the lake and on each quartz facet.
                        float3 reflected=reflect(-view,n);
                        half fresnel=1-saturate(dot(view,n));
                        half skyBand=smoothstep(.04,.39,reflected.y);
                        half3 sky=lerp(half3(.093,.248,.356),half3(.382,.664,.811),skyBand);
                        half streak=smoothstep(.947,.969,dot(reflected,half3(.32,.33,.888)));
                        half weight=fresnel*fresnel;
                        rgb=lerp(rgb,sky*tint,.086+.45*weight);
                        rgb+=half3(.55,.865,1)*(.33*streak*weight+.22*SnowCrystal(i.world,n.y));
                    }
                    if (_ChimeWave.w>0)
                    {
                        float delta=abs(distance(i.world.xz,_ChimeWave.xy)-_ChimeWave.z);
                        rgb+=half3(.4,.96,1)*saturate(1-delta*2.7)*_ChimeWave.w*saturate(n.y);
                    }
                    float2 xy=i.p.xy/_ScaledScreenParams.xy-.5;
                    rgb*=BootShadow(i.world,n.y)*(1-.21*dot(xy,xy));
                }
                rgb=InteractionRim(rgb,n,view,_InteractionFocus);
                return half4(MixFog(rgb,i.fog),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
