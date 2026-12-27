using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static UnityEngine.Mathf;
using UnityEngine.Rendering;
using static StorybookMesh;

using System.Collections.Generic;

// Bake facets into one mesh per prop. A submesh is shared by every face using the same pigment.
internal sealed class StorybookMesh
{
    internal readonly List<Material> materials = new();
    readonly List<List<int>> faces = new();
    readonly List<Vector3> vertices = new();
    readonly List<Color> colors = new();
    internal static readonly Color White = Color.white;
    internal void Face(Material m, Vector3 normal, Color tint, params Vector3[] points)
    {
        int sub = materials.IndexOf(m);
        if (sub < 0) { sub=materials.Count; materials.Add(m); faces.Add(new List<int>()); }
        bool flip=Vector3.Dot(Vector3.Cross(points[1]-points[0],points[2]-points[0]),normal)<0;
        int offset=vertices.Count;
        foreach (var p in points) { vertices.Add(p); colors.Add(tint.linear); }
        for(int i=1;i<points.Length-1;i++)
        {
            faces[sub].Add(offset); faces[sub].Add(offset+(flip?i+1:i)); faces[sub].Add(offset+(flip?i:i+1));
        }
    }

    internal void Loft(Material m, Vector3[][] rings, Color tint, float variation=.04f)
    {
        int n=rings[0].Length;
        for(int j=1;j<rings.Length;j++)
        {
            Vector3 center=Vector3.zero;
            foreach(var p in rings[j-1]) center+=p/n;
            for(int i=0;i<n;i++)
            {
                int k=(i+1)%n;
                var a=rings[j-1][i]; var b=rings[j-1][k];
                var outwards=(a+b)*.5f-center; outwards.y=0;
                var shade=tint*(1-variation*(.5f+.5f*Mathf.Sin(3.1f*i+j)));
                Face(m,outwards,shade,a,rings[j][i],rings[j][k],b);
            }
        }
        Face(m,Vector3.down,tint,rings[0]); Face(m,Vector3.up,tint,rings[rings.Length-1]);
    }

    // Share vertices along a curved surface. Keep adjoining materials separate at a hard lip.
    // Rings run counterclockwise in XZ, from the bottom of the shape to the crown.
    internal void Shell(Material material, (Vector3[] points, Color tint)[] rings,
        Vector3? bottom=null, Vector3? top=null)
    {
        int sub=materials.IndexOf(material);
        if(sub<0) { sub=materials.Count; materials.Add(material); faces.Add(new List<int>()); }
        var indices=faces[sub];
        int start=vertices.Count, n=rings[0].points.Length;
        void Tri(int a,int b,int c) { indices.Add(a); indices.Add(b); indices.Add(c); }
        foreach(var ring in rings)
        {
            if(ring.points.Length!=n) throw new ArgumentException("Mismatched surface rings");
            var tint=ring.tint.linear;
            for(int j=0;j<n;j++)
            {
                vertices.Add(ring.points[j]);
                colors.Add(tint);
            }
        }
        for(int layer=1;layer<rings.Length;layer++)
        {
            int row=start+(layer-1)*n;
            for(int i=0;i<n;i++)
            {
                int a=row+i, next=row+(i+1)%n;
                Tri(a,a+n,next); Tri(next,a+n,next+n);
            }
        }
        void Fan(int row,Vector3 centre,Color tint,bool above)
        {
            int end=vertices.Count;
            vertices.Add(centre); colors.Add(tint.linear);
            for(int i=0;i<n;i++)
            {
                int a=row+i, next=row+(i+1)%n;
                if(above) Tri(end,next,a); else Tri(end,a,next);
            }
        }
        if(bottom.HasValue) Fan(start,bottom.Value,rings[0].tint,false);
        if(top.HasValue) Fan(start+(rings.Length-1)*n,top.Value,rings[rings.Length-1].tint,true);
    }

    internal static Vector3[] Ring(Vector3 center,float rx,float rz,int n,float angle=0)
    {
        var ring=new Vector3[n];
        for(int i=0;i<n;i++)
        {
            float a=angle+2*Mathf.PI*i/n;
            ring[i]=center+new Vector3(Mathf.Cos(a)*rx,0,Mathf.Sin(a)*rz);
        }
        return ring;
    }

