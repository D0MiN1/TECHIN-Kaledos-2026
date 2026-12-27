using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class Atlas
{
    // One vertex-painted mesh per articulated piece, with brass split off in the toon pass.
    internal static void Tailor(Transform actor)
    {
        for(int i=actor.childCount-1;i>=0;i--)
        {
            var part=actor.GetChild(i);
            if(part.name is "Waist" or "Hip L" or "Hip R" or "Shoulder L" or "Shoulder R"
                or "Winter coat" or "Coat button" or "Wool hat" or "Face" or "Nose" or "Eye" or "Scarf" or "Pom-pom")
                Object.DestroyImmediate(part.gameObject);
        }
        var cloth=Ink("Blue porcelain snow");
        StorybookMesh b=null;
        Transform joint=null;
        void Finish()
        {
            if(b==null) return;
            Render(joint,b,"Courier "+joint.name);
        }
        Transform Bone(Transform parent,string name,float x,float y,float z)
        {
            Finish();
            joint=new GameObject(name).transform;
            joint.SetParent(parent,false);
            joint.localPosition=P(x,y,z);
            b=new StorybookMesh();
            return joint;
        }
        Color Dye(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        const int teal=0x187577,deep=0x163754,trim=0xffbd51,light=0xffedc2,berry=0xc93341,
            wine=0x852037,hide=0x713925,tan=0xb65a31,sole=0x302336,skin=0xffb77d,hair=0x552632;
        void Shape(int color,float x,float z,params (float y,float w,float d)[] profile)
        {
            // Continuous shading on cloth, with separate sharp bands for piping.
            var rings=new (Vector3[],Color)[profile.Length];
            int segments=profile[profile.Length/2].w<.085f?10:18;
            for(int i=0;i<rings.Length;i++)
                rings[i]=(Ring(P(x,profile[i].y,z),profile[i].w,profile[i].d,segments),Dye(color));
            b.Shell(cloth,rings,P(x,profile[0].y,z),P(x,profile[^1].y,z));
        }
        void Oval(int color,float x,float y,float z,float w,float h,float d)
        {
            Shape(color,x,z,(y-h,.12f*w,.12f*d),(y-.75f*h,.71f*w,.71f*d),
                (y-.32f*h,.96f*w,.96f*d),(y+.28f*h,w,d),(y+.78f*h,.7f*w,.7f*d),(y+h,.13f*w,.13f*d));
        }
        void Rod(int color,Vector3 start,Vector3 end,float radius,float tip)
        {
            var rot=Quaternion.FromToRotation(Vector3.up,end-start);
            Vector3[] Loop(Vector3 p,float r)
            {
                var a=Ring(Vector3.zero,r,r,8);
                for(int i=0;i<a.Length;i++) a[i]=p+rot*a[i];
                return a;
            }
            b.Loft(cloth,new[]{Loop(start,radius),Loop(end,tip)},Dye(color));
        }
        void Compass(Vector3 center,float radius,int side)
        {
            for(int i=0;i<16;i++)
            {
                Vector3 Point(int j)
                {
                    float a=PI*j/8;
                    return center+P(Sin(a),Cos(a),0)*radius*(j%4==0?1:j%2==0?.63f:.29f);
                }
                b.Face(cloth,Vector3.forward*side,Dye(i%2==0?light:trim),center+Vector3.forward*side*.021f,Point(i),Point(i+1));
            }
        }
        var waist=Bone(actor,"Waist",0,.83f,0);
        Shape(teal,0,0,(-.165f,.323f,.24f),(.03f,.253f,.19f),(.18f,.216f,.16f),(.45f,.281f,.196f),(.57f,.21f,.164f));
        Shape(deep,0,0,(-.18f,.33f,.248f),(-.088f,.302f,.23f));
        Shape(trim,0,0,(-.16f,.334f,.25f),(-.145f,.331f,.249f));
        Shape(hide,0,0,(.063f,.256f,.191f),(.142f,.24f,.179f));
        for(int i=0;i<22;i++)
        {
            float a=PI*i/11;
            Oval(trim,.312f*Cos(a),-.111f,.235f*Sin(a),.014f,.024f,.014f);
        }
        for(int i=0;i<4;i++) Oval(trim,0,.108f+.1f*i,-.192f,.025f,.023f,.021f);
        Oval(hide,0,.29f,.198f,.224f,.24f,.116f);
        Shape(tan,0,.222f,(.266f,.204f,.107f),(.39f,.227f,.109f),(.46f,.186f,.072f));
        Oval(deep,0,.257f,.326f,.085f,.088f,.019f);
        Compass(P(0,.26f,.35f),.079f,1);
        Rod(light,P(-.26f,.46f,.23f),P(.26f,.46f,.23f),.066f,.066f);
        foreach(int s in new[]{-1,1})
        {
            Rod(hide,P(s*.135f,.39f,.27f),P(s*.135f,.519f,.244f),.03f,.028f);
            Rod(hide,P(s*.206f,.52f,-.132f),P(s*.145f,.14f,-.145f),.033f,.025f);
            Rod(hide,P(s*.138f,.12f,.292f),P(s*.138f,.405f,.308f),.022f,.023f);
            Oval(trim,s*.138f,.238f,.334f,.026f,.034f,.009f);
            Oval(hide,s*.138f,.238f,.344f,.012f,.02f,.006f);
            // Blanket rolls with a visible spiral at each end and running stitch along the flap.
            for(int k=0;k<12;k++)
            {
                Vector3 Stitch(int j)
                {
                    float r=.052f-.0028f*j,a=j*PI*.24f;
                    return P(s*.262f,.46f+r*Cos(a),.23f+r*Sin(a));
                }
                Rod(tan,Stitch(k),Stitch(k+1),.005f,.005f);
            }
            for(int k=0;k<4;k++)
            {
                float x=.022f+k*.028f;
                Rod(light,P(s*x,.374f,.336f),P(s*(x+.013f),.377f,.336f),.0028f,.0028f);
            }
        }
        Oval(wine,0,.55f,0,.307f,.104f,.241f);
        Oval(berry,0,.601f,-.015f,.29f,.087f,.249f);
        Compass(P(0,.565f,-.261f),.06f,-1);
        Bone(waist,"Ribbon",-.21f,.58f,.158f);
        Rod(berry,Vector3.zero,P(-.116f,-.32f,.19f),.058f,.076f);
        Rod(trim,P(-.116f,-.32f,.19f),P(-.12f,-.346f,.201f),.076f,.075f);
        for(int i=0;i<5;i++) Rod(wine,P(-.17f+i*.026f,-.344f,.2f),P(-.2f+i*.03f,-.419f,.248f),.012f,.008f);

        Bone(waist,"Head",0,.626f,-.02f);
        Oval(hair,0,.174f,.033f,.231f,.232f,.223f);
        Oval(skin,0,.149f,-.06f,.205f,.189f,.178f);
        foreach(int s in new[]{-1,1})
        {
            Oval(hair,s*.181f,.171f,-.123f,.043f,.124f,.047f);
            Oval(sole,s*.082f,.16f,-.223f,.021f,.034f,.014f);
            Oval(light,s*.082f-.004f,.171f,-.237f,.007f,.009f,.005f);
            Oval(0xf37962,s*.127f,.103f,-.19f,.032f,.016f,.013f);
            Rod(hair,P(s*.056f,.21f,-.226f),P(s*.113f,.22f,-.21f),.01f,.006f);
            Rod(wine,P(0,.063f,-.218f),P(s*.031f,.074f,-.216f),.005f,.004f);
            Oval(light,s*.223f,.143f,0,.046f,.084f,.09f);
            Oval(trim,s*.26f,.143f,0,.016f,.05f,.05f);
        }
        // Tapered locks break up the cap's circular hem from the gameplay camera.
        for(int i=-3;i<=3;i++)
        {
            float a=i*.319f;
            Vector3 Lock(float y,float r)=>P(r*Sin(a)+.008f*Sin(16*y),y,.032f+r*Cos(a));
            Rod(i%2==0?hair:0x74353b,Lock(.225f,.189f),Lock(.047f+.019f*Cos(5*i),.198f),.053f,.009f);
        }
        Oval(skin,0,.12f,-.239f,.023f,.025f,.019f);
        Oval(berry,0,.325f,.022f,.255f,.16f,.268f);
        Rod(berry,P(0,.374f,.057f),P(.155f,.495f,.236f),.16f,.052f);
        Oval(light,.17f,.491f,.257f,.077f,.077f,.077f);
        for(int i=0;i<22;i++)
        {
            float a=PI*i/11;
            Oval(light,.239f*Cos(a),.271f+.023f*Sin(a),.253f*Sin(a),.054f,.055f,.05f);
        }
        Compass(P(0,.31f,-.293f),.066f,-1);
        Shape(trim,0,.018f,(.332f,.258f,.272f),(.346f,.256f,.27f));
        for(int s=-1;s<=1;s+=2)
        {
            string suffix=s<0?" L":" R";
            var hip=Bone(waist,"Hip"+suffix,s*.131f,0,0);
            Shape(deep,0,0,(-.36f,.095f,.097f),(-.16f,.124f,.126f),(0,.109f,.106f));
            var knee=Bone(hip,"Knee"+suffix,0,-.343f,0);
            Oval(deep,0,0,0,.098f,.106f,.101f);
            Shape(hide,0,0,(-.36f,.087f,.094f),(-.13f,.106f,.11f),(-.078f,.115f,.118f));
            Oval(light,0,-.091f,0,.12f,.048f,.124f);
            Oval(tan,0,-.287f,0,.102f,.035f,.111f);
            Oval(trim,s*.098f,-.285f,0,.015f,.028f,.034f);
            Bone(knee,"Foot"+suffix,0,-.353f,0);
            Oval(sole,0,-.099f,-.052f,.114f,.033f,.181f);
            Oval(hide,0,-.037f,-.049f,.111f,.077f,.171f);
            Oval(tan,0,-.053f,-.152f,.095f,.049f,.073f);
            Shape(0x925232,0,-.049f,(-.088f,.115f,.179f),(-.079f,.115f,.179f));
            for(int j=0;j<3;j++)
            {
                float z=-.092f-.027f*j,y=.039f-.006f*j;
                Rod(light,P(-.042f,y,z),P(.042f,y,z-.013f),.006f,.006f);
            }
            var shoulder=Bone(waist,"Shoulder"+suffix,s*.273f,.465f,0);
            Oval(teal,0,-.088f,0,.112f,.194f,.123f);
            Oval(deep,0,-.18f,0,.104f,.049f,.113f);
            Oval(trim,0,-.171f,0,.106f,.014f,.116f);
            Bone(shoulder,"Elbow"+suffix,0,-.263f,0);
            Oval(teal,0,-.058f,0,.099f,.156f,.104f);
            Oval(light,0,-.185f,0,.104f,.05f,.105f);
            Oval(wine,0,-.275f,0,.087f,.113f,.089f);
            Oval(berry,-s*.058f,-.251f,-.059f,.046f,.069f,.043f);
        }
        Finish();
    }
}
