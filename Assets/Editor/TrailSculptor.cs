using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

// All sizes are in metres. Only independently moving parts need separate draws.
// The route supplies its own white cel material at runtime.
internal sealed partial class TrailSculptor
{
    const string File="Assets/Gameplay/Resources/TrailSculptures.asset";
    const int Ink=0x202039, Navy=0x283655, Ivory=0xffefcd, Snow=0xf4f9ff, Rose=0xd22d44,
        Teal=0x168181, Gold=0xffbd49, Amber=0xe67325, Plum=0x67304a, Mint=0x7affbb;
    readonly Material paint=AssetDatabase.LoadAssetAtPath<Material>("Assets/Storybook/Blue porcelain snow.mat");
    readonly Dictionary<string,Mesh> previous=AssetDatabase.LoadAllAssetsAtPath(File).OfType<Mesh>().ToDictionary(m=>m.name);
    StorybookMesh b=new();
    static Color C(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
    static Vector3 P(float x,float y,float z)=>new(x,y,z);

    [MenuItem("TECHIN/Art/Bake trail sculptures")]
    static void Bake()
    {
        var clay=new TrailSculptor();
        clay.Bevel();
        clay.Flock();
        clay.Hound();
        clay.Sentry();
        clay.Cavern();
        clay.Witness();
        clay.Props();
        clay.Regulator();
        clay.Keepsakes();
        clay.Roadside();
        clay.Hazards();
        clay.Letters();
        clay.Snowcraft();
        clay.SmallProps();
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(File);
    }

    void Finish(string name)
    {
        previous.TryGetValue(name,out var old);
        var mesh=b.Bake(name,old);
        if(!old)
        {
            if(AssetDatabase.LoadMainAssetAtPath(File)) AssetDatabase.AddObjectToAsset(mesh,File);
            else AssetDatabase.CreateAsset(mesh,File);
        }
        EditorUtility.SetDirty(mesh);
        b=new StorybookMesh();
    }

    void Profile(int color,params (float y,float x,float z,float offset)[] rows)
    {
        var rings=rows.Select(r=>(StorybookMesh.Ring(P(0,r.y,r.offset),r.x,r.z,16),C(color))).ToArray();
        b.Shell(paint,rings,P(0,rows[0].y,rows[0].offset),P(0,rows[^1].y,rows[^1].offset));
    }

    void Oval(int color,float x,float y,float z,float w,float h,float d,float tilt=0,int n=10)
    {
        var rings=new (Vector3[],Color)[n/2];
        var q=Quaternion.AngleAxis(tilt,Vector3.forward);
        var origin=P(x,y,z);
        var pole=q*Vector3.up*h;
        for(int i=0;i<rings.Length;i++)
        {
            float a=PI*((i+1f)/(rings.Length+1)-.5f);
            var row=StorybookMesh.Ring(Vector3.up*(Sin(a)*h),w*Cos(a),d*Cos(a),n);
            for(int j=0;j<n;j++) row[j]=origin+q*row[j];
            rings[i]=(row,Color.Lerp(C(color),C(Navy),.13f*(1-Sin(a))));
        }
        b.Shell(paint,rings,origin-pole,origin+pole);
    }

    void Rod(int color,Vector3 from,Vector3 to,float start,float end,int sides=8)
        =>b.Beam(paint,from,to,start,end,sides,C(color));
    void Eye(float x,float y,float z,float size,int dir=-1)
    {
        Oval(Ink,x,y,z,size,1.33f*size,.69f*size);
        Oval(Snow,x-size*.25f,y+size*.45f,z+dir*.62f*size,size*.32f,size*.34f,.18f*size,0,6);
    }

    void Bevel()
    {
        // Unity names the main mesh after its asset. Reserve it for the shared unit trim.
        Vector3[] Row(float y,float edge)
        {
            float a=edge-.052f;
            return new[]{P(edge,y,a),P(a,y,edge),P(-a,y,edge),P(-edge,y,a),
                P(-edge,y,-a),P(-a,y,-edge),P(a,y,-edge),P(edge,y,-a)};
        }
        var rows=new[]{Row(-.5f,.461f),Row(-.46f,.5f),Row(.46f,.5f),Row(.5f,.461f)};
        b.Loft(paint,rows,Color.white,0);
        Finish("TrailSculptures");
    }

    void Flock()
    {
        for(int i=0;i<3;i++)
        {
            int yarn=i==0?Teal:i==1?Rose:0x7354b3;
            Profile(Navy,(-.47f,.17f,.17f,0),(-.39f,.29f,.26f,0),(-.23f,.34f,.32f,0),
                (.02f,.316f,.31f,0),(.19f,.24f,.24f,0));
            Oval(Ivory,0,-.153f,-.179f,.27f,.32f,.183f,0,16);
            Oval(Navy,0,.346f,-.02f,.327f,.305f,.31f,0,16);
            Oval(yarn,0,.126f,0,.346f,.098f,.333f);
            Oval(yarn,-.19f,.003f,-.323f,.067f,.171f,.033f,-23);
            Oval(Gold,-.136f,.121f,-.303f,.049f,.052f,.034f);
            for(int s=-1;s<=1;s+=2)
            {
                Oval(Snow,.114f*s,.333f,-.232f,.153f,.16f,.093f);
                Eye(.106f*s,.358f,-.314f,.042f);
                Oval(0xf89a75,.185f*s,.293f,-.308f,.041f,.021f,.014f);
                Oval(Amber,.143f*s,-.468f,-.122f,.136f,.078f,.192f,0,12);
            }
            Rod(Gold,P(0,.27f,-.295f),P(0,.243f,-.446f),.08f,.013f,5);
            if(i==1)
            {
                Profile(yarn,(.52f,.29f,.272f,0),(.68f,.219f,.235f,0),(.77f,.101f,.11f,.035f));
                Oval(Ivory,0,.532f,-.006f,.327f,.081f,.323f,0,16);
                Oval(Gold,0,.795f,.04f,.092f,.09f,.092f);
            }
            else if(i==0)
            {
                Oval(yarn,0,.5f,-.02f,.28f,.184f,.216f);
                for(int s=-1;s<=1;s+=2) Oval(yarn,s*.31f,.384f,0,.063f,.132f,.13f);
            }
            else for(int j=-1;j<2;j++) Oval(Navy,.05f*j,.628f,.02f,.042f,.107f-.02f*Abs(j),.058f,-23*j);
            Finish("Skater "+i);
        }
        Oval(Navy,0,-.161f,0,.077f,.269f,.134f);
        Oval(0x48567b,0,-.18f,-.084f,.047f,.202f,.056f);
        Finish("Flipper");
    }

    void Hound()
    {
        const int fox=0xc9652c, umber=0x643445;
        Oval(fox,0,.521f,0,.233f,.251f,.509f,0,16);
        Oval(Ivory,0,.52f,.297f,.208f,.283f,.225f);
        Oval(fox,0,.714f,.3f,.21f,.226f,.217f);
        Oval(Rose,0,.707f,.338f,.274f,.106f,.275f,0,14);
        Oval(Gold,0,.638f,.602f,.062f,.068f,.026f);
        Oval(Plum,0,.622f,.626f,.033f,.009f,.009f);
        Finish("Russet coat");
        Oval(fox,0,.088f,.061f,.296f,.283f,.271f,0,16);
        Oval(Ivory,0,.054f,.288f,.055f,.179f,.048f);
        for(int s=-1;s<=1;s+=2)
        {
            Rod(umber,P(.191f*s,.243f,.024f),P(.284f*s,.495f,-.078f),.132f,.022f);
            Rod(0xd78b75,P(.196f*s,.256f,.068f),P(.27f*s,.439f,-.006f),.084f,.011f);
            Rod(fox,P(.204f*s,.039f,.052f),P(.338f*s,-.046f,-.012f),.109f,.008f,6);
            Oval(Ivory,.117f*s,.18f,.296f,.058f,.022f,.023f,-14*s);
            Eye(.135f*s,.103f,.291f,.052f,1);
            Oval(Ivory,.061f*s,-.023f,.311f,.111f,.096f,.148f);
        }
        Oval(Plum,0,-.086f,.307f,.118f,.066f,.108f);
        Oval(Ink,0,.034f,.444f,.086f,.054f,.054f);
        Oval(0xb9cfe8,.021f,.06f,.485f,.026f,.009f,.011f);
        Finish("Bramble head");
        for(int i=0;i<2;i++)
        {
            float knee=i==0?0:.066f;
            Rod(fox,Vector3.zero,P(0,-.245f,knee),.113f,.067f);
            Rod(fox,P(0,-.232f,knee),P(0,-.407f,0),.071f,.054f);
            Oval(fox,0,-.073f,knee*.5f,.116f,.168f,.132f);
            Oval(Ivory,0,-.413f,.043f,.089f,.079f,.122f);
            Finish(i==0?"Forepaw":"Hindpaw");
        }
        Rod(fox,Vector3.zero,P(0,.28f,-.176f),.048f,.126f);
        Rod(Ivory,P(0,.26f,-.164f),P(0,.488f,-.11f),.132f,.015f);
        Finish("Brush");
    }

    void Sentry()
    {
        Oval(Snow,0,.799f,0,.917f,.903f,.842f,0,24);
        Oval(Snow,0,1.976f,0,.59f,.573f,.557f,0,24);
        for(int i=0;i<3;i++)
        {
            float y=.639f+.301f*i;
            Oval(Navy,0,y,-.838f*Sqrt(1-Pow((y-.8f)/.903f,2)),.088f,.088f,.049f);
        }
        for(int s=-1;s<=1;s+=2)
        {
            Eye(.203f*s,2.079f,-.51f,.065f);
            Oval(0xff9f82,.335f*s,1.964f,-.461f,.095f,.053f,.023f,14*s);
        }
        for(int i=-2;i<=2;i++)
            Oval(Ink,.079f*i,1.78f+i*i*.016f,-.53f,.027f,.032f,.028f,0,8);
        Rod(Amber,P(0,1.956f,-.519f),P(-.072f,1.981f,-.989f),.103f,.014f);
        Oval(Rose,0,1.535f,0,.715f,.187f,.665f,0,18);
        for(int i=0;i<6;i++) Oval(i%2==0?Rose:Plum,.29f+i*.049f,1.48f-i*.108f,-.633f,.147f,.105f,.088f,21);
        Profile(Navy,(2.353f,.702f,.679f,0),(2.391f,.705f,.68f,0),(2.434f,.45f,.46f,0),
            (2.79f,.482f,.478f,.034f),(2.886f,.537f,.52f,.041f),(2.916f,.475f,.47f,.041f));
        Profile(Teal,(2.435f,.479f,.478f,0),(2.576f,.474f,.488f,.01f));
        Oval(Snow,0,2.905f,.065f,.538f,.135f,.531f,0,16);
        Oval(Gold,-.217f,2.507f,-.427f,.115f,.11f,.036f);
        Oval(Rose,-.217f,2.507f,-.459f,.062f,.06f,.024f);
        Finish("Bell keeper");
        Rod(0x824740,Vector3.zero,P(.49f,.107f,0),.077f,.06f);
        Rod(0x824740,P(.45f,.1f,0),P(.687f,.513f,0),.062f,.05f);
        Oval(Rose,.755f,.639f,0,.16f,.24f,.173f,-25);
        Oval(Rose,.605f,.647f,-.085f,.089f,.124f,.074f,32);
        Rod(Ivory,P(.625f,.4f,0),P(.681f,.505f,0),.156f,.164f);
        Finish("Mittens");
        Oval(Snow,0,.015f,0,2.135f,1.395f,.672f,0,20);
        for(int i=-2;i<=2;i++)
            Oval(Snow,i*.743f,.66f,0,.656f,.925f+.23f*Cos(i*4),.462f,-11*i,12);
        Finish("Drift");
    }

    void Cavern()
    {
        const int velvet=0x493374, jade=0x127069;
        Oval(velvet,0,0,0,.127f,.205f,.139f);
        Oval(Navy,0,.087f,-.049f,.167f,.149f,.157f);
        for(int s=-1;s<=1;s+=2)
        {
            Rod(velvet,P(.082f*s,.141f,-.066f),P(.171f*s,.317f,-.071f),.085f,.006f,5);
            Oval(Gold,.063f*s,.081f,-.19f,.031f,.052f,.023f);
            Rod(Ivory,P(.037f*s,.024f,-.18f),P(.042f*s,-.037f,-.185f),.018f,.002f);
        }
        Finish("Pipistrelle");
        var elbow=P(.181f,.129f,-.052f);
        Vector3[] edge={P(0,-.106f,0),P(.091f,-.051f,.031f),P(.152f,-.099f,.028f),
            P(.218f,-.006f,.05f),P(.265f,-.045f,.055f),P(.316f,.021f,.06f),P(.397f,.014f,.081f)};
        Rod(Ink,Vector3.zero,elbow,.039f,.021f);
        Rod(Ink,elbow,edge[^1],.023f,.002f);
        for(int j=0;j<edge.Length;j++)
        {
            if(j%2==0) Rod(Navy,elbow,edge[j],.014f,.003f,5);
            var prior=j>0?edge[j-1]:Vector3.zero;
            b.Face(paint,Vector3.back,C(j%2==0?velvet:0x715591),prior,edge[j],elbow);
            b.Face(paint,Vector3.forward,C(velvet),prior,edge[j],elbow);
        }
        Finish("Scalloped wing");

        Profile(velvet,(.033f,.804f,.61f,.07f),(.128f,.823f,.667f,.08f),(.683f,.628f,.503f,0),(1.54f,.524f,.423f,0));
        Profile(Gold,(.125f,.827f,.669f,.079f),(.163f,.814f,.658f,.074f));
        Profile(jade,(1.187f,.767f,.598f,0),(1.365f,.912f,.658f,0),(1.71f,.769f,.554f,0),(1.883f,.48f,.424f,0));
        Profile(Gold,(1.189f,.778f,.605f,0),(1.236f,.815f,.624f,0));
        Profile(Navy,(1.601f,.531f,.443f,0),(2.171f,.621f,.59f,0),(2.514f,.509f,.5f,.069f),
            (2.769f,.292f,.29f,.22f),(2.858f,.036f,.039f,.55f));
        Oval(Gold,0,2.104f,-.437f,.448f,.517f,.199f,0,16);
        Oval(Ink,0,2.104f,-.497f,.389f,.465f,.161f,0,16);
        Oval(Gold,0,1.493f,-.624f,.145f,.202f,.07f);
        Oval(Mint,0,1.501f,-.69f,.087f,.129f,.053f);
        for(int s=-1;s<=1;s+=2)
        {
            Oval(Mint,.158f*s,2.14f,-.65f,.104f,.034f,.028f,19*s);
            Rod(Gold,P(0,2.286f,-.656f),P(.453f*s,2.439f,-.406f),.027f,.069f);
            Rod(Gold,P(.377f*s,2.396f,-.369f),P(.606f*s,3.027f,-.218f),.108f,.006f,6);
            Rod(Gold,P(.487f*s,2.687f,-.303f),P(.804f*s,2.852f,-.269f),.062f,.007f,6);
            Rod(Plum,P(.102f*s,1.25f,-.529f),P(.192f*s,.175f,-.57f),.103f,.137f);
            Rod(Gold,P(.022f*s,1.236f,-.616f),P(.084f*s,.146f,-.599f),.019f,.027f);
            for(int j=1;j<=4;j++)
            {
                float a=j*.34f;
                Oval(Gold,s*.915f*Sin(a),1.385f+j*.047f,-.67f*Cos(a),.04f,.041f,.04f,0,8);
            }
        }
        Finish("Winter mask");
        Profile(jade,(-.84f,.251f,.245f,0),(-.39f,.17f,.169f,0),(-.061f,.245f,.262f,0),(.137f,.16f,.164f,0));
        Profile(Gold,(-.837f,.263f,.254f,0),(-.758f,.249f,.242f,0));
        Oval(Ink,0,-.964f,0,.161f,.247f,.163f);
        Oval(Navy,0,-.932f,-.136f,.09f,.117f,.096f);
        Finish("Gauntlet");
    }

    void Witness()
    {
        Profile(Ink,(.283f,.448f,.363f,-.115f),(.8f,.339f,.26f,0),(1.076f,.354f,.32f,0));
        Profile(Navy,(1,.32f,.298f,0),(1.342f,.375f,.353f,0),(1.602f,.2f,.19f,-.125f),(1.636f,.039f,.047f,-.412f));
        for(int s=-1;s<=1;s+=2)
            Rod(0x675891,P(s*.169f,1,-.28f),P(s*.24f,.28f,-.432f),.022f,.033f);
        Oval(Gold,0,1.024f,-.32f,.063f,.076f,.029f);
        Finish("Veil");
        Profile(Teal,(.35f,.348f,.287f,0),(.55f,.29f,.248f,0),(.856f,.255f,.214f,0),(.978f,.171f,.164f,0));
        Profile(Gold,(.348f,.352f,.295f,0),(.399f,.34f,.286f,0));
        Oval(0xf6a778,0,1.217f,0,.303f,.293f,.284f,0,16);
        Profile(Rose,(1.348f,.333f,.329f,0),(1.487f,.298f,.279f,-.038f),(1.642f,.159f,.166f,-.133f),(1.604f,.052f,.074f,-.32f));
        Oval(Ivory,0,1.36f,0,.365f,.104f,.337f,0,16);
        Oval(Ivory,0,1.604f,-.349f,.105f,.116f,.11f);
        Oval(Rose,0,.958f,0,.327f,.12f,.29f);
        for(int j=0;j<3;j++) Oval(Gold,0,.81f-.157f*j,.233f+j*.017f,.039f,.043f,.025f);
        for(int s=-1;s<=1;s+=2)
        {
            Rod(0xf6a778,P(s*.24f,1.181f,0),P(s*.454f,1.31f,-.018f),.102f,.011f);
            Eye(s*.112f,1.191f,.257f,.045f,1);
            Oval(0xf28164,.168f*s,1.119f,.222f,.05f,.023f,.025f);
            Oval(Teal,.272f*s,.777f,0,.102f,.212f,.102f,21*s);
            Oval(Rose,.321f*s,.608f,.082f,.107f,.114f,.127f);
        }
        Finish("Witness");
        Rod(Plum,Vector3.zero,P(0,-.362f,0),.087f,.084f);
        Oval(Navy,0,-.348f,.05f,.121f,.103f,.178f);
        Oval(Amber,0,-.239f,0,.111f,.043f,.102f);
        Finish("Riding boot");
    }

    void Props()
    {
        for(int i=0;i<2;i++)
        {
            Oval(i==0?Rose:Teal,0,0,0,.76f,.76f,.76f,0,24);
            Profile(Gold,(.69f,.212f,.214f,0),(.794f,.184f,.183f,0),(.819f,.092f,.092f,0));
            for(int s=-1;s<=1;s+=2)
                Rod(Gold,P(s*.119f,.803f,0),P(0,.955f,0),.024f,.024f);
            for(int j=0;j<16;j++)
            {
                var q=Quaternion.Euler(0,22.5f*j,0);
                float y=j%2==0?.23f:-.23f;
                Rod(Gold,q*P(0,y,.728f),q*Quaternion.Euler(0,22.5f,0)*P(0,-y,.728f),.031f,.031f);
                var p=q*P(0,0,.767f);
                var dy=Vector3.up*(j%2==0?.191f:.089f);
                var dx=q*Vector3.right*.075f;
                b.Face(paint,p,C(Ivory),p+dy,p+dx,p-dy,p-dx);
                for(int s=-1;s<=1;s+=2)
                {
                    p=q*P(0,.389f*s,.655f);
                    Oval(Gold,p.x,p.y,p.z,.046f,.047f,.045f,0,6);
                }
            }
            Finish(i==0?"Carmine":"Juniper");
        }

        Profile(0xffcc52,(-.276f,.259f,.259f,0),(.09f,.357f,.357f,0),(.264f,.321f,.321f,0));
        Profile(Navy,(-.358f,.369f,.369f,0),(-.292f,.368f,.368f,0),(-.244f,.302f,.302f,0));
        Profile(Navy,(.22f,.396f,.396f,0),(.268f,.404f,.404f,0),(.38f,.154f,.154f,0));
        Profile(Gold,(.214f,.419f,.419f,0),(.251f,.412f,.412f,0));
        for(int i=0;i<6;i++)
        {
            var q=Quaternion.Euler(0,i*60,0);
            Rod(Plum,q*P(0,-.294f,.274f),q*P(0,.258f,.392f),.032f,.037f);
        }
        for(int i=0;i<12;i++)
        {
            Vector3 Loop(int j)=>P(.158f*Cos(j*PI/6),.463f+.103f*Sin(j*PI/6),0);
            Rod(Gold,Loop(i),Loop(i+1),.027f,.027f);
        }
        Finish("Storm lamp");
    }
}
