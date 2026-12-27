using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

// Add modelling to the existing painted meshes without changing the material slots,
// instances, interaction pivots, prefab overrides or physics hierarchy.
internal sealed partial class WinterFinish
{
    [MenuItem("TECHIN/Art/Finish landmarks and crossings")]
    static void Landmarks()
    {
        var work=new WinterFinish();
        work.Apply("Toon/Bell key 0",480,()=>work.Key(0));
        work.Apply("Toon/Bell key 1",504,()=>work.Key(1));
        work.Apply("Toon/Bell key 2",528,()=>work.Key(2));
        work.Apply("Toon/Lock diamond",24,work.Gem);
        work.Apply("Toon/Star lock",1464,work.Gate);
        work.Apply("World/Atlas/Portcullis",342,work.Hatch);
        work.Apply("Storybook/Wayfarer lantern",636,work.Lamp);
        work.Apply("Storybook/Split rail",252,work.Fence);
        work.Apply("World/Atlas/Pilgrim bell",4476,work.Bell);
        work.Apply("World/Atlas/Solstice arch",504,work.Arch);
        work.Apply("World/Atlas/Trail vane",1524,work.Vane);
        work.Apply("World/Atlas/Larch suspension",1728,()=>work.Bridge(false));
        work.Apply("World/Atlas/Ice balustrade",1224,()=>work.Bridge(true));
        work.Apply("World/Splintered icicle",84,work.Icicle);
        work.Apply("World/Atlas/Clockwork",2288,work.Clock);
        work.Apply("World/Atlas/Solstice moon",8074,()=>work.Dial(false));
        work.Apply("World/Atlas/Solstice sun",8468,()=>work.Dial(true));
        work.Apply("World/Atlas/Meridian court",2898,work.Court);
        work.Apply("World/Atlas/Brass gnomon",247,work.Pointer);
        work.Apply("World/Atlas/Meridian pillars",1134,work.Pillars);
        work.Apply("World/Atlas/Sledge road",3481,work.Passage);
        work.Apply("World/Atlas/Chimneys",576,work.Forge);
        AssetDatabase.SaveAssets();
    }

    void Key(int region)
    {
        var p=P(0,.204f,0);
        // Each bow repeats its landscape's insignia on both sides.
        foreach(int s in Both)
        {
            var a=p+s*Z*.062f;
            if(region==0)
            {
                for(int j=0;j<3;j++)
                {
                    var v=a+Y*(.089f-j*.065f);
                    Line(1,.012f,White,v-X*(.046f+j*.018f)-Y*.051f,v,v+X*(.046f+j*.018f)-Y*.051f);
                }
                Bar(1,a-Y*.113f,a+Y*.116f,.012f,.011f);
            }
            else if(region==1) Frost(1,a,.121f);
            else
            {
                Hoop(1,a,X*.081f,Y*.081f,.012f,White,12);
                Line(1,.012f,White,a+Y*.062f,a,a+X*.043f);
            }
        }
        for(int i=0;i<region+1;i++) Bar(0,Y*(-.109f-i*.058f),Y*(-.139f-i*.058f),.071f,.072f);
    }

    void Gem()
    {
        foreach(int s in Both)
        {
            var p=Z*s*.067f;
            Star(0,p,X*.136f,Y*s*.16f,4,0x854d4d);
            Jewel(0,p,.042f,Cream);
        }
    }

    void Gate()
    {
        foreach(int s in Both)
        {
            float x=2.23f*s;
            Box(1,P(x,1.71f,.27f),P(.19f,3.35f,.131f));
            for(int j=0;j<6;j++) Jewel(2,P(x,.344f+j*.51f,.342f),.059f);
            Line(2,.032f,White,P(x,.42f,.344f),P(1.37f*s,1.15f,.344f),P(x,1.87f,.344f));
            Line(2,.031f,White,P(x,1.88f,.344f),P(1.34f*s,2.64f,.344f),P(1.88f*s,3.21f,.344f));
        }
        Star(2,P(0,3.115f,.37f),X*.283f,Y*.313f,8);
        Hoop(2,P(0,3.115f,.361f),X*.234f,Y*.234f,.017f);
    }

    void Hatch()
    {
        foreach(int s in Both)
        {
            Line(0,.08f,White,P(-2.2f,.37f,.23f*s),P(0,1.36f,.23f*s),P(2.2f,.37f,.23f*s));
            for(int j=-4;j<=4;j++)
                foreach(float h in new[]{.604f,2.19f}) Puff(0,P(j*.54f,h,.264f*s),.052f,.05f,.029f,Ice,6);
        }
        for(int j=-4;j<=4;j++) Puff(2,P(.54f*j,3.068f,0),.362f,.119f+.046f*Cos(j*5),.276f);
    }

