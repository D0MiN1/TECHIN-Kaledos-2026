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
                float3 dusk=lerp(_Dawn.rgb,half3(.34,.36,.61),smoothstep(.05,.35,y));
                dusk=lerp(dusk,_Zenith.rgb,smoothstep(.24,.69,y));
                float3 color=lerp(dusk,lerp(half3(.054,.157,.29),_Night.rgb,smoothstep(.04,.44,y)),night);
                float sunset=saturate(dot(d,normalize(float3(-.92,.26,.23))));
                color+=half3(.65,.27,.112)*pow(sunset,8)*(1-night)*(1-_ToonWeather.w);
                float2 tile=d.xz/(1+y)*146;
                float seed=hash(floor(tile));
                float2 star=abs(frac(tile)-.5-.56*(float2(hash(floor(tile)+3),hash(floor(tile)+7))-.5));
                float disc=1-smoothstep(.03,.13,length(star));
                float rays=saturate(1-min(star.x,star.y)*34)*saturate(1-length(star)*3);
                color+=step(.932,seed)*(.45+.55*night)*(disc+rays*step(.986,seed))*(.84+.16*sin(time*2+seed*270));
                float2 band=d.xz*(2.3+y);
                float ribbon=.24+.09*sin(band.x*2.35+band.y+.19*time)+.044*cos(band.y*5+time*.23);
                float height=y-ribbon;
                float echo=height-.107-.029*sin(5*band.x+2*band.y+time*.12);
                float veil=smoothstep(-.004,.026,echo)*exp(-max(0,echo)*12);
                float curtain=smoothstep(-.02,.042,height)*exp(-max(0,height)*8);
                float folds=.46+.24*noise(band*9+time*.2)+.09*sin(band.x*121+band.y*47+time);
                float clearSky=(1-.92*_ToonWeather.w)*night*_ToonWeather.z;
                color+=(lerp(_Aurora.rgb,half3(.078,.19,.61),saturate(height*5))*curtain+
                    half3(.24,.117,.56)*veil)*folds*clearSky;
                color+=half3(.09,.32,.29)*exp(-abs(height-.018)*83)*clearSky;
                float moon=length(d-normalize(float3(.191,.33,1)));
                color+=half3(.41,.6,1)*.52*exp(-moon*10);
                float moonLight=1-smoothstep(.043,.046,moon);
                float halo=1-smoothstep(.001,.0035,abs(moon-.066));
                color+=half3(.16,.18,.28)*halo*night*_ToonWeather.z;
                float maria=smoothstep(.54,.65,noise(d.xy*84));
                color=lerp(color,half3(1.52,1.56,1.41)-maria*.16,moonLight);
                // Flat banks of high cloud. Leave a clean horizon behind the treetops.
                float2 p=d.xz/(.25+y)*float2(1.42,3.8)+time*float2(.009,.002);
                float n=.60*noise(p)+.28*noise(p*2.7)+.12*noise(p*5.2+time*.003);
                float coverage=n+_Clouds-1.10+.10*_ToonWeather.w;
                // Break up the flat pink ceiling in storms and soften the holes above the mountains.
                float3 cloud=lerp(half3(.67,.46,.54),half3(.038,.081,.173),night);
                cloud+=half3(.36,.195,.121)*(1-night)*(1-smoothstep(.002,.057,coverage));
                color=lerp(color,cloud,smoothstep(-.037,.11,coverage)*.52*smoothstep(.01,.14,y)*smoothstep(.07,.22,moon));
                return half4(lerp(color,unity_FogColor.rgb,saturate((.09-y)*9+_ToonWeather.w*.31)),1);
            }
            ENDHLSL
        }
    }
}
