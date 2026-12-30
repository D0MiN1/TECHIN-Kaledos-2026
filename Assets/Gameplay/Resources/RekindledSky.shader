Shader "TECHIN/Rekindled sky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float _Age;
            struct V { float4 clip:SV_POSITION; float3 ray:TEXCOORD0; };
            V Vert(float3 p:POSITION)
            {
                V o;
                o.clip=TransformObjectToHClip(p);
                o.ray=p;
                return o;
            }
            float hash(float2 p)
            {
                float3 v=frac(p.xyx*float3(.1031,.11369,.13787));
                v+=dot(v,v.yzx+19.19);
                return frac((v.x+v.y)*v.z);
            }
            float stars(float2 uv, float limit)
            {
                float2 id=floor(uv);
                float seed=hash(id);
                float2 p=abs(frac(uv)-.2-.6*float2(hash(id+3),hash(id-7)));
                float r=length(p);
                float s=1-smoothstep(.01,.063,r);
                s+=step(.976,seed)*saturate(1-min(p.x,p.y)*56)*saturate(1-r*6);
                return step(limit,seed)*s*(.7+.3*sin(_Age*2+seed*270));
            }
            half4 Frag(V i):SV_Target
            {
                float3 d=normalize(i.ray);
                float t=_Age;
                float2 sky=d.xz/(1+abs(d.y));
                float h=saturate(d.y);
                float age=t-3.63;
                float lit=smoothstep(-.25,.25,age);
                float3 col=lerp(float3(.043,.092,.225),float3(.005,.011,.061),smoothstep(.06,.52,h));
                col=lerp(col,float3(.001,.002,.023),smoothstep(.45,.86,h));
                float specks=stars(sky*69,.84)*.7+stars(sky*135,.76)*.23;
                col+=specks*float3(.77,.9,1)*smoothstep(.055,.29,h);

                // Wind-blown folds rise above the mountains as the last shard arrives.
                float x=d.x*4.5;
                float band=.22+.095*sin(x+.39*t)+.06*sin(2.4*x-.17*t)+.021*sin(4.5*x+.3*t);
                float f=h-band;
                float curtains=.6+.19*sin(9*x+t)+.12*sin(38*x-t)+.048*sin(137*x);
                float streamer=exp(-abs(f)*17)*smoothstep(-.028,.018,f);
                float3 green=float3(.024,.68,.44);
                col+=green*(.13+lit*.63)*streamer*curtains;
                col+=float3(.17,.067,.40)*(.19+.7*lit)*exp(-abs(f-.14)*8)*curtains;
                col+=green*.18*lit*exp(-abs(f)*115);

                float3 view=mul((float3x3)UNITY_MATRIX_V,d);
                float2 p=view.xy/max(.01,-view.z)-float2(0,.146);
                float r=length(p);
                float flare=exp(-abs(age)*3.2);
                float warm=lit*(1.15+.09*cos(t*3));
                float3 amber=float3(1,.51,.10);
                float rays=exp(-abs(p.x)*236-abs(p.y)*6)+exp(-abs(p.y)*310-abs(p.x)*8);
                float ring=exp(-abs(r-age*.54)*95)*exp(-max(0,age)*2.1)*step(0,age);
                float gather=smoothstep(1.7,3.58,t);
                col+=green*(lit*.29*exp(-r*3)+ring*1.35);
                col+=amber*((gather*.26+warm*.8)*exp(-r*10)+rays*(warm*.34+flare*2));
                col+=float3(1,.88,.51)*flare*exp(-r*8)*2.1;
                return half4(col,1);
            }
            ENDHLSL
        }
    }
}
