using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

internal sealed partial class WinterFinish
{
    [MenuItem("TECHIN/Art/Finish Frostwood and hedges")]
    static void Forest()
    {
        var work=new WinterFinish();
        work.Apply("Storybook/Rose hip spray",504,work.Rose);
        work.Apply("World/Atlas/Candle reed",231,work.Reed);
        work.Apply("Storybook/Wind pillow",37,work.Drift);
        work.Apply("World/Atlas/Frostwood bower",1476,work.Bower);
        work.Apply("World/Atlas/Twined branches",2930,work.Branches);
        work.Apply("World/Atlas/Frostwood fox trail",1304,work.Pawprints);
        work.Apply("World/Atlas/The old fox tree",2490,work.FoxTree);
        work.Apply("World/Atlas/Frostwood moraine",5605,work.Moraine,reshape:true);
        work.Apply("World/Atlas/02 Frostwood wash 191",448,()=>work.Trail(191));
        work.Apply("World/Atlas/02 Frostwood wash 384",448,()=>work.Trail(384));
        work.Apply("World/Atlas/02 Frostwood wash 388",592,()=>work.Trail(388));
        work.Apply("World/Atlas/02 Frostwood wash 389",320,()=>work.Trail(389));
        work.Apply("World/Atlas/02 Frostwood wash 390",1248,()=>work.Trail(390));
        work.Apply("World/Atlas/02 Frostwood wash 391",592,()=>work.Trail(391));
        work.Apply("World/Atlas/02 Frostwood wash 517",192,()=>work.Trail(517));
        work.Apply("World/Atlas/02 Frostwood wash 518",272,()=>work.Trail(518));
        AssetDatabase.SaveAssets();
    }

    // Tuck a pale calyx into the berry and curl the leaf towards its stem.
    void Rose()
    {
        for(int i=0;i<6;i++)
        {
            float a=i*2.39f, h=.53f+.18f*Cos(i*7.75f);
            var d=P(Cos(a),0,Sin(a));
            var side=P(-d.z,0,d.x);
            foreach(int s in Both)
            {
                var tip=d*(.34f+.09f*s)+side*(.064f*s)+Y*(h-.065f*s);
                var edge=side*s*.053f;
                art.Face(markers[0],Y,C(0xffcd86),tip+.052f*Y,tip-.041f*d+edge,
                    tip+Y*.093f,tip+.04f*d-edge);
                var leaf=tip+.124f*d-.083f*Y;
                art.Face(markers[0],Y,C(0xe4ac87),tip,tip+edge,leaf,tip-edge-.046f*Y);
            }
        }
    }

    void Reed()
    {
        for(int i=0;i<7;i++)
        {
            float a=i*2.39f, h=.37f+.16f*Cos(i*7);
            var d=P(Cos(a),0,Sin(a));
            var tip=d*(.44f-h*.34f)+Y*h;
            var side=P(-d.z,0,d.x)*.052f;
            for(int j=0;j<3;j++)
            {
                float t=2*PI*j/3;
                var point=tip+side*Cos(t)*1.33f+d*Sin(t)*.077f+Y*.04f;
                var wing=side*Sin(t)*.66f-d*Cos(t)*.031f;
                art.Face(markers[0],Y,C(0x99f6ca),tip-Y*.04f,tip+wing,point,tip-wing);
            }
        }
    }

    void Drift()
    {
        // Follow the existing snow lip so the leeward side reads as a folded cornice.
        for(int i=0;i<5;i++)
        {
            var a=source[i+18]; var b=source[i+19];
            var c=source[i+27]; var d=source[i+28];
            Vector3 Curl(Vector3 low,Vector3 high)=>Vector3.Lerp(low,high,.38f)+Y*.042f;
            art.Face(markers[0],Y,C(0xc5daf6),a,b,Curl(b,d),Curl(a,c));
            art.Face(markers[0],Y,Color.white,Curl(a,c),Curl(b,d),d,c);
        }
    }

