using System;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class Atlas
{
    const float DialHeight=1.69f;
    static Quaternion DialTilt=>Quaternion.Euler(16,0,0);
    static Vector3 DialPoint(float x,float y,float depth)=>P(0,DialHeight,0)+DialTilt*P(x,y,-depth);
    static Vector3 DialNormal=>DialTilt*Vector3.back;
    static Vector3 Polar(float radius,float angle,float depth)=>
        DialPoint(radius*Sin(angle),radius*Cos(angle),depth);

    // Inlaid brass turned on a lathe, with solid edges even from behind.
    static void Moulding(StorybookMesh b,Material m,float inner,float outer,float depth,Color tint,int count=48)
    {
        for(int i=0;i<count;i++)
        {
            float a=2*PI*i/count,c=2*PI*(i+1)/count;
            b.Face(m,DialNormal,tint,Polar(inner,a,depth),Polar(inner,c,depth),
                Polar(outer,c,depth),Polar(outer,a,depth));
        }
    }

    static void Jewel(StorybookMesh b,Material m,Vector3 centre,Vector3 across,Vector3 along,Color tint)
    {
        Vector3[] points={centre+along,centre+across,centre-along,centre-across};
        for(int i=0;i<4;i++)
            b.Face(m,DialNormal,tint*(i<2?1:.75f),points[i],points[(i+1)%4],centre+DialNormal*.026f);
    }

    static void ClockworkBody(StorybookMesh b)
    {
        // Keep the five original pigment slots, including the village's material overrides.
        Vector3[] Base(float h,float r)=>Ring(P(0,h,0),r,r*.83f,10,PI/10);
        b.Loft(bark,new[]{Base(-.05f,.59f),Base(.12f,.62f),Base(.18f,.54f)},White);
        b.Loft(gold,new[]{Base(.13f,.61f),Base(.175f,.575f)},White);
        b.Loft(rock,new[]{Base(.17f,.52f),Base(.28f,.48f),Base(.55f,.29f),Base(.77f,.35f)},Hex("99afd1"));
        b.Loft(wood,new[]{Base(.65f,.35f),Base(.78f,.43f),Base(.83f,.32f)},White);
        b.Loft(gold,new[]{Base(.61f,.35f),Base(.65f,.365f)},White);
        b.Beam(bark,DialPoint(0,-.31f,-.18f),P(0,.52f,.065f),.135f,.16f,8);
        b.Beam(wood,DialPoint(0,0,-.17f),DialPoint(0,0,.03f),.65f,.72f,32);
        b.Beam(gold,DialPoint(0,0,.015f),DialPoint(0,0,.095f),.737f,.7f,32);
        b.Beam(rock,DialPoint(0,0,.093f),DialPoint(0,0,.105f),.633f,.605f,32);
        Moulding(b,gold,.42f,.432f,.112f,White,32);
        Moulding(b,gold,.555f,.565f,.112f,White,32);
        for(int i=0;i<24;i++)
        {
            float a=i*PI/12;
            b.Beam(i%2==0?glow:gold,Polar(i%2==0?.45f:.51f,a,.12f),Polar(.55f,a,.12f),i%2==0?.023f:.012f,.014f,4);
        }
        foreach(int s in new[]{-1,1})
        {
            b.Beam(bark,P(s*.29f,.38f,0),DialPoint(.79f*s,-.41f,0),.13f,.07f);
            b.Beam(wood,DialPoint(.79f*s,-.41f,0),DialPoint(.81f*s,0,0),.072f,.053f);
            b.Beam(gold,DialPoint(.64f*s,0,0),DialPoint(.88f*s,0,0),.102f,.063f,8);
        }
        b.Beam(gold,DialPoint(0,0,.144f),Polar(.38f,-.53f,.144f),.048f,.018f);
        b.Beam(gold,DialPoint(0,0,.15f),Polar(.285f,1.28f,.15f),.045f,.021f);
        b.Beam(glow,DialPoint(0,0,.155f),DialPoint(0,0,.196f),.079f,.048f,8);
        Jewel(b,gold,DialPoint(0,.73f,.02f),Vector3.right*.089f,DialTilt*Vector3.up*.14f,White);
        // Keep the footprint of the original clocks, lifts and final beacon.
        b.Scale(.785f);
    }

    static StorybookMesh ObservatoryDial(bool sun)
    {
        var b=new StorybookMesh();
        var enamel=Cel("Fabric");
        var star=Cel("Starlight");
        var brass=Cel("Metal");
        var fresh=Cel("Snow");
        var dark=Hex("252341");
        var edge=Hex(sun?"B34232":"235D8A");
        var light=Hex(sun?"FFB52E":"80ECFF");
        var pale=Hex(sun?"FFF1A3":"D3FFFF");
        var gilt=Hex("FFE19E");
        Vector3[] Base(float h,float radius)=>Ring(P(0,h,0),radius,radius*.84f,12,PI/12);
        b.Loft(enamel,new[]{Base(-.06f,.89f),Base(.13f,.87f),Base(.19f,.76f)},Hex("414060"));
        b.Loft(brass,new[]{Base(.138f,.861f),Base(.17f,.838f)},White);
        b.Loft(fresh,new[]{Base(.175f,.795f),Base(.23f,.74f),Base(.245f,.61f)},White);
        b.Loft(enamel,new[]{Base(.24f,.59f),Base(.34f,.54f),Base(.59f,.4f),Base(.82f,.47f)},edge);
        b.Loft(brass,new[]{Base(.287f,.597f),Base(.34f,.567f)},White);
        b.Loft(brass,new[]{Base(.60f,.422f),Base(.645f,.445f)},White);
        b.Loft(enamel,new[]{Base(.65f,.43f),Base(.70f,.47f),Base(.74f,.43f)},dark);
        b.Beam(brass,P(0,.63f,.18f),P(0,.89f,.18f),.19f,.17f,10);
        for(int i=0;i<12;i++)
        {
            float a=PI*i/6;
            var direction=P(Sin(a),0,.84f*Cos(a));
            b.Beam(brass,direction*.558f+Vector3.up*.34f,direction*.407f+Vector3.up*.61f,.019f,.012f,4);
        }

        // A solid tilted plate with a stepped rim and a reverse sunburst.
        void Plate(Material mat,float z,float end,float r,float r2)=>
            b.Beam(mat,DialPoint(0,0,z),DialPoint(0,0,end),r,r2,48,mat==enamel?dark:White);
        Plate(brass,-.195f,-.124f,.847f,.99f);
        Plate(enamel,-.208f,-.187f,.735f,.783f);
        Plate(brass,-.256f,-.207f,.16f,.245f);
        Plate(enamel,-.125f,.074f,1.015f,1.015f);
        Plate(brass,.073f,.142f,1.03f,.986f);
        for(int i=0;i<24;i++)
        {
            float a=i*PI/12;
            b.Beam(brass,Polar(.225f,a,-.212f),Polar(i%2==0?.67f:.48f,a,-.211f),.036f,.009f,4);
            if(i%2==1) b.Beam(star,Polar(.603f,a,-.226f),Polar(.684f,a,-.225f),.026f,.008f,4,light);
        }
        // Layered enamel with a dark horizon and 48 hand-cut indices.
        for(int i=0;i<48;i++)
        {
            float a=PI*i/24,c=PI*(i+1)/24;
            b.Face(enamel,DialNormal,White,DialPoint(0,0,.151f),Polar(.931f,a,.151f),Polar(.931f,c,.151f));
            b.PaintLast(Hex(sun?"9E3132":"225288"),dark,dark);
            var radial=DialTilt*P(Sin(a),Cos(a),0);
            var cross=DialTilt*P(Cos(a),-Sin(a),0);
            if(i%4==0)
            {
                Jewel(b,brass,Polar(.805f,a,.169f),cross*.041f,radial*.092f,White);
                if(i%12==0) Jewel(b,star,Polar(.805f,a,.198f),cross*.022f,radial*.053f,pale);
            }
            else b.Face(enamel,DialNormal,gilt,Polar(.847f,a-.012f,.165f),Polar(.847f,a+.012f,.165f),
                    Polar(.888f,a+.012f,.165f),Polar(.888f,a-.012f,.165f));
        }
        Moulding(b,brass,.906f,.923f,.16f,White);
        Moulding(b,brass,.687f,.706f,.16f,White);
        Moulding(b,enamel,.652f,.664f,.16f,gilt);
        for(int i=0;i<12;i++)
        {
            float a=PI*i/6;
            b.Beam(brass,Polar(.961f,a,.128f),Polar(.961f,a,.178f),.039f,.024f,8);
        }

        if(sun)
        {
            for(int i=0;i<16;i++)
            {
                float a=i*PI/8;
                var r=DialTilt*P(Sin(a),Cos(a),0);
                var w=DialTilt*P(Cos(a),-Sin(a),0);
                Jewel(b,star,Polar(i%2==0?.439f:.384f,a,.173f),w*(i%2==0?.072f:.042f),
                    r*(i%2==0?.189f:.104f),i%2==0?light:Hex("FA7428"));
            }
            Plate(star,.159f,.186f,.244f,.227f);
            for(int i=0;i<32;i++)
            {
                b.Face(star,DialNormal,White,DialPoint(0,0,.192f),Polar(.226f,i*PI/16,.192f),Polar(.226f,(i+1)*PI/16,.192f));
                b.PaintLast(pale,light,light);
            }
        }
        else
        {
            // Two arcs share their tips. No alpha mask or back plate covers the crescent.
            Vector3 Arc(float a,float r,float shift)=>DialPoint(r*Cos(a)+shift,r*Sin(a),.18f);
            float innerRadius=Sqrt(.515f*.515f-.22f*.22f+.14f*.14f);
            float outer=Acos(.22f/.515f),inner=Acos(-.14f/innerRadius);
            Vector3 Rim(float t)=>Arc(Lerp(outer,2*PI-outer,t),.515f,0);
            Vector3 Bite(float t)=>Arc(Lerp(inner,2*PI-inner,t),innerRadius,.36f);
            for(int i=0;i<28;i++)
            {
                float u=i/28f,v=(i+1)/28f;
                if(i==0) b.Face(star,DialNormal,pale,Rim(u),Rim(v),Bite(v));
                else if(i==27) b.Face(star,DialNormal,pale,Rim(u),Rim(v),Bite(u));
                else
                {
                    b.Face(star,DialNormal,White,Rim(u),Rim(v),Bite(v),Bite(u));
                    b.PaintLast(light,light,pale,pale);
                }
            }
            void Spark(float x,float y,float r)
            {
                var p=DialPoint(x,y,.19f);
                Jewel(b,star,p,Vector3.right*r*.2f,DialTilt*Vector3.up*r,pale);
                Jewel(b,star,p,DialTilt*Vector3.up*r*.2f,Vector3.right*r*.82f,pale);
            }
            Spark(.225f,.09f,.175f);Spark(.435f,-.145f,.079f);Spark(.416f,.301f,.049f);
        }

        // Curved yoke, axle caps and alignment jewel above noon.
        for(int s=-1;s<=1;s+=2)
        {
            Vector3 Joint(float t)=>DialPoint(s*(.29f+.89f*Sin(t*PI*.51f)),-1.23f+1.26f*t-.13f*Sin(PI*t),0);
            for(int j=0;j<6;j++)
            {
                var a=Joint(j/6f);var c=Joint((j+1)/6f);
                b.Beam(brass,a,c,.123f-.008f*j,.115f-.008f*j,8);
                b.Beam(enamel,a+DialNormal*.073f,c+DialNormal*.073f,.072f-.007f*j,.065f-.007f*j,6,edge);
            }
            b.Beam(brass,DialPoint(.982f*s,0,0),DialPoint(1.31f*s,0,0),.145f,.078f,10);
            b.Beam(star,DialPoint(1.31f*s,0,0),DialPoint(1.44f*s,0,0),.081f,.006f,8);
            b.Beam(brass,Joint(1),DialPoint(1.11f*s,.38f,0),.09f,.012f,6);
            b.Beam(brass,DialPoint(.342f*s,.953f,.045f),DialPoint(0,1.123f,.045f),.034f,.064f,6);
            for(int j=0;j<5;j++)
            {
                float a=s*(.38f+j*.124f);
                var p=Polar(1.018f,a,.007f);
                b.Loft(fresh,new[]{Ring(p,.117f,.147f,8),Ring(p+Vector3.up*.053f,.096f,.12f,8),
                    Ring(p+Vector3.up*(.074f+.013f*Cos(j*5)),.051f,.071f,8)},White);
            }
        }
        Jewel(b,brass,DialPoint(0,1.086f,.11f),Vector3.right*.143f,DialTilt*Vector3.up*.246f,White);
        Jewel(b,star,DialPoint(0,1.1f,.146f),Vector3.right*.082f,DialTilt*Vector3.up*.153f,light);

        // A compass set flush into the snow. The foot of the dial hides the inner edges.
        for(int j=0;j<48;j++)
        {
            float a=j*PI/24, c=(j+1)*PI/24;
            Vector3 Floor(float r,float angle,float y)=>P(r*Sin(angle),y,r*Cos(angle));
            void Course(float r,float outer,float y,Material m,Color color,float gap)
            {
                b.Face(m,Vector3.up,color,Floor(r,a+gap,y),Floor(outer,a+gap,y),
                    Floor(outer,c-gap,y),Floor(r,c-gap,y));
            }
            Course(.64f,1.51f,.032f,enamel,Hex(j%2==0?"505773":"5A607F"),.002f);
            Course(1.32f,1.353f,.035f,brass,White,0);
            Course(1.46f,1.48f,.035f,brass,White,0);
            if(j%3==0)
            {
                b.Face(enamel,Vector3.up,gilt,Floor(.854f,a-.098f,.038f),
                    Floor(1.27f,a,.038f),Floor(.854f,a+.098f,.038f));
                b.Face(star,Vector3.up,light,Floor(1.38f,a-.024f,.038f),
                    Floor(j%12==0?1.82f:1.55f,a,.038f),Floor(1.38f,a+.024f,.038f));
            }
        }
        return b;
    }

    static StorybookMesh Gnomon()
    {
        var b=new StorybookMesh();
        var metal=Cel("Metal");
        var bright=Cel("Starlight");
        var dark=Cel("Bark");
        // Projecting triangular blade. Its narrow edge leaves the central seal readable.
        var tip=P(0,.84f,0);
        var pin=P(0,.012f,-.34f);
        var foot=P(0,.012f,0);
        Vector3 width=P(.022f,0,0);
        foreach(int s in new[]{-1,1})
            b.Face(metal,Vector3.right*s,White,tip,foot+width*s,pin+width*s);
        b.Face(dark,Vector3.back,White,pin-width,tip,pin+width);
        b.Face(metal,Vector3.down,White,pin-width,pin+width,foot+width,foot-width);
        b.Beam(metal,pin,tip,.023f,.011f,5);
        b.Beam(metal,Vector3.forward*.03f,Vector3.back*.32f,.091f,.059f,10);
        b.Beam(bright,Vector3.back*.32f,Vector3.back*.395f,.057f,.009f,8);
        b.Beam(dark,Vector3.zero,Vector3.down*.31f,.041f,.018f);
        b.Beam(metal,P(0,-.275f,0),P(0,-.37f,0),.072f,.019f);
        b.Beam(bright,P(0,.742f,0),P(0,.842f,0),.068f,.012f,4);
        return b;
    }

    // Update the loaded vertex buffers as well as the asset. CopySerialized alone
    // can leave an already visible clock drawing its previous geometry.
    static Mesh DialAsset(string name,StorybookMesh source)
    {
        string path=Dir+name+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(!mesh) return Asset(source.Bake(name),path);
        source.Bake(name,mesh);
        EditorUtility.SetDirty(mesh);
        return mesh;
    }

    // The joint in the paving points north to the archive. Keep the centre walkable.
    static void PaveCourt(Transform court)
    {
        var b=new StorybookMesh();
        var slate=Cel("Fabric");
        var trim=Cel("Metal");
        var frost=Cel("Snow");
        var glowStone=Cel("Starlight");
        var tint=Hex("393853");
        var wash=Hex("66658B");
        const int n=48;
        Vector3 Edge(int i,float r,float y)
        {
            float a=2*PI*i/n;
            return P(Sin(a)*5.35f*r,y,Cos(a)*2.63f*r);
        }
        for(int i=0;i<n;i++)
        {
            var a=Edge(i,.92f,.017f);
            var c=Edge(i+1,.92f,.017f);
            b.Face(slate,Vector3.up,tint,P(0,.017f,0),a,c);
            b.PaintLast(Hex("515174"),tint,tint);
            b.Face(slate,Vector3.up,i%2==0?wash:Hex("58597D"),a,c,Edge(i+1,1,.017f),Edge(i,1,.017f));
            b.Face(trim,Vector3.up,White,Edge(i,.919f,.021f),Edge(i,.93f,.021f),
                Edge(i+1,.93f,.021f),Edge(i+1,.919f,.021f));
            if(i%3==0)
            {
                var point=Edge(i,.972f,.023f);
                var w=(Edge(i+1,.97f,.023f)-point).normalized*.082f;
                b.Face(trim,Vector3.up,White,point-w,Edge(i,.94f,.023f),point+w,Edge(i,1,.023f));
            }
        }
        for(int j=0;j<8;j++)
        {
            float a=j*PI/4;
            var along=P(Sin(a),0,Cos(a));
            var right=P(Cos(a),0,-Sin(a));
            float length=j==0?2.36f:j==4?1.62f:j%2==0?.93f:.62f;
            var p=Vector3.up*.03f;
            b.Face(trim,Vector3.up,White,p,p+along*length,p+right*.13f+along*.218f);
            b.Face(slate,Vector3.up,Hex("FFE6A5"),p,p+along*length,p-right*.13f+along*.218f);
        }
        foreach(int s in new[]{-1,1})
        {
            // Snow stays behind the plinths, clear of the brass floor markings.
            for(int j=0;j<7;j++)
            {
                float a=.56f+j*.225f;
                var p=P(s*5.39f*Sin(a),-.038f,2.77f*Cos(a));
                float r=.56f+.17f*Sin(j*2.7f+s);
                b.Shell(frost,new[]{(Ring(p,r,r*.79f,10),Hex("BCCBF4")),
                    (Ring(p+Vector3.up*r*.28f,r*.78f,r*.67f,10),White),
                    (Ring(p+Vector3.up*r*.46f,r*.47f,r*.38f,10),White)},top:p+Vector3.up*r*.54f);
            }
            // Small copper guide lamps on the far edge echo the two seals.
            for(int i=0;i<2;i++)
            {
                var p=i==0?P(s*2.56f,.03f,2.26f):P(s*4.77f,.02f,1.14f);
                var light=Hex(s<0?"9DFFFF":"FFD173");
                Vector3[] Tier(float y,float r)=>Ring(p+Vector3.up*y,r,r,8,PI/8);
                b.Loft(slate,new[]{Tier(-.06f,.285f),Tier(.31f,.216f),Tier(.46f,.258f)},tint);
                b.Loft(trim,new[]{Tier(.42f,.27f),Tier(.49f,.286f)},White);
                b.Loft(glowStone,new[]{Tier(.49f,.18f),Tier(.85f,.22f)},light);
                b.Loft(trim,new[]{Tier(.85f,.312f),Tier(.899f,.328f),Tier(1.09f,.07f)},White);
                b.Loft(frost,new[]{Tier(.921f,.314f),Tier(1.081f,.119f),Tier(1.117f,.031f)},White);
                for(int k=0;k<4;k++)
                {
                    float a=PI*.5f*(k+.5f);
                    var v=P(Cos(a),0,Sin(a));
                    b.Beam(trim,p+v*.176f+Vector3.up*.49f,p+v*.222f+Vector3.up*.85f,.022f,.016f,5);
                }
            }
        }
        const string label="Meridian court";
        var ground=court.Find(label);
        if(!ground)
        {
            ground=new GameObject(label).transform;
            ground.SetParent(court,false);
            ground.gameObject.AddComponent<MeshFilter>();
            ground.gameObject.AddComponent<MeshRenderer>();
            foreach(int s in new[]{-1,1})
            {
                Solid(ground,P(s*2.56f,.48f,2.26f),P(.415f,.96f,.415f));
                Solid(ground,P(s*4.77f,.48f,1.14f),P(.415f,.96f,.415f));
                var lamp=new GameObject("Reflected light").transform;
                lamp.SetParent(ground,false);
                lamp.localPosition=P(s*2.52f,1.06f,1.97f);
                LightAt(lamp,Hex(s<0?"61BEFF":"FF9D43"),2.45f,3.8f);
            }
        }
        ground.localPosition=P(16.5f,0,76);
        ground.GetComponent<MeshFilter>().sharedMesh=DialAsset(label,b);
        ground.GetComponent<MeshRenderer>().sharedMaterials=b.materials.ToArray();
    }

    static void FitDials(Transform court)
    {
        Palette();
        PaveCourt(court);
        var needle=Gnomon();
        var handMesh=DialAsset("Brass gnomon",needle);
        foreach(bool sun in new[]{false,true})
        {
            var t=court.Find(sun?"sun-dial":"dial");
            var target=t.GetComponent<SupplyTarget>();
            var housing=ObservatoryDial(sun);
            string label=sun?"Solstice sun":"Solstice moon";
            var filter=t.GetComponent<MeshFilter>();
            var renderer=t.GetComponent<MeshRenderer>();
            filter.sharedMesh=DialAsset(label,housing);
            renderer.sharedMaterials=housing.materials.ToArray();
            if(PrefabUtility.IsPartOfPrefabInstance(t))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(filter);
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
            var dial=t.GetComponent<CelestialDial>();
            if(!dial)
            {
                dial=t.gameObject.AddComponent<CelestialDial>();
                var hand=new GameObject("Gnomon").transform;
                hand.SetParent(t,false);
                hand.gameObject.AddComponent<MeshFilter>();
                hand.gameObject.AddComponent<MeshRenderer>();
                dial.pointer=hand;
                Solid(t,P(0,1.31f,0),P(2.07f,2.62f,.56f));
            }
            var pointer=dial.pointer;
            pointer.GetComponent<MeshFilter>().sharedMesh=handMesh;
            target.focusRenderer=pointer.GetComponent<MeshRenderer>();
            target.focusRenderer.sharedMaterials=needle.materials.ToArray();
            target.interactionOffset=DialPoint(0,0,.255f);
            target.promptHeight=1.36f;
            pointer.localPosition=target.interactionOffset;
            dial.mount=DialTilt;
            dial.rest=sun?-117:113;
            dial.face=renderer;
            dial.lightSlot=housing.materials.IndexOf(Cel("Starlight"));
            pointer.localRotation=dial.mount*Quaternion.AngleAxis(dial.rest,Vector3.forward);
        }
    }

    [MenuItem("TECHIN/World/Refit workshop dials")]
    static void RefitDials()
    {
        if(EditorApplication.isPlaying) throw new InvalidOperationException("Leave play mode first.");
        var shared=new StorybookMesh();
        ClockworkBody(shared);
        var slots=AssetDatabase.LoadAssetAtPath<GameObject>(Dir+"Clockwork.prefab").GetComponent<Renderer>().sharedMaterials;
        if(!System.Linq.Enumerable.SequenceEqual(slots,shared.materials))
            throw new InvalidOperationException("Check the clockwork pigment order.");
        DialAsset("Clockwork",shared);
        const string path=Dir+"04 Clockmakers Court.prefab";
        var court=PrefabUtility.LoadPrefabContents(path);
        try
        {
            FitDials(court.transform);
            PrefabUtility.SaveAsPrefabAsset(court,path,out var ok);
            if(!ok) throw new InvalidOperationException(path);
        }
        finally { PrefabUtility.UnloadPrefabContents(court); }
        AssetDatabase.SaveAssets();
    }
}
