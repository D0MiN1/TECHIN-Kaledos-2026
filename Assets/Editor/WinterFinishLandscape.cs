using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

internal sealed partial class WinterFinish
{
    [MenuItem("TECHIN/Art/Finish alpine terrain and caves")]
    static void Landscape()
    {
        var work=new WinterFinish();
        work.Apply("World/Atlas/01 Starlight Square shelf 1",1776,()=>work.Powder(18,21,.14f,0xe5edff));
        work.Apply("World/Atlas/01 Starlight Square shelf 2",30192,work.Bedrock);
        work.Apply("World/Atlas/01 Starlight Square shelf 99",1776,()=>work.Powder(72,29,-.22f,0xdbe8ff));
        work.Apply("World/Atlas/02 Frostwood shelf 1",2072,()=>work.Powder(39,42,.35f,0xd0e1fc));
        work.Apply("World/Atlas/03 Mirror Lake shelf 1",1064,()=>work.Powder(81,26,-.46f,0xbce8fa));
        work.Apply("World/Atlas/04 Clockmakers Court shelf 1",1064,()=>work.Powder(87,23,.06f,0xe6dcf8));
        work.Apply("World/Atlas/05 Shattered Pass shelf 1",592,()=>work.Powder(107,16,.21f,0xc0d9fc));
        work.Apply("World/Atlas/05 Shattered Pass shelf 2",888,()=>work.Powder(136,25,.32f,0xc3d0f9));
        work.Apply("World/Atlas/05 Shattered Pass shelf 318",48,work.Deck);
        work.Apply("World/Atlas/05 Shattered Pass shelf 408",24,work.Spine);
        work.Apply("World/Atlas/06 Observatory shelf 1",740,()=>work.Powder(150,22,-.14f,0xc5cfff));
        work.Apply("World/Atlas/06 Observatory shelf 2",1184,()=>work.Powder(167,27,-.32f,0xe0e4fc));
        work.Apply("World/Atlas/07 Hollow Aurora shelf 1",2664,work.Faults);
        work.Apply("World/Atlas/Aurora vault",9180,work.Vault);
        FinishRift();
        work.Apply("World/Atlas/East skyline",4326,()=>work.Peaks(1));
        work.Apply("World/Atlas/Geode fan",690,work.Geode);
        work.Apply("World/Atlas/Hairline fractures",105,work.Fractures);
        work.Apply("World/Atlas/Shattered mirror",240,work.Mirror);
        work.Apply("World/Atlas/West skyline",4368,()=>work.Peaks(-1));
        AssetDatabase.SaveAssets();
    }

    // Shallow, swept ridges in the same submesh as the ground, below the path paint.
    void Powder(int seed,int count,float slope,int shadow)
    {
        var d=P(Cos(slope),0,Sin(slope));
        var across=Vector3.Cross(d,Y);
        for(int i=0;i<count;i++)
        {
            float t=seed+i*3.47f;
            float x=(Repeat(i*.618034f+.71f,1)*2-1)*(bounds.extents.x-4);
            var p=P(x,.001f,Sin(t*2.83f)*(bounds.extents.z-1.6f));
            float l=1.63f+.91f*Cos(t);
            float w=.14f+.065f*Sin(t*2);
            var n=d*l;
            var v=across*w;
            var bow=p+v*1.72f+Y*.006f;
            var mid=p+v*.45f+Y*.002f;
            art.Face(markers[0],Y,C(shadow),p-n,bow,mid);
            art.Face(markers[0],Y,C(shadow),mid,bow,p+n);
            art.Face(markers[0],Y,Color.white,p-n,p+v*2.8f,bow);
            art.Face(markers[0],Y,Color.white,bow,p+v*2.8f,p+n);
            art.Face(markers[0],Y,C(shadow),p+n*.42f+v*3.8f,p+v*4.3f+Y*.003f,p-n*.56f+v*3.6f);
        }
    }

