Shader "TECHIN/Toon/Winter Cel"
{
    Properties
    {
        _BaseColor("Albedo",Color)=(1,1,1,1)
        _Shade("Shadow tint",Color)=(.53,.56,.81,1)
        _Threshold("Shadow threshold",Range(-.6,.6))=.05
        [Toggle] _Three("Third tone",Float)=1
        _Ambient("Ambient",Range(0,1))=.35
        _Rim("Rim strength",Range(0,1))=.12
        _Spec("Highlight",Range(0,2))=.1
        _Gloss("Gloss",Range(3,110))=32
        _Glow("Emission",Range(0,4))=0
        _Wind("Wind amplitude",Range(0,.15))=0
        [KeywordEnum(Plain,Snow,Ice,Water)] _Finish("Surface",Float)=0
        [HideInInspector] _Cull("Cull",Float)=2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial)
        float4 _BaseColor,_Shade;
        float _Threshold,_Three,_Ambient,_Rim,_Spec,_Gloss,_Glow,_Wind,_Finish,_Cull;
        CBUFFER_END
        float4 _ToonWeather; // night, wind, extra effects, sky brightness
        #include "Assets/Toon/BootShadow.hlsl"
        float4 _ChimeWave;
        struct Attributes {float3 p:POSITION; float3 n:NORMAL; half4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID};
        struct Varyings {float4 pos:SV_POSITION; float3 world:TEXCOORD0; half3 n:TEXCOORD1; half3 dye:COLOR; half fog:TEXCOORD2;};
        Varyings Vertex(Attributes a)
        {
            UNITY_SETUP_INSTANCE_ID(a);
            Varyings o;
            o.world=TransformObjectToWorld(a.p);
            float t=_Time.y*1.72+dot(o.world.xz,float2(.8,.34));
            o.world.xz+=_Wind*_ToonWeather.z*(.5+_ToonWeather.y)*saturate(a.p.y*.5)*float2(sin(t),.48*cos(t*1.42));
            o.pos=TransformWorldToHClip(o.world);
            o.n=TransformObjectToWorldNormal(a.n);
            o.dye=a.c.rgb;
            o.fog=ComputeFogFactor(o.pos.z);
            return o;
        }
        half4 Depth(Varyings i):SV_Target {return 0;}
        ENDHLSL
        Pass
        {
            Name "Cel"
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Shade
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma shader_feature_local_fragment _FINISH_PLAIN _FINISH_SNOW _FINISH_ICE _FINISH_WATER
            float2 Hash(float2 p)
            {
                float3 q=frac(p.xyx*float3(.1031,.103,.0973));
                q+=dot(q,q.yzx+33.33);
                return frac((q.xx+q.yz)*q.zy);
            }
            float Fracture(float2 p)
            {
                float2 d=8;
                [unroll] for(int y=-1;y<=1;y++) [unroll] for(int x=-1;x<=1;x++)
                {
                    float2 cell=float2(x,y);
                    float2 delta=cell+.15+.7*Hash(floor(p)+cell)-frac(p);
                    float f=dot(delta,delta);
                    d=float2(min(d.x,f),min(d.y,max(d.x,f)));
                }
                float edge=d.y-d.x;
                return (1-smoothstep(.003,.011+fwidth(edge),edge))*saturate(1.3-d.x*2);
            }
            half4 Shade(Varyings i):SV_Target
            {
                half3 n=normalize(i.n), v=GetWorldSpaceNormalizeViewDir(i.world);
                float2 screen=GetNormalizedScreenSpaceUV(i.pos);
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                Light key=GetMainLight(float4(screen,0,1));
                #else
                Light key=GetMainLight(TransformWorldToShadowCoord(i.world));
                #endif
                float facing=dot(n,key.direction);
                float lit=smoothstep(_Threshold-.085,_Threshold+.085,facing)*smoothstep(.24,.79,key.shadowAttenuation);
                float high=lerp(1,smoothstep(.48,.57,facing),_Three);
                float band=lit*(.5+.5*high);
                float night=_ToonWeather.x;
                half3 pigment=i.dye*_BaseColor.rgb;
                half3 sky=lerp(half3(1,.98,1),half3(.33,.51,.91),night);
                half3 shadow=_Shade.rgb*lerp(.86,1.05,saturate(n.y+.14))+_Ambient*(.082+.16*saturate(n.y));
                half3 value=lerp(shadow,lerp(1,key.color,.48),band)*sky;
                float gleam=saturate(dot(n,SafeNormalize(key.direction+v)));
                float edge=1-saturate(dot(n,v));
                float rimMask=smoothstep(.57,.69,edge)*saturate(.38+facing+n.y*.35);
                half3 accent=_Rim*rimMask*half3(.54,.87,1)+_Spec*smoothstep(.42,.55,pow(gleam,_Gloss))*lit;
                #if defined(_FINISH_ICE) || defined(_FINISH_WATER)
                float2 uv=i.world.xz+i.world.y*.6;
                float2 reflected=reflect(-v,n).xz;
                float streak=sin(uv.x*3+uv.y*5+reflected.y*8);
                #if defined(_FINISH_WATER)
                streak=sin(uv.y*13+2*sin(uv.x*3+_Time.y)+_Time.y*2);
                #else
                float crack=Fracture(uv*.74+.03*sin(uv.yx*6));
                accent+=half3(.38,.84,1)*crack;
                #endif
                pigment=lerp(pigment,half3(.38,.85,.98),.45*edge+.12*(1+sin(uv.x+uv.y)));
                accent+=smoothstep(.89,.94,streak)*(.06+.36*edge)*half3(.68,1,1);
                #elif defined(_FINISH_SNOW)
                float2 grid=i.world.xz*4.5;
                float2 rand=Hash(floor(grid));
                float fleck=1-smoothstep(.015,.058,length(frac(grid)-rand));
                accent+=fleck*step(.89,rand.x)*saturate(sin(_Time.y*2+rand.y*56))*1.6;
                #endif
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData=(InputData)0;
                inputData.positionWS=i.world;
                inputData.normalizedScreenSpaceUV=screen;
                uint count=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light fill=GetAdditionalLight(lightIndex,i.world);
                    float f=saturate(dot(n,fill.direction)*.8+.2)*min(fill.distanceAttenuation,1)*fill.shadowAttenuation;
                    value+=fill.color*(.64*f+.16*smoothstep(.08,.14,f));
                LIGHT_LOOP_END
                #endif
                #if defined(_SCREEN_SPACE_OCCLUSION)
                value*=lerp(1,GetScreenSpaceAmbientOcclusion(screen).indirectAmbientOcclusion,.72);
                #endif
                half3 rgb=pigment*(value+_Glow)+accent*_ToonWeather.z;
                float echo=abs(distance(i.world.xz,_ChimeWave.xy)-_ChimeWave.z);
                rgb+=half3(.4,.96,1)*saturate(1-echo*2.7)*_ChimeWave.w*saturate(n.y);
                rgb*=BootShadow(i.world,n.y);
                return half4(MixFog(rgb,i.fog),1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags {"LightMode"="ShadowCaster"}
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex Cast
            #pragma fragment Depth
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma multi_compile_instancing
            float3 _LightDirection, _LightPosition;
            Varyings Cast(Attributes a)
            {
                Varyings o=Vertex(a);
                float3 dir=_LightDirection;
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                dir=normalize(_LightPosition-o.world);
                #endif
                o.pos=TransformWorldToHClip(ApplyShadowBias(o.world,o.n,dir));
                o.pos=ApplyShadowClamping(o.pos);
                return o;
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags {"LightMode"="DepthOnly"}
            ColorMask R
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Depth
            #pragma multi_compile_instancing
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