    void Lamp()
    {
        for(int i=0;i<4;i++)
        {
            var d=P(Cos(i*PI/2),0,Sin(i*PI/2));
            var mid=P(.5f,1.822f,0)+d*.154f;
            var side=P(-d.z,0,d.x)*.074f;
            var up=Y*.176f+d*.045f;
            Line(2,.009f,White,mid+up,mid+side,mid-up,mid-side,mid+up);
        }
        Hoop(2,P(.5f,2.319f,0),X*.077f,Y*.091f,.016f);
        Bar(1,P(-.14f,2.48f,0),P(.598f,2.637f,0),.079f,.061f,White);
        for(int j=0;j<3;j++)
            Bar(2,P(-.036f,.623f+j*.076f,0),P(-.036f,.655f+j*.076f,0),.144f,.137f);
    }

    void Fence()
    {
        foreach(int s in Both)
        {
            float x=s+.061f;
            Puff(1,P(x,1.259f,0),.174f,.097f,.158f);
            Puff(1,P(s,.012f,0),.317f,.164f,.217f);
            foreach(float y in new[]{.42f,.94f})
                foreach(int dir in Both)
                    Bar(2,P(x-.094f,y+.08f*dir,-.105f),P(x+.085f,y-.08f*dir,-.105f),.021f,.02f,0xf1ba75);
        }
        for(int i=-2;i<=2;i++)
            Puff(1,P(i*.36f,1.034f+i*.014f,0),.248f,.114f+.035f*Cos(i*3),.113f);
    }

    void Bell()
    {
        // Pierced lower fillet and wax drops hanging from the two eaves.
        for(int j=0;j<16;j++)
        {
            float a=(j+.5f)*PI/8;
            var d=P(Cos(a),0,Sin(a));
            Puff(j%4==0?6:3,d*.551f+Y*1.253f,.034f,.036f,.034f,White,6);
        }
        foreach(int s in Both)
        {
            Bar(1,P(1.209f*s,2.691f,-.41f),P(1.209f*s,2.36f,-.41f),.027f,.021f);
            Jewel(6,P(1.209f*s,2.301f,-.41f),.067f);
            for(int i=0;i<3;i++) Puff(2,P(1.196f*s,2.781f+i*.041f,-.31f+i*.24f),.124f,.094f,.17f);
        }
    }

    void Arch()
    {
        foreach(int s in Both)
        {
            var p=X*2*s;
            Bar(0,p,p+Y*.41f,.574f,.53f,0x9693c3,8);
            Bar(1,p+Y*.34f,p+Y*.42f,.546f,.534f,White,8);
            Bar(0,p+Y*3.13f,p+Y*3.384f,.418f,.494f,Ice,8);
            Puff(2,p+Y*3.534f,.543f,.199f,.488f);
            foreach(int k in Both)
            {
                Line(1,.024f,White,p+P(0,.59f,k*.453f),p+P(0,2.797f,k*.366f));
                for(int j=0;j<3;j++)
                    Star(1,p+P(0,1.07f+.57f*j,k*(.451f-.021f*j)),X*.155f,Y*(.235f*k));
                Bar(1,p+P(0,3.414f,k*.354f),P(0,4.355f,k*.336f),.043f,.037f);
            }
        }
    }

    void Vane()
    {
        for(int i=0;i<5;i++)
        {
            float u=i*.175f;
            Puff(3,P(u,2.011f+u*.046f,0),.135f,.056f,.092f);
        }
        foreach(int s in Both)
        {
            Bar(1,P(.73f*s,1.643f+.25f*s,0),P(.73f*s,1.341f+.25f*s,0),.019f,.016f);
            Jewel(4,P(.73f*s,1.322f+.25f*s,0),.043f);
        }
        Puff(3,P(0,.033f,0),.28f,.163f,.284f);
    }

    void Bridge(bool frozen)
    {
        float half=Sqrt(73), span=half/4;
        foreach(int s in Both)
        for(int j=0;j<8;j++)
        {
            Vector3 p=P(s*(frozen?1.392f:1.872f),0,(3*j-11.5f)*half/12);
            if(frozen)
            {
                Puff(0,p+Y*1.02f,.156f,.124f,.174f);
                Line(1,.039f,Ice,p+Y*.871f,p+Y*.416f+Z*span*.5f,p+Y*.871f+Z*span);
                for(int k=1;k<=4;k++)
                {
                    var tip=p+Y*.99f+Z*span*k/5;
                    Bar(1,tip,tip-Y*(.174f+.149f*Abs(Cos(k*2+j))),.063f,.003f);
                }
            }
            else
            {
                for(int k=0;k<4;k++)
                {
                    Vector3 Cable(float u)=>p+Y*(.87f-.876f*u*(1-u))+Z*u*span;
                    Bar(0,Cable(.25f*k),Cable(.25f*(k+1)),.039f,.037f);
                    if(k>0) Bar(1,Cable(.25f*k),p+Z*(.25f*k*span),.018f,.018f);
                }
                for(int k=0;k<3;k++) Bar(1,p+Y*(.826f+k*.055f),p+Y*(.86f+k*.055f),.126f,.126f);
            }
        }
    }

    void Icicle()
    {
        for(int j=0;j<6;j++)
        {
            var d=P(Cos(j*PI/3),0,Sin(j*PI/3));
            Bar(0,d*.219f-Y*.028f,d*.237f-Y*(.28f+.24f*Abs(Cos(j*3.62f))),.079f,.003f,j%2==0?White:Ice,5);
            Bar(0,d*.235f-Y*.101f,d*.063f-Y*.749f,.017f,.004f,White,4);
        }
    }