    void Bedrock()
    {
        // The low foundation is at -22 m. Only the gully beneath the bridges is exposed.
        for(int i=0;i<32;i++)
        {
            float t=i*1.37f;
            var p=P(-39+i*2.48f,0,20+Sin(i*3.1f)*3.2f);
            var top=p+P(Sin(t),13.3f+3.46f*Cos(t),.4f);
            Bar(0,p,top,2.1f,.89f,0x59699f,5);
            Bar(0,top-.24f*Y,top+Y*(.86f+.33f*Sin(t)),.97f,.1f,0x859ac6,5);
        }
    }

    void Deck()
    {
        foreach(int s in Both)
        for(int row=0;row<24;row++)
        {
            var p=P(1.51f*s,.0455f,(row-11.5f)*Sqrt(73)/12);
            art.Face(markers[0],Y,C(0x51384b),StorybookMesh.Ring(p,.062f,.062f,7));
            art.Face(markers[0],Y,C(0xd9bfa9),StorybookMesh.Ring(p+.0025f*Y,.037f,.037f,6));
            var crack=p+Z*(.17f*s);
            art.Face(markers[0],Y,C(0x965857),crack+.16f*s*X,crack-.36f*s*X,crack+.06f*Z);
        }
    }

    void Spine()
    {
        for(int i=0;i<14;i++)
        {
            float z=(i-6.5f)*1.15f;
            var p=P(1.425f,.01f,z);
            var elbow=p-P(.37f,0,.24f);
            var tip=p-P(.84f+.42f*Cos(i*7),0,-.27f);
            art.Face(markers[0],Y,C(0x8ab4ea),p,elbow,elbow+Z*.13f);
            art.Face(markers[0],Y,C(0xa6e6ff),tip,elbow,elbow+Z*.13f);
            art.Face(markers[0],Y,Color.white,tip,elbow+Z*.13f,elbow+Z*.2f);
        }
    }

    void Faults()
    {
        // Tourmaline veins echo the crown in the last chamber, outside the walking lane.
        foreach(int s in Both)
        for(int i=0;i<18;i++)
        {
            float z=i*2.44f-21;
            var p=P(s*((z<-10?4.1f:9)+1.4f*Cos(i)),.006f,z);
            var q=p+P(s*(.55f+Sin(i)),0,1.42f);
            var tip=q+P(s*2.43f,0,.67f);
            art.Face(markers[0],Y,C(0x45b2a7),p,q,q+.13f*X);
            art.Face(markers[0],Y,C(0x50c9bb),q,q+.13f*X,tip);
            art.Face(markers[0],Y,C(0x7288cb),q+Z*.15f,q+Z*.33f,q+Z*.9f-X*s*.95f);
        }
    }

    void Vault()
    {
        foreach(int s in Both)
        for(int i=0;i<11;i++)
        {
            float z=182+i*4;
            float h=i<4?17:19;
            var peak=P(s*(i<4?3.9f:8.7f),h,z);
            var knee=peak+P(1.7f*s,-1.23f,.58f);
            var foot=knee+P(.82f*s,-1.8f,-.42f);
            Bar(0,peak,knee,1.36f,.81f,0x9ca5c6,7);
            Bar(0,knee,foot,.81f,.23f,0x8899cd);
            for(int j=0;j<4;j++)
            {
                var p=knee+P((j-2)*.24f*s,.04f,-.58f);
                Bar(1,p,p+P(-.13f*s,-.94f-.56f*Cos(i+j*8),0),.21f,.016f,0x9dedff,5);
            }
        }
    }

    internal static void FinishRift()
    {
        var work=new WinterFinish();
        const string path="World/Atlas/Basalt rift";
        work.Apply(path,432,work.Rift);
        AssetDatabase.SaveAssetIfDirty(AssetDatabase.LoadAssetAtPath<Mesh>("Assets/"+path+".asset"));
    }