    internal void Beam(Material mat,Vector3 start,Vector3 end,float r,float top,int sides=6,Color? tint=null)
    {
        var rotation=Quaternion.FromToRotation(Vector3.up,end-start);
        var a=Ring(Vector3.zero,r,r,sides,Mathf.PI/4); var b=Ring(Vector3.zero,top,top,sides,Mathf.PI/4);
        for(int i=0;i<sides;i++){a[i]=start+rotation*a[i]; b[i]=end+rotation*b[i];}
        for(int i=0;i<sides;i++)
        {
            int k=(i+1)%sides; Face(mat,(a[i]+a[k])*.5f-start,tint??White,a[i],b[i],b[k],a[k]);
        }
        Face(mat,start-end,tint??White,a); Face(mat,end-start,tint??White,b);
    }

    internal void Box(Material m,Vector3 center,Vector3 size,Color? tint=null)
    {
        Vector3 u=Vector3.up*size.y/2, x=Vector3.right*size.x/2,z=Vector3.forward*size.z/2;
        Vector3[] Lower(Vector3 c)=>new[]{c-x-z,c+x-z,c+x+z,c-x+z};
        Loft(m,new[]{Lower(center-u),Lower(center+u)},tint??White);
    }

    internal void Scale(float scale)
    {
        for(int i=0;i<vertices.Count;i++) vertices[i]*=scale;
    }

    internal void PaintLast(params Color[] values)
    {
        for(int i=0;i<values.Length;i++)colors[colors.Count-values.Length+i]=values[i].linear;
    }
    internal Mesh Bake(string name,Mesh mesh=null)
    {
        if(mesh) mesh.Clear(false);
        else mesh=new Mesh{name=name};
        mesh.subMeshCount=materials.Count;
        mesh.SetVertices(vertices); mesh.SetColors(colors);
        for(int i=0;i<faces.Count;i++) mesh.SetTriangles(faces[i],i);
        mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }
}

internal static partial class StorybookGrove
{
    const string Dir="Assets/Storybook/";
    const string ScenePath="Assets/Scenes/LanternGrove.unity";
    static Material snow,ice,rock,wood,bark,leaf,red,gold,glass,magic;
    static Transform stage;
    static Vector3 P(float x,float y,float z)=>new(x,y,z);
    static Color C(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}

    static T Save<T>(T asset,string path) where T : UnityEngine.Object
    {
        asset.name=System.IO.Path.GetFileNameWithoutExtension(path);
        var existing=AssetDatabase.LoadAssetAtPath<T>(path);
        if(!existing){AssetDatabase.CreateAsset(asset,path);return asset;}
        EditorUtility.CopySerialized(asset,existing);
        EditorUtility.SetDirty(existing);
        UnityEngine.Object.DestroyImmediate(asset);
        return existing;
    }

    static Material Pigment(string name,string rgb,string shadow,float glow)
    {
        var m=new Material(Shader.Find("TECHIN/Storybook/Painted surface")){name=name,enableInstancing=true};
        m.SetColor("_BaseColor",C(rgb));m.SetColor("_Shade",C(shadow));
        m.SetFloat("_Glow",glow);
        return Save(m,Dir+name+".mat");
    }

    static GameObject Asset(string name,StorybookMesh brush,Action<GameObject> configure=null)
    {
        var mesh=brush.Bake(name);
        mesh=Save(mesh,Dir+name+".asset");
        var root=new GameObject(name);
        root.AddComponent<MeshFilter>().sharedMesh=mesh;
        root.AddComponent<MeshRenderer>().sharedMaterials=brush.materials.ToArray();
        configure?.Invoke(root);
        var prefab=PrefabUtility.SaveAsPrefabAsset(root,Dir+name+".prefab");
        UnityEngine.Object.DestroyImmediate(root);return prefab;
    }

    static void ColliderBox(GameObject root,Vector3 c,Vector3 size)
    {var box=root.AddComponent<BoxCollider>();box.center=c;box.size=size;}

    static GameObject Fir()
    {
        return Asset("Quill spruce",FirMesh(),g=>{var c=g.AddComponent<CapsuleCollider>();c.center=P(0,1.3f,0);c.height=2.6f;c.radius=.27f;});
    }

