using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

// Moving fittings and effects share the trail palette. Each Finish is one rigid mesh.
internal sealed partial class TrailSculptor
{
    const int Brass=0xe09239, Porcelain=0xd4f2ff, FrostBlue=0x70cde4,
        Wine=0x9e294b, Fir=0x167265, Lichen=0x55b997;

    [MenuItem("TECHIN/Art/Bake challenge details")]
    public static void BakeAccents()
    {
        new TrailSculptor().Accents();
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(File);
    }

    void Arc(int shade,Vector3 centre,Vector3 u,Vector3 v,float start,float sweep,float width,int n)
    {
        Vector3 Point(float t)=>centre+u*Cos(t)+v*Sin(t);
        for(int i=0;i<n;i++)
            Rod(shade,Point(start+sweep*i/n),Point(start+sweep*(i+1)/n),width,width,5);
    }

    void Leaf(Vector3 origin,Vector3 tip,Vector3 across,int shade)
    {
        var rib=Vector3.Lerp(origin,tip,.45f);
        var peak=rib+Vector3.Cross(across,tip-origin).normalized*across.magnitude*.46f;
        foreach(int s in Both)
        {
            var edge=rib+s*across;
            var colour=C(s>0?shade:Fir);
            b.Face(paint,-Z,colour,origin,edge,peak);
            b.Face(paint,-Z,colour,peak,edge,tip);
            b.Face(paint,Z,C(Fir),origin,edge,tip);
        }
    }