    void Clock()
    {
        foreach(int s in Both)
        {
            var p=P(s*.474f,.073f,0);
            Bar(1,p,p+Y*.133f,.177f,.138f,White,8);
            Line(1,.027f,White,p+Y*.12f,p+Y*.387f,P(.39f*s,1.063f,0));
            Puff(1,P(.468f*s,.669f,-.163f),.063f,.066f,.032f);
            Bar(3,P(.32f*s,.586f,0),P(.494f*s,.821f,0),.067f,.058f);
            Star(4,P(.468f*s,.669f,-.198f),X*.044f,-Y*.049f);
        }
    }

    void Dial(bool sun)
    {
        // Sun rays and lunar phases are confined to the fixed base. The pointer still turns.
        for(int i=0;i<12;i++)
        {
            float a=PI*(i+.5f)/6;
            var d=P(Cos(a),0,Sin(a));
            var p=d*1.168f+Y*.065f;
            if(sun)
                Star(1,p,P(-d.z,0,d.x)*.081f,d*.137f,4);
            else
            {
                // Divide one inlaid disc along the lunar terminator. Both colours
                // meet on a shared edge with no overlapping faces or hidden undersides.
                var tangent=P(-d.z,0,d.x);
                p+=Y*.016f;
                foreach(int s in Both)
                {
                    Vector3 Phase(int k,float side)
                    {
                        float t=PI*k/8;
                        return p+.085f*(d*Cos(t)+tangent*(k==0 || k==8?0:Sin(t)*side));
                    }
                    var dye=C(s>0?Cream:Ink);
                    var slot=markers[s>0?1:0];
                    float phase=Cos(a);
                    art.Face(slot,Y,dye,Phase(0,s),Phase(1,s),Phase(1,phase));
                    for(int j=1;j<7;j++)
                        art.Face(slot,Y,dye,Phase(j,s),Phase(j+1,s),Phase(j+1,phase),Phase(j,phase));
                    art.Face(slot,Y,dye,Phase(7,s),Phase(8,s),Phase(7,phase));
                }
            }
        }
        foreach(int s in Both)
            Jewel(3,P(.971f*s,1.706f,0),.054f,sun?Cream:Ice);
    }
    void Pointer()
    {
        for(int i=1;i<=5;i++)
        {
            var p=Vector3.Lerp(P(0,.012f,-.34f),P(0,.84f,0),i/6f);
            Bar(i==3?2:0,p-X*.041f,p+X*.041f,.018f,.018f);
        }
    }
    void Court()
    {
        // Small brass meridian set into the pavement between the two pedestals.
        for(int i=-5;i<=5;i++)
        {
            var mid=P(i*.21f,.064f,0);
            float length=i==0?.351f:i%2==0?.163f:.092f;
            Box(1,mid,P(.024f,.028f,length*2));
        }
        Star(3,P(0,.086f,0),X*.236f,-Z*.296f,8);
    }

    void Pillars()
    {
        for(int i=0;i<11;i++)
        {
            if(i==3 || i==9) continue;
            float a=i*PI/6,h=1.85f+.93f*Cos(i*17);
            var p=P(6*Cos(a),11,170+4*Sin(a));
            Bar(0,p,p+Y*.31f,.646f,.584f,Ice,7);
            Bar(1,p+Y*.281f,p+Y*.35f,.594f,.593f,White,7);
            Puff(2,p+Y*(h+.164f),.514f,.12f,.498f);
            var d=P(-Cos(a),0,-Sin(a));
            Star(1,p+d*.504f+Y*(h*.51f),P(d.z,0,-d.x)*.128f,Y*.176f,i%2==0?4:6);
        }
    }

    void Passage()
    {
        foreach(int side in Both)
        for(int i=-1;i<=1;i++)
        {
            var p=P(i*4,3.719f,72+side*2.837f);
            Bar(3,p+Z*side*.03f,p+Z*side*.119f,.195f,.147f,White,8);
            Bar(0,p+Z*side*.119f,p+Z*side*.127f,.103f,.114f,White,8);
            Star(4,p+Z*side*.132f,X*.079f,Y*side*.088f);
            Puff(5,p+Y*.291f,.392f,.138f,.246f);
        }
    }
    void Forge()
    {
        for(int j=0;j<3;j++)
        {
            var p=P(35+2*j,0,74);
            var top=p+Y*(6+j);
            Bar(0,top,top+Y*.294f,.397f,.392f,White,8);
            Bar(0,top+Y*.287f,top+Y*.301f,.318f,.318f,Ink,8);
            for(int i=0;i<7+j;i++)
            {
                var joint=p+Y*(.37f+i*.65f);
                float r=.655f-.21f*(.37f+i*.65f)/(6+j);
                Bar(0,joint,joint+Y*.044f,r,r,0x9485af,8);
            }
            foreach(int s in Both)
                Puff(2,top+P(.345f*s,.294f,0),.156f,.094f,.269f);
        }
    }
}