    static StorybookMesh StoneMesh(bool bank)
    {
        var b=new StorybookMesh();
        Vector3[] Level(float y,float rx,float rz,float shift,float twist)
        {
            var ring=Ring(P(shift,y,.08f*y),rx,rz,bank?9:13,twist);
            for(int i=0;i<ring.Length;i++)
                ring[i].y+=Mathf.Sin(i*2.18f)*.13f*(.92f-y);
            return ring;
        }
        var foot=Level(-.13f,1.22f,.84f,0,0);
        var rim=Level(.42f,1.03f,.73f,-.076f,.07f);
        var cap=Level(.645f,bank?.81f:1.04f,.68f,-.038f,.11f);
        var crest=Level(.837f,.51f,.35f,.078f,.16f);
        var tip=P(.11f,.88f,.085f);
        if(bank)
            b.Shell(snow,new[]{(foot,C("99b8dc")),(rim,C("d4e4fb")),(cap,C("eef6ff")),(crest,White)},top:tip);
        else
        {
            b.Shell(rock,new[]{(foot,C("635c93")),(Level(.215f,1.157f,.803f,-.018f,.026f),C("aca3cb")),
                (rim,C("e1e2f5"))});
            b.Shell(snow,new[]{(rim,C("a4bfed")),(cap,C("edf8ff")),(crest,White)},top:tip);
        }
        return b;
    }
    static GameObject Stone(bool bank) =>
        Asset(bank?"Wind pillow":"Snowcap boulder",StoneMesh(bank),g=>{if(bank) Atlas.FitPropCollision(g.transform); else ColliderBox(g,P(0,.27f,0),P(1.7f,.65f,1));});

    static GameObject Fence()
    {
        var b=new StorybookMesh();
        for(int i=0;i<2;i++)
        {
            float x=i*2-1;
            b.Beam(bark,P(x,0,0),P(x+.08f,1.22f,0),.14f,.10f);
            b.Beam(snow,P(x+.08f,1.18f,0),P(x+.08f,1.28f,0),.13f,.07f);
        }
        for(int i=0;i<2;i++){float y=.38f+i*.53f;b.Beam(wood,P(-1.06f,y,0),P(1.08f,y+.08f,0),.095f,.08f);}
        b.Beam(snow,P(-1.03f,1.0f,0),P(1.05f,1.07f,0),.062f,.054f);
        return Asset("Split rail",b,g=>ColliderBox(g,P(0,.55f,0),P(2.15f,1.1f,.18f)));
    }

    static StorybookMesh LanternMesh()
    {
        var b=new StorybookMesh();
        b.Beam(bark,P(0,0,0),P(-.13f,2.4f,0),.13f,.095f);
        b.Beam(wood,P(-.14f,2.38f,0),P(.67f,2.55f,0),.10f,.075f);
        b.Beam(wood,P(-.1f,1.9f,0),P(.38f,2.46f,0),.055f,.05f);
        b.Beam(gold,P(.50f,2.5f,0),P(.5f,2.19f,0),.023f,.02f);
        var c=P(.50f,0,0);
        Vector3[] R(float y,float r)=>Ring(c+Vector3.up*y,r,r,4,Mathf.PI/4);
        b.Loft(wood,new[]{R(2.02f,.35f),R(2.24f,.065f)},White);
        b.Loft(glass,new[]{R(1.62f,.14f),R(2.02f,.246f)},White);
        b.Loft(gold,new[]{R(1.54f,.07f),R(1.63f,.2f)},White);
        for(int i=0;i<4;i++) b.Beam(bark,R(1.62f,.17f)[i],R(2.02f,.255f)[i],.023f,.024f);
        // Metal hood and turned, iron-bound timber foot.
        b.Loft(glass,new[]{R(1.76f,.19f),R(1.92f,.236f)},C("ffdc9b"));
        b.Loft(wood,new[]{R(2.04f,.36f),R(2.11f,.30f)},C("5b4545"));
        b.Beam(bark,P(-.11f,2.1f,0),P(-.13f,2.3f,0),.13f,.13f,8);
        b.Beam(gold,P(-.12f,2.12f,0),P(-.12f,2.15f,0),.135f,.135f,8);
        b.Beam(bark,P(0,0,0),P(-.025f,.52f,0),.176f,.152f,8);
        b.Beam(gold,P(-.025f,.49f,0),P(-.025f,.55f,0),.162f,.163f,8);
        b.Beam(bark,P(.5f,1.56f,0),P(.5f,1.43f,0),.067f,.018f);
        return b;
    }
    static GameObject Lantern()
    {
        return Asset("Wayfarer lantern",LanternMesh(),g=>ColliderBox(g,P(0,1.1f,0),P(.23f,2.2f,.23f)));
    }

