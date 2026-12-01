Shader "TECHIN/Winter Twilight"
{
    SubShader {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Pass {
            Cull Off ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct F { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
            F vert(appdata_base v) { F o; o.pos=UnityObjectToClipPos(v.vertex); o.ray=v.vertex.xyz; return o; }
            float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
            float noise(float2 p){
                float2 i=floor(p),f=frac(p); f=f*f*(3-2*f);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
            }
            fixed4 frag(F i):SV_Target {
                float3 d=normalize(i.ray);
                float h=saturate(d.y);
                float3 sky=lerp(float3(.29,.34,.46),float3(.025,.055,.15),smoothstep(0,.84,h));
                float glow=pow(saturate(dot(d,normalize(float3(-.8,.07,.45)))),5);
                sky+=float3(.29,.105,.05)*glow*exp(-h*4);
                float2 uv=d.xz/(max(d.y,.02)+.13);
                float clouds=noise(uv*1.6)*.52+noise(uv*3.4)*.3+noise(uv*8)*.18;
                sky=lerp(sky,float3(.34,.34,.43),smoothstep(.50,.73,clouds)*.52*smoothstep(0,.13,h));
                float2 stars=float2(atan2(d.z,d.x)*70,asin(clamp(d.y,-1,1))*70);
                float star=smoothstep(.15,.025,length(frac(stars)-.5))*step(.95,hash(floor(stars)));
                sky+=star*smoothstep(.04,.5,h)*.6;
                float md=length(d-normalize(float3(-.35,.32,.88)));
                sky+=float3(.88,.81,.65)*(1-smoothstep(.026,.029,md)) + float3(.19,.16,.12)*exp(-md*18);
                #ifndef UNITY_COLORSPACE_GAMMA
                sky=GammaToLinearSpace(sky);
                #endif
                return float4(sky,1);
            }
            ENDCG
        }
    }
}
