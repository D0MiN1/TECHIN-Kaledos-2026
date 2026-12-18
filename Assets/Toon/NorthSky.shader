Shader "TECHIN/Toon/Northern sky"
{
    Properties
    {
        _Dawn("Horizon",Color)=(1,.72,.47,1)
        _Zenith("Zenith",Color)=(.16,.41,.81,1)
        _Night("Midnight",Color)=(.033,.056,.22,1)
        _Aurora("Aurora",Color)=(.22,1,.78,1)
        _Clouds("Cloud cover",Range(.1,.8))=.49
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex SkyVertex
            #pragma fragment Sky
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _ToonWeather;
            float4 _Dawn,_Zenith,_Night,_Aurora;
            float _Clouds;
            struct V {float4 p:SV_POSITION;float3 dir:TEXCOORD0;};
            V SkyVertex(float3 p:POSITION)
            {
                V o;o.p=TransformObjectToHClip(p);o.dir=p;return o;
            }
            float hash(float2 p)
            {
                float3 h=frac(p.xyx*float3(.1031,.11369,.13787));
                h+=dot(h,h.yzx+19.19);
                return frac((h.x+h.y)*h.z);
            }
            float noise(float2 p)
            {
                float2 f=frac(p), j=floor(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(j),hash(j+float2(1,0)),f.x),
                    lerp(hash(j+float2(0,1)),hash(j+1),f.x),f.y);
            }
            half4 Sky(V i):SV_Target
            {
                float3 d=normalize(i.dir);
                float y=saturate(d.y);
                float night=_ToonWeather.x;
                float time=_Time.y;
                float3 dusk=lerp(_Dawn.rgb,half3(.33,.22,.59),smoothstep(.015,.23,y));
                dusk=lerp(dusk,_Zenith.rgb,smoothstep(.15,.55,y));
                float3 color=lerp(dusk,lerp(half3(.085,.18,.48),_Night.rgb,smoothstep(0,.48,y)),night);
                float2 tile=d.xz/(1+y)*146;
                float seed=hash(floor(tile));
                float2 star=abs(frac(tile)-.5);
                float disc=1-smoothstep(.03,.13,length(star));
                float rays=saturate(1-min(star.x,star.y)*34)*saturate(1-length(star)*3);
                color+=step(.932,seed)*(.45+.55*night)*(disc+rays*step(.986,seed))*(.84+.16*sin(time*2+seed*270));
                float2 band=d.xz*(2.3+y);
                float ribbon=.33+.098*sin(band.x*2.35+band.y+.19*time)+.044*cos(band.y*5+time*.23);
                float height=y-ribbon;
                float curtain=smoothstep(-.02,.042,height)*exp(-max(0,height)*8);
                float folds=.52+.35*noise(band*9+time*.2)+.13*sin(band.x*132+band.y*47+time);
                color+=lerp(_Aurora.rgb,half3(.36,.09,.85),saturate(height*5))*curtain*folds*night*_ToonWeather.z;
                float moon=length(d-normalize(float3(.36,.375,1)));
                color+=half3(.41,.6,1)*.52*exp(-moon*10);
                color=lerp(color,half3(1.7,1.66,1.44),1-smoothstep(.064,.066,moon));
                float2 p=d.xz/(.12+y)*2.35+time*float2(.017,.006);
                float n=.63*noise(p)+.26*noise(p*2.4)+.11*noise(p*4.8);
                float coverage=n+_Clouds-1+.19*_ToonWeather.w;
                float3 cloud=lerp(half3(1,.62,.48),half3(.46,.37,.69),smoothstep(.01,.055,coverage));
                cloud=lerp(cloud,half3(.085,.115,.29),night*.91);
                color=lerp(color,cloud,smoothstep(-.009,.008,coverage)*.77*smoothstep(.02,.13,y)*smoothstep(.082,.2,moon));
                return half4(lerp(color,unity_FogColor.rgb,saturate((.09-y)*9+_ToonWeather.w*.54)),1);
            }
            ENDHLSL
        }
    }
}