    [MenuItem("TECHIN/Art/Refresh waystar")]
    static void RefreshWaystar()
    {
        magic=AssetDatabase.LoadAssetAtPath<Material>(Dir+"Verdigris starfire.mat");
        gold=AssetDatabase.LoadAssetAtPath<Material>(Dir+"Old gold.mat");
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Dir+"Waystar splinter.asset");
        Splinter().Bake(mesh.name,mesh);
        EditorUtility.SetDirty(mesh);
        AssetDatabase.SaveAssets();
    }

    static StorybookMesh Splinter()
    {
        var b=new StorybookMesh();
        // Twinned facets set between two broken meridians. Keep the centre on the focus point.
        var hub=P(0,.633f,0);
        for(int i=0;i<8;i++)
        {
            float a=i*PI/4;
            Vector3 Reach(float angle,float r)=>hub+P(Cos(angle),Sin(angle),0)*r;
            var tip=Reach(a,i%2==1?.186f:i%4==0?.318f:i==2?.528f:.489f);
            var left=Reach(a-PI/8,.124f);
            var right=Reach(a+PI/8,.124f);
            for(int side=-1;side<=1;side+=2)
            {
                var n=Vector3.forward*side;
                var crown=hub+n*.169f;
                b.Face(magic,n,White,crown,left,tip);
                b.PaintLast(White,C("67adeb"),C("e6ffff"));
                b.Face(magic,n,White,crown,tip,right);
                b.PaintLast(White,C("dbfff2"),C("97cfff"));
            }
        }
        for(int half=0;half<2;half++)
        {
            Vector3 Arc(int j)
            {
                float a=half*PI+(j-7)*.177f;
                return hub+P(.356f*Cos(a),.391f*Sin(a),.085f*Sin(a*2));
            }
            for(int j=0;j<14;j++)
            {
                var p=Arc(j);
                b.Beam(gold,p,Arc(j+1),.018f,.018f,6);
                if(j%2==1) b.Beam(gold,p,hub+(p-hub)*(j==7?1.31f:1.123f),.034f,.003f,5);
            }
            for(int j=0;j<=14;j+=14)
                b.Shell(gold,new[]{(Ring(Arc(j),.046f,.046f,6),White)},
                    Arc(j)-Vector3.up*.053f,Arc(j)+Vector3.up*.053f);
        }
        return b;
    }

    static GameObject Shard()
    {
        var b=Splinter();
        return Asset("Waystar splinter",b,g=>{var s=g.AddComponent<SupplyTarget>();s.itemId="shard";
            s.interactionOffset = Vector3.up * .62f; s.focusRenderer=g.GetComponent<Renderer>();});
    }


    const float front=-1.52f;
    // The soffit, gables and decorative timber follow the same bent roof.
    static Vector3 Roof(int side,float u,float z)
    {
        float lift=.22f*Mathf.Pow(Mathf.Abs(z)/2.05f,3);
        return P(side*u*2.53f,4.56f-2.95f*u+u*u+lift*(1+.55f*u),z);
    }

    static void CabinRoof(StorybookMesh b)
    {
        var top=Vector3.up*.235f;
        var lip=Vector3.up*.115f;
        void Edge(Vector3 a,Vector3 c,Vector3 normal,Color tint)
        {
            b.Face(wood,normal,White,a,a+lip,c+lip,c);
            b.Face(snow,normal,tint,a+lip,a+top,c+top,c+lip);
        }
        // Meet the roof on its actual grid lines, including the kicked-up ends.
        Vector3 Seat(Vector3 p)=>P(p.x,2.51f,p.z);
        foreach(int s in new[]{-1,1})
        for(int band=0;band<5;band++)for(int row=0;row<8;row++)
        {
            float u=band/5f,v=(band+1)/5f,z=(row-4)*.5125f,zz=(row-3)*.5125f;
            Vector3 a=Roof(s,u,z),c=Roof(s,v,z),d=Roof(s,v,zz),e=Roof(s,u,zz);
            var tint=Color.Lerp(Color.white,C("cdd9f0"),.18f+.13f*Mathf.Sin(band+row));
            b.Face(bark,Vector3.down,White,a,c,d,e);
            b.Face(snow,Vector3.up,tint,a+top,c+top,d+top,e+top);
            if(row==0)
            {
                Edge(a,c,Vector3.back,tint);
                b.Beam(red,a+Vector3.back*.035f,c+Vector3.back*.035f,.09f,.095f);
            }
            if(row==7) Edge(e,d,Vector3.forward,tint);
            if(band==4)
            {
                Edge(c,d,Vector3.right*s,tint);
                if(row>=1 && row<=6) b.Face(wood,Vector3.right*s,White,Seat(a),a,e,Seat(e));
            }
            else if(row==0 || row==7)
            {
                var left=row==0 ? e : a;
                var right=row==0 ? d : c;
                b.Face(red,row==0 ? Vector3.back : Vector3.forward,White,Seat(left),left,right,Seat(right));
            }
            if(s==1 && band==0)
                b.Beam(gold,a+top,e+top,.068f,.068f);
        }
    }

    // Each tread doubles as its own collider. The landing meets the floor at z = -1.55.
    static readonly (Vector3 center,Vector3 size)[] CabinSteps={
        (P(0,.04f,-2.615f),P(1.70f,.08f,.35f)),
        (P(0,.08f,-2.265f),P(1.58f,.16f,.35f)),
        (P(0,.12f,-1.82f),P(1.46f,.24f,.54f))
    };

    static void AddCabinSteps(GameObject root)
    {
        foreach(var step in CabinSteps) ColliderBox(root,step.center,step.size);
    }

    // The orbit arm must clear overhanging trim without narrowing the walkable doorway.
    static void AddCabinCameraBounds(GameObject root)
    {
        root.AddComponent<CameraObstacle>();
        void Guard(Vector3 center,Vector3 size)
        {
            var box=root.AddComponent<BoxCollider>();
            box.center=center;
            box.size=size;
            box.isTrigger=true;
        }
        Guard(P(0,3.8f,0),P(5.1f,2.52f,4.32f)); // eaves and attic
        Guard(P(0,2.24f,-1.8f),P(1.48f,.65f,.52f)); // carved lintel and hanging garland
        foreach(int side in new[]{-1,1})
            Guard(P(side*1.27f,1.37f,-1.73f),P(1.5f,2.31f,.37f));
    }

    static StorybookMesh CabinMesh()
    {
        var b=new StorybookMesh();
        void Box(Material m,float x,float y,float z,float w,float h,float d)=>b.Box(m,P(x,y,z),P(w,h,d));
        Box(rock,0,.12f,0,4,.24f,3.1f);
        Box(wood,0,1.35f,1.48f,3.95f,2.4f,.18f);
        foreach(int s in new[]{-1,1})
        {
            Box(wood,s*1.93f,1.36f,0,.18f,2.5f,3.1f);
            Box(red,s*1.25f,1.35f,front,1.45f,2.43f,.16f);
            b.Beam(bark,P(s*1.89f,.15f,front-.10f),P(s*1.97f,2.75f,front-.10f),.14f,.12f,5);
            b.Beam(wood,P(s*.57f,.17f,front-.13f),P(s*.57f,2.2f,front-.13f),.10f,.095f);
            Box(bark,s*1.25f,1.40f,-1.64f,.96f,1.16f,.12f);
            Box(glass,s*1.25f,1.41f,-1.72f,.73f,.90f,.05f);
            Box(wood,s*1.25f,1.41f,-1.76f,.062f,.91f,.035f);
            Box(wood,s*1.25f,1.46f,-1.76f,.75f,.06f,.035f);
            Box(snow,s*1.25f,.89f,-1.74f,1.03f,.085f,.28f);
            Box(bark,s*1.25f,2.04f,-1.73f,1.05f,.09f,.27f);
            Box(glass,s*2.045f,1.45f,.12f,.04f,1.03f,.91f);
            Box(wood,s*2.08f,1.45f,.12f,.06f,1.12f,.075f);
            Box(wood,s*2.08f,1.45f,.12f,.06f,.07f,.99f);
        }
        foreach(float z in new[]{-1.62f,1.62f})
            b.Beam(bark,P(-2.04f,2.56f,z),P(2.04f,2.56f,z),.12f,.12f);
        Box(bark,0,2.28f,front,1.08f,.55f,.15f);
        // Amber diamond and gold chevrons set into the front gable.
        b.Face(glass,Vector3.back,White,P(0,2.84f,-1.57f),P(.32f,3.23f,-1.57f),P(0,3.68f,-1.57f),P(-.32f,3.23f,-1.57f));
        for(int s=-1;s<=1;s+=2)
        {
            b.Beam(gold,P(0,3.83f,-1.63f),P(s*.5f,3.22f,-1.63f),.037f,.037f);
            b.Beam(gold,P(s*.50f,3.22f,-1.63f),P(s*.72f,3.36f,-1.63f),.037f,.025f);
        }
        CabinRoof(b);
        for(int side=-1;side<=1;side+=2)
        {
            Vector3 basePoint=Roof(1,0,-2.05f)+Vector3.up*.235f;
            b.Beam(gold,basePoint,basePoint+P(.21f*side,.23f,-.04f),.049f,.035f);
            b.Beam(gold,basePoint+P(.21f*side,.23f,-.04f),basePoint+P(.18f*side,.44f,-.06f),.035f,.009f);
        }
        Box(rock,1.02f,4.22f,.72f,.55f,1.72f,.59f);
        Box(red,1.02f,5.04f,.72f,.72f,.18f,.76f);
        Box(snow,1.02f,5.17f,.72f,.78f,.11f,.8f);
        Box(bark,1.02f,5.24f,.72f,.36f,.04f,.36f);
        foreach(var step in CabinSteps) b.Box(rock,step.center,step.size);
        Joinery(b);
        return b;
    }
    static GameObject Cabin()
    {
        return Asset("Gilt gable refuge",CabinMesh(),g=>{
            ColliderBox(g,P(-1.93f,1.35f,0),P(.18f,2.7f,3.1f));ColliderBox(g,P(1.93f,1.35f,0),P(.18f,2.7f,3.1f));
            ColliderBox(g,P(0,1.35f,1.48f),P(4,2.7f,.18f));
            foreach(int s in new[]{-1,1})ColliderBox(g,P(s*1.25f,1.35f,front),P(1.45f,2.7f,.18f));
            ColliderBox(g,P(0,.12f,0),P(3.9f,.24f,3.1f));
            AddCabinSteps(g);
            AddCabinCameraBounds(g);
            var room=new GameObject("Sheltered interior");room.transform.SetParent(g.transform,false);
            room.transform.localPosition=Vector3.up*1.3f;room.AddComponent<WinterShelter>().size=P(3.8f,2.8f,2.95f);
        });
    }

    static float Creek(float z)=>-5.8f+1.7f*Mathf.Sin(z*.29f)+.55f*Mathf.Sin(z*.59f);
    static float Height(float x,float z)
    {
        float shore=Mathf.SmoothStep(0,1,Mathf.Clamp01((Mathf.Abs(x-Creek(z))-1.12f)/1.18f));
        float rolls=.22f+.19f*Mathf.Sin(.53f*x+.17f*z)+.15f*Mathf.Sin(.75f*z-.2f*x);
        return Mathf.Lerp(-.44f,rolls,shore);
    }
    static void Ground()
    {
        var b=new StorybookMesh();
        for(int z=-26;z<33;z++)for(int x=-31;x<32;x++)
        {
            Vector3 A(int xx,int zz)=>P(xx,Height(xx,zz),zz);
            Color Wash(Vector3 p)
            {
                float pathX=1.2f+Mathf.Sin((p.z+1)*.52f)*1.25f;
                float path=Mathf.Exp(-Mathf.Pow((p.x-pathX)/1.2f,2))*Mathf.Clamp01((4-p.z)*.6f);
                float lamp=Mathf.Exp(-((p.x+.9f)*(p.x+.9f)+(p.z-.2f)*(p.z-.2f))*.9f);
                float porch=Mathf.Exp(-((p.x-2)*(p.x-2)+(p.z-1)*(p.z-1))*.22f);
                Color shade=Color.Lerp(C("dee8fe"),C("acc6ee"),path*.8f);
                return Color.Lerp(shade,C("ffe0a5"),Mathf.Clamp01(porch*.85f+lamp*.65f));
            }
            var p0=A(x,z);var p1=A(x,z+1);var p2=A(x+1,z+1);var p3=A(x+1,z);
            b.Face(snow,Vector3.up,White,p0,p1,p2,p3);
            b.PaintLast(Wash(p0),Wash(p1),Wash(p2),Wash(p3));
        }
        for(int i=-52;i<66;i++)
        {
            float z=i*.5f,zz=z+.5f;
            Vector3 Pt(float s,float t)=>P(Creek(t)+s,-.26f,t);
            var hue=Color.Lerp(White,C("82adc5"),.3f+.23f*Mathf.Sin(z*.37f));
            b.Face(ice,Vector3.up,hue,Pt(-2,z),Pt(-2,zz),Pt(2,zz),Pt(2,z));
            if(i%3==0)
            {
                float dx=.56f*Mathf.Sin(i);
                b.Face(snow,Vector3.up,C("bcdde3"),Pt(dx-.55f,z)+Vector3.up*.009f,Pt(dx+.23f,zz)+Vector3.up*.009f,Pt(dx+.30f,zz)+Vector3.up*.009f);
            }
        }
        var ground=Asset("Illustrated riverbank",b,g=>g.AddComponent<MeshCollider>().sharedMesh=g.GetComponent<MeshFilter>().sharedMesh);
        Place(ground,0,0,0,Vector3.one,0);
    }
    static GameObject Place(GameObject prefab,float x,float z,float yaw,Vector3 scale,float? y=null)
    {
        var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab,stage);
        obj.transform.localPosition=P(x,y??Height(x,z),z);
        obj.transform.localRotation=Quaternion.Euler(0,yaw,0);
        obj.transform.localScale=scale;
        return obj;
    }


    static void Dress()
    {
        var fir=Fir();var stone=Stone(false);var bank=Stone(true);var fence=Fence();
        var lamp=Lantern();var hut=Cabin();var splinter=Shard();
        var random=new System.Random(2147);
        float Random(float min,float max)=>Mathf.Lerp(min,max,(float)random.NextDouble());
        var home=Place(hut,2,3.8f,-23,Vector3.one*1.14f);
        var glow= new GameObject("Porch amber").AddComponent<Light>();
        glow.transform.SetParent(home.transform,false);glow.transform.localPosition=P(.1f,1.9f,-2.14f);
        glow.type=LightType.Point;glow.color=C("ffb55b");glow.range=6;glow.intensity=2.7f;glow.shadows=LightShadows.None;
        foreach(var p in new[]{P(-.95f,0,.2f),P(4.5f,0,-2.5f),P(-7.3f,0,-1.7f)})
            Place(lamp,p.x,p.z,Random(-28,40),Vector3.one);
        foreach(var p in new[]{P(5.3f,0,-1.4f),P(6.6f,0,.1f),P(7.5f,0,1.9f),P(-.4f,0,5.4f),P(-2.2f,0,5.3f)})
            Place(fence,p.x,p.z,p.x>3?-55:3,Vector3.one);
        // Keep the approach clear. Stagger crowns in depth and leave gaps across the skyline.
        foreach(var p in new[]{P(-8,1.14f,3),P(-9.7f,1.42f,5.5f),P(-6.6f,.87f,7.8f),P(-3.3f,1.25f,8.5f),
            P(-1.6f,.84f,9.3f),P(4.8f,1.37f,9),P(7.9f,1.25f,5),P(9.8f,.94f,2),P(9,.83f,-3.3f),
            P(-10,1.12f,-4),P(-8.8f,.68f,-6.8f),P(8.7f,.73f,-7.2f)})
            Place(fir,p.x,p.z,Random(0,359),Vector3.one*p.y);
        for(int i=0;i<31;i++)
        {
            float x=Random(-22,22),z=Random(12,27);
            Place(fir,x,z,Random(0,359),Vector3.one*Random(.9f,1.9f));
        }
        for(int i=0;i<25;i++)
        {
            float z=Random(-11,14);float x=Creek(z)+(i%2==0?1:-1)*Random(1.45f,2.4f);
            Place(stone,x,z,Random(0,359),Vector3.one*Random(.36f,.81f));
        }
        for(int i=0;i<5;i++)Place(stone,Creek(-2)-1.5f+i*.73f,-2+.14f*Mathf.Sin(i),i*42,P(.4f,.42f,.5f),-.38f);
        for(int i=0;i<22;i++)
        {
            float z=Random(-12,10),x=Random(6,13)*(i%2==0?1:-1);
            Place(bank,x,z,Random(-40,40),P(Random(1.1f,2.9f),Random(.3f,.64f),Random(.8f,1.8f)));
        }
        // Tiny russet rose hips and ochre reeds punctuate the blue shore.
        var briar=Asset("Rose hip spray",Briar());
        for(int i=0;i<37;i++)
        {
            float z=Random(-12,12);float x=i%3==0?Random(4.8f,8):Creek(z)+(i%2==0?1:-1)*Random(1.55f,2.5f);
            Place(briar,x,z,Random(0,360),Vector3.one*Random(.55f,1));
        }
        var crystal=Place(splinter,-2.7f,-3.9f,24,Vector3.one);
        var fx=new GameObject("Grinch fireflies").AddComponent<ParticleSystem>();
        fx.transform.SetParent(crystal.transform,false);fx.transform.localPosition=Vector3.up*.30f;
        fx.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=fx.main;main.startLifetime=3.1f;main.startSpeed=.23f;main.startSize=new ParticleSystem.MinMaxCurve(.08f,.18f);
        main.maxParticles=24;main.startRotation=new ParticleSystem.MinMaxCurve(0,1);
        var emit=fx.emission;emit.rateOverTime=5;
        var shape=fx.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.67f;
        var velocity=fx.velocityOverLifetime;velocity.enabled=true;velocity.y=.18f;
        var fade=fx.colorOverLifetime;fade.enabled=true;
        var grad=new Gradient();
        grad.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
            new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.24f),new GradientAlphaKey(0,1)});
        fade.color=grad;
        var spark=new Material(Shader.Find("TECHIN/Storybook/Star mote"));
        spark.SetColor("_Tint",C("81ffd4"));spark=Save(spark,Dir+"Grinch phosphor.mat");
        fx.GetComponent<ParticleSystemRenderer>().sharedMaterial=spark;
        fx.Play();
    }

    [MenuItem("TECHIN/Bake Lantern Grove art slice")]
    public static void Build()
    {
        if (EditorApplication.isPlaying)
            throw new InvalidOperationException("Exit Play Mode before baking the slice.");
        snow=Pigment("Blue porcelain snow","e6ecff","928abf",.03f);
        ice=Pigment("Glacier ink","65a9c2","6981ae",.10f);
        ice.SetFloat("_Glacier",1);
        rock=Pigment("Amethyst slate","8e82a0","8682ad",0);
        wood=Pigment("Honey larch","b7794f","9a7990",.04f);
        bark=Pigment("Ink bark","66505b","827ba5",0);
        leaf=Pigment("Midnight needles","28685e","697a9b",.02f);
        red=Pigment("Madder lacquer","be6357","96769c",.04f);
        gold=Pigment("Old gold","e1ad61","a58aa0",.14f);
        glass=Pigment("Amber lamplight","ffbc59","e0ad93",.95f);
        magic=Pigment("Verdigris starfire","63efac","3f858d",.63f);
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/IsometricLab.unity");
        if(!EditorSceneManager.SaveScene(scene,ScenePath,true))throw new Exception("Cannot create slice");
        scene=EditorSceneManager.OpenScene(ScenePath);
        var explorer=UnityEngine.Object.FindAnyObjectByType<ExplorerController>();
        var rig=UnityEngine.Object.FindAnyObjectByType<IsometricCamera>();
        var sun=UnityEngine.Object.FindAnyObjectByType<Light>();
        foreach(var candidate in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude))
            if(candidate.type==LightType.Directional)sun=candidate;
        foreach(var obj in scene.GetRootGameObjects())
            if(obj!=explorer.gameObject && obj!=rig.gameObject && obj!=sun.gameObject)UnityEngine.Object.DestroyImmediate(obj);
        stage=new GameObject("Lantern Grove").transform;stage.rotation=Quaternion.Euler(0,45,0);
        Ground();Dress();
        explorer.transform.position=stage.TransformPoint(P(.12f,Height(.12f,.1f)+.12f,.1f));
        rig.size=8.2f;rig.maximumSize=11;rig.minimumSize=4.5f;
        rig.transform.rotation=Quaternion.Euler(rig.pitch,rig.yaw,0);
        rig.transform.position=explorer.transform.position+Vector3.up-rig.transform.forward*rig.distance;
        rig.GetComponent<Camera>().orthographicSize=rig.size;
        sun.name="Evening key";sun.transform.rotation=Quaternion.Euler(37,-54,0);
        sun.color=C("ffdfbd");sun.intensity=1.28f;sun.shadows=LightShadows.Soft;sun.shadowStrength=.66f;
        RenderSettings.sun=sun;RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=C("b4c6e4");RenderSettings.ambientEquatorColor=C("a092b1");
        RenderSettings.ambientGroundColor=C("635d81");
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=21;
        RenderSettings.fogEndDistance=64;RenderSettings.fogColor=C("b1aac7");
        var sky=new Material(Shader.Find("TECHIN/Storybook/Evening wash"));sky=Save(sky,Dir+"Violet hour.mat");RenderSettings.skybox=sky;
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene))throw new Exception("Cannot save slice");
        AssetDatabase.SaveAssets();
    }
}