    void Bower()
    {
        foreach(int s in Both)
        {
            var root=X*(2.08f*s);
            for(int i=0;i<3;i++)
            {
                var end=root+P(s*(.19f+.24f*i),0,.42f-.38f*i);
                Bar(0,root+Y*(1.15f-.17f*i),end,.21f,.057f,0xd39871);
                Puff(1,end+Y*.07f,.22f,.12f,.29f,White,6);
            }
            foreach(int z in Both)
            {
                var basePoint=root+Z*(.413f*z);
                for(int i=0;i<2;i++)
                {
                    var p=basePoint+Y*(.55f+1.17f*i);
                    Bar(2,p-Z*.155f*z,p,.058f,.044f);
                    Bar(2,p+Y*1.07f-Z*.155f*z,p+Y*1.07f,.058f,.044f);
                    Line(2,.024f,Cream,p,p-X*.19f*s+Y*.47f,p+Y*1.07f,p+X*.19f*s+Y*.47f,p);
                    Star(2,p+Y*.48f+Z*.057f*z,X*.12f,Y*.24f*z);
                }
            }
        }
        foreach(int z in Both)
        {
            var p=P(0,4.52f,.23f*z);
            Star(2,p,X*.52f,Y*.47f*z,8);
            Jewel(2,p+Z*.08f*z,.126f,Cream);
        }
    }

    void Branches()
    {
        // Bind the six living branches in pairs, keeping all ribbons on the sliding mesh.
        foreach(int s in Both)
        for(int row=0;row<3;row++)
        {
            float y=.25f+.97f*row+.352f+.22f*Sin(.8f*PI+row);
            var knot=P(1.122f*s,y,.152f*s);
            Hoop(3,knot,Y*.227f,Z*.2f,.029f,Cream,8);
            for(int j=0;j<3;j++)
            {
                var p=knot+P(s*.2f*j,.03f,.14f*s);
                Bar(2,p,p+P(s*.28f,.42f-j*.07f,.1f*s),.113f,.01f,0x80e4bb,5);
            }
            Jewel(4,knot+Z*.196f*s,.071f);
        }
    }

    void FoxTree()
    {
        for(int i=0;i<8;i++)
        {
            float a=i*PI/4;
            var d=P(Cos(a),0,Sin(a));
            var elbow=P(.1f,4.5f,.36f)+d*(1.15f+.32f*Sin(i*13))+Y*(.6f+.85f*Cos(i*7));
            var bead=elbow-Y*(1.17f+.45f*Sin(i));
            Bar(3,bead+Y*.044f,bead,.047f,.155f,Cream);
            Bar(3,bead-.224f*Y,bead-.184f*Y,.062f,.123f);
            Jewel(4,bead-.27f*Y,.049f);
            var root=d*1.12f+Y*.32f;
            Bar(0,root,root+d*.92f-Y*.33f+.28f*Vector3.Cross(d,Y),.145f,.034f,0xd5a38c);
            Puff(2,root-Y*.03f,.34f,.15f,.31f,White,6);
        }
        // A golden fox mask with leaf-shaped ears over the hollow.
        var face=P(-.43f,2.38f,.84f);
        foreach(int s in Both)
        {
            var ear=face+P(s*.41f,.42f,0);
            var cheek=face+X*.42f*s;
            art.Face(markers[3],Z,C(Cream),face-Y*.42f,cheek,ear,face);
            Line(3,.042f,Brass,face-Y*.42f,cheek,ear,face+Y*.08f);
            Bar(0,face+P(.09f*s,-.14f,.049f),face+P(.26f*s,-.015f,.046f),.034f,.048f,Ink);
        }
        Jewel(0,face-.36f*Y+.047f*Z,.055f,Ink);
    }

