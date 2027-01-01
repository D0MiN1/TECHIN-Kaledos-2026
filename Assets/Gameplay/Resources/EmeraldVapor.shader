Shader "TECHIN/Emerald Vapor"
{
    Properties { [NoScaleOffset] _Grain ("Tileable volume", 3D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" "RenderType"="Transparent" }
        Pass
        {
            // Trace back faces so a camera inside the cloud still sees the haze.
            // Stop the ray at opaque geometry, including the traveller and floor.
            Cull Front
            ZTest Always
            ZWrite Off
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            TEXTURE3D(_Grain);
            SAMPLER(sampler_Grain);
            struct Varyings { float4 position : SV_POSITION; float3 local : TEXCOORD0; };
            Varyings Vert(float3 vertex : POSITION)
            {
                Varyings o;
                o.position=TransformObjectToHClip(vertex);
                o.local=vertex;
                return o;
            }

            half Noise(float3 uv)
            {
                return SAMPLE_TEXTURE3D_LOD(_Grain,sampler_Grain,uv/32,0).r;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv=GetNormalizedScreenSpaceUV(i.position);
                float depth=SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                    depth=lerp(UNITY_NEAR_CLIP_VALUE,1,depth);
                #endif
                float3 scene=TransformWorldToObject(ComputeWorldSpacePosition(uv,depth,UNITY_MATRIX_I_VP));
                float3 eye=TransformWorldToObject(GetCameraPositionWS());
                float3 ray=normalize(i.local-eye);
                float3 nearFace=(-sign(ray)*.5-eye)*sign(ray)/max(abs(ray),1e-6);
                float first=max(0,max(nearFace.x,max(nearFace.y,nearFace.z)));
                float last=dot(ray,i.local-eye);
                if(depth!=UNITY_RAW_FAR_CLIP_VALUE) last=min(last,dot(scene-eye,ray));
                clip(last-first);
                const int slices=10;
                float stepSize=(last-first)/slices;
                float3 p=eye+ray*(first+.5*stepSize);
                float t=_Time.y;
                float2 flow=float2(.21,-.14)*t;
                half4 result=0;
                // The bright edge at unit radius is the actual send-back boundary.
                // Two drifting frequencies curl the cooler core into hot green wisps.
                [loop]
                for(int j=0;j<slices;j++,p+=ray*stepSize)
                {
                    float3 q=float3(p.x*2.28,p.y+.5,p.z*2.28);
                    float r=length(q.xz);
                    float3 wake=float3(q.x*1.88+flow.x,q.y*3.2-t*.82,q.z*1.88+flow.y);
                    half billow=Noise(wake+float3(-q.z,0,q.x)*q.y*1.5);
                    half curl=Noise(wake*2.17+float3(q.z,1,-q.x)*(billow*1.55)+float3(-flow.x,t*.49,flow.y));
                    half detail=Noise(wake*4.76+float3(curl,t*.51+billow,-billow*2));
                    half eddy=.59*billow+.29*curl+.12*detail;
                    half ceiling=.2+.87*eddy-.37*r*r;
                    half body=1-smoothstep(ceiling-.13,ceiling+.075,q.y);
                    half shore=1-smoothstep(.78,1.08,r+.11*(.5-eddy)+.19*q.y);
                    half haze=body*shore*(.26+smoothstep(.26,.65,eddy));
                    half lace=1-smoothstep(.012,.065,abs(q.y-ceiling+.08));
                    half folds=smoothstep(.47,.55,eddy+.15*q.y);
                    half3 hue=lerp(half3(.001,.043,.066),half3(.006,.30,.103),folds);
                    hue=lerp(hue,half3(.19,.93,.185),saturate(lace*.93+smoothstep(.62,.67,eddy)*.76));
                    half opacity=saturate(stepSize*haze*7.8);
                    result+=(1-result.a)*half4(hue,1)*opacity;
                }
                // Trace the ground ripple directly to avoid sliced bands at grazing angles.
                float floorHit=(-.475-eye.y)/min(ray.y,-.00001);
                if(floorHit>first && floorHit<last)
                {
                    float2 at=(eye+ray*floorHit).xz*2.28;
                    float r=length(at);
                    half wisp=Noise(float3(at*4+flow,t*.61));
                    float gap=abs(r-.99+.022*(wisp-.5));
                    half edge=(1-smoothstep(.003,.018,gap))*(.26+.54*wisp);
                    half fringe=(1-smoothstep(0,.15,gap))*(.21+.53*wisp);
                    half3 glow=half3(.46,1,.2)*edge+half3(.05,.52,.18)*fringe;
                    result.rgb+=glow*(1-result.a);
                    result.a+=(1-result.a)*saturate(edge+fringe);
                }
                return result;
            }
            ENDHLSL
        }
    }
}