    void Accents()
    {
        // Carved roadside lamp stand with a scalloped brass gallery.
        Profile(Navy,(-.03f,.39f,.39f,0),(.09f,.407f,.407f,0),(.17f,.285f,.285f,0),
            (.355f,.265f,.265f,0),(.418f,.373f,.373f,0),(.478f,.35f,.35f,0));
        Rod(Brass,Y*.078f,Y*.119f,.399f,.373f,16);
        Rod(Gold,Y*.419f,Y*.48f,.388f,.367f,16);
        for(int k=0;k<8;k++)
        {
            var q=Quaternion.Euler(0,45*k,0);
            Inlay(k%2==0?Ivory:Gold,q*P(0,.248f,-.292f),q*X*.079f,-Y*.116f);
        }
        Finish("Lamp plinth");

        // A low stream of snow with tapered edges and detached grains.
        for(int k=0;k<3;k++)
        {
            Vector3 Curl(float t)=>P(1.7f*t-.85f,.28f*Sin(t*PI)+.061f*k+.048f*Sin(7*t+k),
                .21f*Cos(3*t+k)+k*.15f);
            for(int j=0;j<10;j++)
                Rod(k==1?Porcelain:Snow,Curl(j*.1f),Curl((j+1)*.1f),
                    .003f+.032f*Sin(PI*j/10),.003f+.032f*Sin(PI*(j+1)/10),5);
            for(int j=0;j<4;j++)
            {
                var p=Curl(.21f+j*.212f)+P(.03f,.08f+.09f*Sin(j*2.7f+k),.08f);
                Oval(Snow,p.x,p.y,p.z,.033f,.021f,.02f,0,6);
            }
        }
        Finish("Powder curl");

        // Scallop the two sides of the soft trough without raising the walking surface.
        foreach(int s in Both)
        {
            for(int k=0;k<8;k++)
            {
                float z=(k-3.5f)*.159f;
                float x=s*(.757f-.4f*z*z+.047f*Cos(13*k));
                float crest=.147f+.7f*x*x;
                Oval(k%3==0?Porcelain:Snow,x,crest,z,.124f,.11f+.045f*Sin(7*k),.184f,8*s,8);
                Oval(0xd7e9fd,x*.79f,crest*.74f,z+.066f,.055f,.065f,.069f,0,6);
            }
            var p=P(.72f*s,.48f,-.27f*s);
            Rod(0x543946,p,p+P(.044f*s,.37f,.03f),.021f,.014f,5);
            for(int i=1;i<=3;i++)
            {
                var joint=p+P(.01f*s*i,.082f*i,0);
                Rod(Fir,joint,joint+P(-.088f*s,.123f,-.034f),.033f,.007f,5);
                Rod(Lichen,joint,joint+P(.101f*s,.139f,.045f),.032f,.005f,5);
            }
            Oval(Snow,p.x+.04f*s,p.y+.385f,p.z+.022f,.062f,.069f,.053f,0,6);
        }
        Finish("Wind scallops");

        // Ember jets are built along +Z and point back along the trajectory.
        for(int k=0;k<7;k++)
        {
            var q=Quaternion.Euler(0,0,k*360f/7);
            var p=q*P(.126f,0,0);
            var mid=q*P(.155f,.039f,.29f);
            Rod(0xf04924,p,mid,.069f,.049f,5);
            Rod(k%2==0?Gold:Amber,mid,q*P(.065f,.044f,.53f+.29f*Sin(k*4)*Sin(k*4)),.048f,.002f,5);
            Rod(Ivory,q*P(.21f,0,.37f),q*P(.25f,.028f,.53f+k*.047f),.014f,.002f,4);
        }
        Finish("Furnace wake");

        // Counter-pointing arrows revolve about a brass spindle on the post.
        Rod(Brass,-Y*.13f,Y*.08f,.062f,.045f);
        Oval(Gold,0,.082f,0,.084f,.08f,.084f);
        foreach(int s in Both)
        {
            var q=Quaternion.Euler(0,s==1?0:180,0);
            Rod(s>0?Fir:Wine,q*P(0,.08f,0),q*P(.406f,.08f,0),.049f,.031f);
            for(int i=-1;i<=1;i+=2)
                Rod(s>0?Mint:Gold,q*P(.309f,.08f+i*.091f,0),q*P(.464f,.08f,0),.042f,.012f,6);
        }
        Finish("Double compass");

        // A toothed collar and opposing crescent tips leave the seal visible.
        Arc(Brass,Vector3.zero,X*.346f,Y*.346f,0,PI*2,.031f,24);
        for(int k=0;k<12;k++)
        {
            var q=Quaternion.Euler(0,0,k*30);
            Rod(k%3==0?Ivory:Gold,q*X*.31f,q*X*(k%3==0?.447f:.371f),.052f,.008f,5);
            var gem=q*X*.348f;
            Oval(Teal,gem.x,gem.y,.028f,.026f,.026f,.017f,0,6);
        }
        Finish("Seal escapement");

        // Broken glacial ripples and the sharp splinters lifted by a crack.
        for(int k=0;k<6;k++)
        {
            Arc(k%2==0?Porcelain:FrostBlue,Vector3.zero,X,Z,k*PI/3,.83f,.018f,6);
            var q=Quaternion.Euler(0,k*60,0);
            Rod(Snow,q*X*.78f,q*X*1.14f,.041f,.005f,4);
        }
        Finish("Skating ripple");
        for(int k=0;k<13;k++)
        {
            var q=Quaternion.Euler(0,k*137.5f,0);
            var p=q*P(.25f+Abs(Sin(k))*.57f,0,0);
            Rod(k%3==0?Porcelain:FrostBlue,p,p+q*P(.127f,.2f+.275f*Abs(Sin(k*3.4f)),.024f),.069f,.005f,5);
        }
        Finish("Ice spray");

        // A bent quill lying on the letter. Leave a bare nib below the vanes.
        Vector3 Quill(float t)=>P(.42f*t,.022f+.03f*t,.185f*t*t);
        for(int j=0;j<12;j++)
        {
            var point=Quill(j/12f);
            Rod(Gold,point,Quill((j+1)/12f),.009f,.006f,5);
            if(j<3) continue;
            foreach(int s in Both)
                Rod(s==1?Navy:Teal,point,point+P(.07f,.009f,s*.067f*Sin(PI*(j-2)/10f)+.03f),.021f,.002f,5);
        }
        Finish("Archive quill");

        // Frozen branch tips, progressively revealed as the frost climbs the fir.
        for(int k=0;k<9;k++)
        {
            var q=Quaternion.Euler(0,k*40,0);
            var p=q*P(.87f,.11f*Sin(k*4),0);
            Rod(Porcelain,p,p+q*P(.06f,-.24f-.29f*Abs(Sin(2*k)),0),.067f,.004f,5);
            Rod(FrostBlue,p,p+q*P(.008f,-.19f,.09f),.051f,.004f,5);
            Rod(Snow,p,p+q*P(-.41f,.59f,0),.092f,.014f,5);
        }
        Finish("Rime fringe");

        // Holly rosette for the keeper, with a suspended bell.
        for(int k=0;k<7;k++)
        {
            var q=Quaternion.Euler(0,0,k*360f/7);
            Leaf(Vector3.zero,q*P(.249f,0,.04f),q*Y*.071f,Lichen);
        }
        for(int k=-1;k<=1;k++) Oval(Rose,k*.058f,.036f*Cos(k*3),-.062f,.052f,.052f,.052f,0,8);
        Finish("Holly cockade");
        Profile(Brass,(-.26f,.13f,.13f,0),(-.203f,.099f,.099f,0),(-.091f,.081f,.081f,0),(-.048f,.033f,.033f,0));
        Arc(Ivory,-.244f*Y,.126f*X,.126f*Z,0,PI*2,.019f,14);
        Rod(Gold,Vector3.zero,-Y*.075f,.024f,.024f);
        Oval(Wine,0,-.268f,0,.041f,.05f,.041f);
        Inlay(Ivory,P(0,-.158f,-.097f),X*.057f,-Y*.067f);
        Finish("Sleigh chime");

        // Paired rocker blades and a riveted bridge on each skating shoe.
        foreach(int s in Both)
        {
            float x=s*.143f;
            foreach(int d in Both) Rod(Navy,P(x,-.499f,-.12f+d*.085f),P(x,-.562f,-.12f+d*.085f),.023f,.018f);
            Rod(Porcelain,P(x,-.586f,.03f),P(x,-.586f,-.272f),.024f,.021f,6);
            Rod(Brass,P(x,-.586f,-.283f),P(x,-.512f,-.362f),.022f,.012f);
        }
        Finish("Skating blades");

        // Snow sprays kicked out in a ring on impact.
        for(int i=0;i<15;i++)
        {
            var q=Quaternion.Euler(0,i*137f,0);
            var p=q*P(.7f+.27f*Cos(i*8),.07f+.123f*Abs(Sin(i*2)),0);
            Rod(i%3==0?Gold:Snow,p,q*P(1.09f+.135f*Sin(i),.04f,0),.049f,.008f,5);
            Oval(Porcelain,p.x,p.y+.09f,p.z,.041f,.063f,.044f,19,6);
        }
        Finish("Echo burst");
        // A helix of coloured lamps wraps each memory fir.
        Vector3 Strand(float t)
        {
            float a=PI*4.4f*t, radius=.865f-.525f*t;
            return P(radius*Cos(a),.83f+t*1.73f+.067f*Cos(a*4),radius*Sin(a));
        }
        for(int k=0;k<52;k++)
        {
            var p=Strand(k/52f);
            Rod(Brass,p,Strand((k+1)/52f),.012f,.012f,4);
            if(k%2==0)
            {
                Rod(Ivory,p,p-Y*.087f,.048f,.025f,6);
                Oval(0xfffaf0,p.x,p.y-.065f,p.z,.054f,.065f,.054f,0,6);
            }
        }
        Finish("Carol strand");

        // A five-window load indicator is stitched onto the parcel itself.
        foreach(int s in Both)
        {
            Block(Plum,P(.338f*s,.286f,0),P(.044f,.566f,.706f));
            Block(Brass,P(.338f*s,.57f,0),P(.052f,.035f,.704f));
        }
        Block(Navy,P(0,.27f,.358f),P(.622f,.162f,.035f));
        for(int k=-2;k<=2;k++)
            Rod(Gold,P(k*.113f,.27f,.367f),P(k*.113f,.27f,.39f),.063f,.056f,6);
        Finish("Parcel harness");
        Rod(Gold,-Z*.007f,Z*.018f,.047f,.042f,6);
        Inlay(Ivory,Z*.019f,X*.034f,Y*.039f);
        Finish("Weight stud");

        // White filigree round the poles of a glass bauble.
        foreach(int sign in Both)
        for(int i=0;i<8;i++)
        {
            var q=Quaternion.Euler(0,45*i,0);
            var p=q*P(0,.547f*sign,.55f);
            var u=q*X*.116f;
            var v=q*P(0,-sign*.122f,.122f);
            Inlay(Porcelain,p,u,-sign*v,6);
            Rod(Gold,p+v,p+v*1.59f,.02f,.004f,5);
            Rod(Ivory,p-v*.72f,q*P(0,sign*.71f,.284f),.013f,.004f,5);
        }
        Finish("Solstice filigree");

        // A folded neckerchief with a small stamped paw medallion.
        foreach(int s in Both)
        {
            b.Face(paint,Z,C(s>0?Wine:Rose),P(0,0,.009f),P(.181f*s,.012f,-.076f),P(0,-.238f,-.016f));
            Rod(Brass,P(.176f*s,.012f,-.079f),P(0,-.238f,-.016f),.009f,.006f,5);
        }
        Rod(Gold,P(0,-.125f,-.011f),P(0,-.125f,.021f),.067f,.064f,12);
        Oval(Plum,0,-.144f,.021f,.031f,.022f,.009f,0,8);
        for(int i=-1;i<=1;i++) Oval(Plum,.028f*i,-.102f-.007f*Abs(i),.022f,.011f,.013f,.009f,0,6);
        Finish("Bramble badge");

        // Brass escapement with an open centre, spokes and ruby bearings.
        Arc(Gold,Vector3.zero,X*.19f,Y*.19f,0,PI*2,.021f,24);
        for(int k=0;k<12;k++)
        {
            var q=Quaternion.Euler(0,0,k*30);
            Rod(Brass,q*X*.196f,q*X*.236f,.026f,.017f,5);
            if(k%2==0) Rod(Gold,Vector3.zero,q*X*.185f,.014f,.019f,5);
        }
        DialPlate(Plum,Vector3.zero,.06f,.026f);
        Oval(Rose,0,0,-.029f,.031f,.031f,.019f);
        Finish("Ruby wheel");

        // Tapered tails of the witness cloak, with two stitched hems.
        Vector3 Cloth(float t,float side)=>P(side*(.084f-.033f*t)+.05f*Sin(t*6),-.55f*t,.16f*t*t+.123f*t);
        for(int i=0;i<9;i++)
        {
            float u=i/9f,v=(i+1)/9f;
            foreach(int s in Both)
                b.Face(paint,Z*s,C(i==7?Brass:0x604680),Cloth(u,-1),Cloth(u,1),Cloth(v,1),Cloth(v,-1));
            foreach(int s in Both) Rod(i%3==0?Ivory:Gold,Cloth(u,s),Cloth(v,s),.009f,.009f,4);
        }
        Finish("Twilight ribbon");

        // The gloved hand carries the stolen light between the cloak and the crystal.
        var shoulder=P(.26f,.977f,0);
        var elbow=P(.38f,.756f,.107f);
        var palm=P(.434f,.854f,.28f);
        Rod(Ink,shoulder,elbow,.121f,.079f,8);
        Rod(Navy,elbow,palm,.083f,.076f,8);
        Rod(Brass,Vector3.Lerp(elbow,palm,.65f),Vector3.Lerp(elbow,palm,.81f),.087f,.087f,8);
        Oval(0x604680,palm.x,palm.y,palm.z,.09f,.074f,.082f);
        Oval(0x604680,palm.x-.048f,palm.y+.058f,palm.z-.021f,.048f,.047f,.039f);
        Finish("Shadow gauntlet");

        // Chased corners, rivets and an enamel lock on the keepsake case.
        foreach(int s in Both)
        {
            Block(Brass,P(s*.417f,0,-.379f),P(.047f,.601f,.041f));
            for(int j=-1;j<=1;j++)
                Oval(Ivory,s*.417f,j*.231f,-.406f,.02f,.021f,.014f,0,6);
            Rod(Gold,P(.417f*s,.206f,-.399f),P(.285f*s,.276f,-.399f),.02f,.011f,5);
        }
        DialPlate(Gold,P(0,.165f,-.375f),.106f,.03f);
        DialPlate(Navy,P(0,.165f,-.406f),.081f,.024f);
        Inlay(Mint,P(0,.165f,-.433f),.061f*X,-.071f*Y);
        Finish("Keepsake lock");
    }
}
