using System;
using UnityEngine;
using static UnityEngine.Mathf;

// Only the PCM callback touches these fields. No scene access or allocations on the audio thread.
public sealed class ValleyWind
{
    const int Rate=22050;
    uint state=0x5C16C1EF;
    float bass,rumble,left,right,sweep=.22f,target=.22f,drift,pan,panTarget;
    int frames;
    float Noise()
    {
        state^=state<<13; state^=state>>17; state^=state<<5;
        return (state>>8)*(1f/8388608f)-1;
    }

    public void Read(float[] stereo)
    {
        for(int i=0;i<stereo.Length-1;i+=2)
        {
            if(--frames<=0)
            {
                float v=.5f+.5f*Noise();
                target=.1f+.82f*v*v;
                panTarget=Noise()*.45f;
                frames=(int)(Rate*(3.45f+2.55f*Noise()));
            }
            sweep+=(target-sweep)*.000067f;
            pan+=(panTarget-pan)*.000045f;
            float w=Noise();
            bass+=(w-bass)*(.023f+sweep*.035f);
            rumble+=(bass-rumble)*.008f;
            drift+=(Noise()-drift)*.00036f;
            left+=(Noise()-left)*.24f;
            right+=(Noise()-right)*.24f;
            float floor=(bass-rumble)*(.24f+.51f*sweep+drift);
            float air=.078f*sweep*sweep;
            stereo[i]=(floor+left*air)*(1-pan);
            stereo[i+1]=(floor+right*air)*(1+pan);
        }
    }
}

public enum Tread { Snow, Ice, Wood, Stone }

public static class WinterFoley
{
    public const int Rate=22050, Variants=6;
    public static Tread Underfoot(Vector3 p,bool inside)
    {
        if(inside) return Tread.Wood;
        if(p.z>=178) return Tread.Stone;
        if(p.z>=112 && p.z<=128) return p.x<0 ? Tread.Wood:Tread.Ice;
        if(Abs(p.x)<=5 && Abs(p.z-72)<2.5f) return Tread.Stone;
        float u=(p.x+28)/15f, v=(p.z-80)/14f;
        return u*u+v*v<1 ? Tread.Ice:Tread.Snow;
    }

    public static float[] Step(Tread type,int take)
    {
        var random=new System.Random(9701+(int)type*277+take*37);
        float RandomValue()=>(float)random.NextDouble();
        float duration=.22f+.055f*RandomValue();
        var result=new float[(int)(Rate*duration)];
        float baseHz=73+28*RandomValue(), scuff=.049f+.055f*RandomValue();
        float soft=0,grain=0,last=0;
        for(int i=0;i<result.Length;i++)
        {
            float t=i/(float)Rate, a=t*PI*2;
            float noise=RandomValue()*2-1;
            soft+=.095f*(noise-soft);
            grain=.92f*grain+(RandomValue()>.993f ? RandomValue():0);
            float thud=Sin(a*baseHz)*Exp(-34*t);
            float attack=Exp(-55*t), scrape=Exp(-39*Abs(t-scuff));
            float sound=type switch
            {
                Tread.Ice=>.24f*thud+.35f*(noise-last)*attack+.16f*Sin(a*(742+23*take))*Exp(-30*t)+.18f*noise*scrape,
                Tread.Wood=>.37f*thud+.27f*Sin(a*baseHz*1.82f)*Exp(-23*t)+.17f*(noise+soft)*attack+.26f*soft*scrape,
                Tread.Stone=>.35f*thud+.27f*Sin(a*baseHz*3.21f)*Exp(-47*t)+.42f*noise*attack+.21f*soft*scrape,
                _=>.17f*thud+(soft+(.11f+.45f*grain)*noise)*(.71f*Exp(-14*t)+.7f*scrape)
            };
            result[i]=Clamp(sound,-.95f,.95f)*Min(1,t*245)*Min(1,(duration-t)*68);
            last=noise;
        }
        return result;
    }

    public static float[] Bell(float hz)
    {
        var samples=new float[Rate*2];
        for(int i=0;i<samples.Length;i++)
        {
            float t=i/(float)Rate, a=2*PI*hz*t;
            samples[i]=.16f*Min(1,t*85)*Exp(-3.2f*t)*(Sin(a)+.32f*Sin(a*2.008f)+.12f*Sin(a*4.12f));
        }
        return samples;
    }
}