    void Rift()
    {
        // Irregular flutes merge into the bank above and reach below the frozen river.
        foreach(int s in Both)
        for(int i=-13;i<14;i++)
        {
            float x=i*3.72f+.42f*Sin(i*3.15f+s);
            float lip=s<0?0:6;
            var p=P(x,lip-.42f,120+s*7.98f);
            var basePoint=P(x+.46f*Cos(i*2),-10.65f,120+s*(6.08f+.53f*Sin(i*1.52f)));
            Bar(0,p,basePoint,.76f,1.53f+.3f*Cos(i*4),0x8194ce,7);
            for(int j=0;j<3;j++)
            {
                var tip=p+P(.28f*j-.27f,.03f,-s*(.51f-.09f*j));
                Bar(1,tip,tip+P(-.06f,-1.8f-.83f*Sin(i+j*4),-.49f*s),.206f,.015f,Ice,5);
            }
        }
    }

    void Geode()
    {
        for(int i=0;i<23;i++)
        {
            float a=PI*i/22;
            var p=P(8*Cos(a),11,216+4*Sin(a));
            float h=1.2f+.8f*Sin(i*13)+2.2f*Sin(a);
            var d=P(.69f*Cos(a),h,.3f);
            var side=P(-Sin(a),0,Cos(a));
            foreach(int s in Both)
            {
                var q=p+side*.31f*s;
                var top=q+d*(.34f+.12f*s)+side*.38f*s-Z*.28f;
                Bar(1,q,top,.24f,.117f,0x84e8ec,5);
                Bar(i%3==0?0:1,top-Y*.025f,top+d.normalized*.32f,.127f,.006f,0xbceeff,5);
            }
            if(i%3==0) Jewel(0,p+d*.69f-Z*.144f,.087f);
        }
    }

    void Fractures()
    {
        for(int i=0;i<28;i+=4)
        {
            float a=PI*i/14;
            Vector3 Fork(float turn,float r)=>P(5.7f*r*Cos(a+turn),.046f,5.45f*r*Sin(a+turn));
            var q=Fork(.16f,.66f);
            var tip=Fork(.03f,.52f);
            var edge=q+.044f*P(Cos(a),0,Sin(a));
            art.Face(markers[1],Y,C(0x80a7e6),q,edge,tip);
            art.Face(markers[0],Y,Color.white,q,edge,Fork(.37f,.62f));
            art.Face(markers[0],Y,C(0xcbeaff),tip,tip+.025f*X,Fork(.12f,.33f));
        }
    }

    void Mirror()
    {
        for(int i=0;i<48;i++)
        {
            float a=i*PI/24;
            Vector3 Shore(float turn,float r)=>P(15*Cos(a+turn)*r,.028f,14*Sin(a+turn)*r);
            float far=1+.045f*Sin(7*a);
            var p=Shore(0,far*.98f);
            var q=Shore(.108f,far*.96f);
            var tip=Shore(.031f,.84f+.058f*Sin(i*13));
            art.Face(markers[1],Y,C(0xc8ddf5),p,q,tip);
            art.PaintLast(Color.white,C(0xcddfff),C(0x90b9e8));
            art.Face(markers[0],Y,C(0x9ddefb),tip,q,Shore(.124f,.79f));
            if(i%4==0)
            {
                var d=Shore(-.018f,.67f);
                art.Face(markers[1],Y,Color.white,tip,tip+.11f*X,d);
            }
        }
    }

    void Peaks(int s)
    {
        // Pick actual ridge vertices. Vary the angle of the stone buttress with the range.
        Vector3 last=new(0,0,-500);
        foreach(var p in source)
        {
            if(p.y<18 || Abs(p.x)<74 || (p-last).sqrMagnitude<190) continue;
            last=p;
            var edge=p+P(-s*1.93f,-3.52f,.74f);
            var peak=p+P(s*.52f,1.72f+1.23f*Sin(p.z),.11f);
            var lip=p+P(-s*1.1f,-.45f,-.7f);
            var basePoint=edge+P(-s*1.35f,-6.8f,-1.7f);
            Bar(0,basePoint,edge,3.54f,2.26f,0xa6b8db,5);
            Bar(1,edge,peak,2.33f,.081f,s>0?0xffefec:0xe4eeff,5);
            art.Face(markers[1],X*-s,C(0xcad4fb),lip,edge+Z*2,basePoint+X*(-s*2));
        }
    }
}