    void Moraine()
    {
        // Pull the rock skin back from both openings. Only the rendered bank moves.
        var points=source;
        foreach(var gate in new[]{new Vector3(-13,0,46.6f),new Vector3(-34,0,57.4f)})
        {
            // The authored rim crosses each post. Already fitted banks clear both uprights.
            if(!System.Array.Exists(points,p=>Abs(p.x-gate.x)<1.9f && Abs(p.z-gate.z)<1)) continue;
            for(int i=0;i<points.Length;i++)
            {
                var d=points[i]-gate;
                float gap=Abs(d.x);
                float blend=1-SmoothStep(0,1,(Abs(d.z)-1.04f)/1.57f);
                if(gap>3.32f || blend<=0) continue;
                float offset=(3.32f-gap)*.586f*blend;
                points[i].x+=Sign(d.x)*offset;
            }
        }

        // Deposit long and short blue-white teeth on the downhill edge of each fluted cap.
        for(int i=0;i+8<source.Length;i+=95)
        {
            int k=i;
            for(int j=i+1;j<Min(i+95,source.Length);j++)
                if(source[j].y>source[k].y) k=j;
            var center=source[k];
            Vector3 rim=center;
            for(int j=i;j<Min(i+95,source.Length);j++)
                if(source[j].y>center.y-.6f && source[j].z<rim.z) rim=source[j];
            if((rim-center).sqrMagnitude<.36f) continue;
            for(int j=-1;j<2;j++)
            {
                var p=rim+X*.122f*j+Z*.04f;
                Bar(1,p,p+P(.05f,-.5f-.25f*Cos(i+j),-.14f),.102f,.011f,Ice,5);
            }
        }
    }

    void Pawprints()
    {
        // A narrow scallop of displaced powder on the back of each seven-sided pad.
        int first=System.Array.FindIndex(source,p=>p.y>.051f);
        if(first<0) return;
        for(int i=first;i+24<source.Length;i+=25)
        {
            var p=Vector3.zero;
            for(int j=0;j<7;j++) p+=source[i+j]/7f;
            var toe=Vector3.zero;
            for(int j=13;j<19;j++) toe+=source[i+j]/6f;
            var d=(toe-p).normalized;
            var side=Vector3.Cross(Y,d);
            for(int j=0;j<3;j++)
            {
                Vector3 Edge(int k,float r)=>p+r*(side*Sin(k*.72f-1.08f)-d*Cos(k*.72f-1.08f));
                art.Face(markers[0],Y,C(0xd1e4ff),Edge(j,.078f),Edge(j+1,.078f),
                    Edge(j+1,.114f)-.01f*Y,Edge(j,.114f)-.01f*Y);
            }
        }
    }

    void Trail(int id)
    {
        // Follow the outer quads of the original spline. Ice stays below the crossing paths.
        bool brook=id==390;
        for(int i=0;i<source.Length;i+=16)
        {
            int row=i/16;
            if((row+id)%5==0) continue;
            foreach(int s in Both)
            {
                int j=s<0?i:i+12;
                var a=source[j+(s<0?0:1)]; var b=source[j+(s<0?3:2)];
                var width=source[j+(s<0?1:0)]-a;
                float curl=.5f+.5f*Sin(row*.56f+id+s);
                var lift=Y*(brook?.00175f:.008f+.018f*curl);
                var p=Vector3.Lerp(a,b,.54f)+width*(.13f+.27f*curl)+Y*.0004f;
                var tint=C(brook?0xd4faff:0xf8faff);
                var ridge=Vector3.Lerp(a,b,.55f)+lift;
                art.Face(markers[0],Y,tint,a,ridge,p);
                art.Face(markers[0],Y,tint,b,p,ridge);
                art.Face(markers[0],Y,C(brook?0x9bdcef:0xd9e8fc),a,ridge,b-width*.12f);
                art.Face(markers[0],Y,C(brook?0x9bdcef:0xd9e8fc),b,ridge,b-width*.12f);
                if(brook && row%4==0)
                    art.Face(markers[0],Y,tint,a+width*.37f+lift,b+width*.91f+lift,a+width*.49f+lift);
            }
        }
    }
}
