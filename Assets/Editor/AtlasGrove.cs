using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using static UnityEngine.Mathf;
using static StorybookMesh;
using Object=UnityEngine.Object;

internal static partial class Atlas
{
    // Apply just this pass to the existing atlas, preserving authored target and door IDs.
    [MenuItem("TECHIN/World/Refresh the singing grove")]
    static void RefreshGrove()
    {
        if(EditorApplication.isPlaying || EditorSceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Save edits and exit Play mode first.");
        using(var scope=new PrefabUtility.EditPrefabContentsScope(Dir+"02 Frostwood.prefab"))
            CarveGrove(scope.prefabContentsRoot.transform);
        AssetDatabase.SaveAssets();
    }

    static void Surface(Transform t,StorybookMesh source,string label)
    {
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=AtlasMesh(label,source);
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=source.materials.ToArray();
    }

    static void CarveGrove(Transform forest)
    {
        var old=forest.Find("Foxglove hollow");
        if(old) Object.DestroyImmediate(old.gameObject);
        // Keep the old treeline as a distant silhouette and clear the sight lines from the carillon.
        foreach(Transform t in forest)
        {
            var p=t.position;
            if(t.name=="fox-track") t.position=At(-32,45);
            if(t.name is not ("Quill spruce" or "Wind pillow" or "Rose hip spray" or "Aurora quartz")) continue;
            if((p.x< -10 && p.x> -23 && p.z>36 && p.z<50) ||
               (p.x< -23 && p.x> -37 && p.z>=41 && p.z<60))
                t.gameObject.SetActive(false);
        }
        var original=root;
        root=forest;
        var grove=Group("Foxglove hollow").gameObject.AddComponent<SingingGrove>();
        root=grove.transform;
        try
        {
            Vector2[] edge={new(-10.9f,46.6f),new(-10,49.5f),new(-13,50.7f),new(-18,50.7f),
                new(-24,52.8f),new(-28,56),new(-31.9f,57.4f),new(-36.1f,57.4f),new(-40,53),
                new(-41,46),new(-37,40),new(-29,38),new(-22,39),new(-19,44),new(-17,46.6f),new(-15.1f,46.6f)};
            grove.boundary=edge;
            var cliff=new StorybookMesh();
            for(int i=1;i<edge.Length;i++)
            {
                if(i==7) continue; // the north arch
                var a=edge[i-1]; var b=edge[i];
                var start=At(a.x,a.y); var end=At(b.x,b.y);
                var dir=(end-start).normalized;
                var side=Vector3.Cross(Vector3.up,dir);
                float span=(end-start).magnitude;
                var wall=Group("Root bank");
                wall.position=(start+end)*.5f;
                wall.rotation=Quaternion.LookRotation(dir);
                Solid(wall,Vector3.up*1.84f,P(1.38f,4.04f,span+.34f));
                int sections=CeilToInt(span/1.94f);
                for(int j=0;j<=sections;j++)
                {
                    float seed=i*17+j*4.4f;
                    var p=Vector3.Lerp(start,end,j/(float)sections)+side*(.14f*Cos(seed));
                    float h=2.9f+.39f*Sin(seed)+.58f*Cos(seed*.42f);
                    float radius=1.2f+.18f*Cos(seed);
                    var top=p+P(.17f*Sin(seed),h,.18f*Cos(seed));
                    cliff.Loft(Cel("Rock"),new[]{Ring(p-Vector3.up*.27f,radius*1.14f,radius,7,seed),
                        Ring(Vector3.Lerp(p,top,.64f),radius,radius*.92f,7,seed),
                        Ring(top,radius*.89f,radius*.86f,7,seed)},new Color(.72f,.81f,.97f),.17f);
                    cliff.Shell(Cel("Snow"),new[]{(Ring(top-Vector3.up*.32f,radius*.94f,radius*.92f,8,seed),new Color(.74f,.85f,1)),
                        (Ring(top,radius*.98f,radius*.96f,8,seed),White),
                        (Ring(top+Vector3.up*.32f,radius*.76f,radius*.75f,8,seed),White)},null,top+Vector3.up*.47f);
                    if(j<sections && j%2==0 && i!=1 && i!=15)
                    {
                        var tree=Prop("Quill spruce",p.x,p.z,.72f+.29f*Sin(seed),seed*47,h+.17f);
                        SeatArchSpruce(tree);
                        // No overhead collision from the high canopy of a tree on a ledge.
                        tree.GetComponent<Collider>().enabled=false;
                    }
                }
            }
            Surface(Group("The blue moraine"),cliff,"Frostwood moraine");
            grove.doors=new[]{Bower(-13,46.6f),Bower(-34,57.4f)};
            foreach(var p in new (float x,float z,float size)[]{
                (-21.6f,43,.98f),(-22.8f,41.5f,.69f),(-25,49.6f,1.36f),(-23.3f,49.5f,.78f),
                (-27,40.5f,1.14f),(-31,40.7f,1.22f),(-34,41.8f,.78f),(-36.6f,44.5f,1.5f),
                (-29,52,1.27f),(-31,53.8f,.72f),(-37,51.8f,.83f),
                (-37.9f,48,1.29f),(-27.6f,49.75f,.84f)})
                Prop("Quill spruce",p.x,p.z,p.size,p.z*13);
            var trail=ForestPath(8);
            // Short pairs of paw prints appear along bends and lead to the old tree.
            var fox=new[]{At(-13,47.7f),At(-15.9f,48.65f),At(-19.1f,48.3f),At(-23.6f,45.55f),
                At(-28.5f,44.5f),At(-31.5f,45)};
            var print=Cel("Terrain");
            for(int i=1;i<fox.Length;i++)
            {
                var d=(fox[i]-fox[i-1]).normalized;
                var side=Vector3.Cross(Vector3.up,d);
                for(float step=.26f;step<Vector3.Distance(fox[i-1],fox[i])-.2f;step+=.85f)
                {
                    var paw=fox[i-1]+d*step+side*(Sin(step*4)*.13f)+Vector3.up*.053f;
                    var dye=new Color(.49f,.65f,.82f);
                    trail.Face(print,Vector3.up,dye,Ring(paw,.082f,.082f,7));
                    for(int toe=-1;toe<=1;toe++)
                        trail.Face(print,Vector3.up,dye,Ring(paw+d*(.142f-Abs(toe)*.029f)+side*toe*.078f,.033f,.033f,6));
                }
            }
            Surface(Group("Fox trail"),trail,"Frostwood fox trail");
            MakeHollowTree();
            Lamp(-18.1f,49.4f); Lamp(-32,53.6f);
            var glow=Group("Glade", -32,44.8f,1.65f);
            LightAt(glow,new Color(.25f,.91f,.8f),3.7f,6);
        }
        finally {root=original;}
    }

    // A woven arch with a gilded seed. The lower branches lift together into the crown.
    static Transform Bower(float x,float z)
    {
        var frame=new StorybookMesh();
        var leaves=new StorybookMesh();
        var barkMat=Cel("Bark"); var brass=Cel("Metal"); var frost=Cel("Snow");
        for(int s=-1;s<=1;s+=2)
        {
            var rootPoint=P(s*2.08f,0,0);
            Vector3 prev=rootPoint;
            for(int i=1;i<=8;i++)
            {
                float f=Max(0,i-4)/4f;
                var p=P(s*2.08f*Cos(f*PI*.5f),i<=4?i*.75f:3+1.62f*Sin(f*PI*.5f),.09f*Sin(i));
                frame.Beam(barkMat,prev,p,.37f-i*.017f,.35f-i*.017f,9);
                if(i>=5) frame.Beam(frost,prev+Vector3.up*.22f,p+Vector3.up*.22f,.19f,.17f);
                prev=p;
            }
            for(int j=0;j<3;j++)
            {
                var tie=rootPoint+Vector3.up*(.44f+j*1.17f);
                frame.Beam(brass,tie,tie+Vector3.up*.11f,.41f,.39f,9);
                var limb=P(2.07f*s,.25f+j*.97f,0);
                for(int k=1;k<=5;k++)
                {
                    float u=k*.2f;
                    var p=P(s*(2.07f-2.37f*u),.25f+j*.97f+u*.88f+.22f*Sin(u*PI*2+j),.16f*Sin(PI*u)*s);
                    leaves.Beam(barkMat,limb,p,.24f-.027f*k,.21f-.028f*k);
                    leaves.Beam(frost,limb+Vector3.up*.15f,p+Vector3.up*.15f,.14f-.021f*k,.12f-.019f*k);
                    if(k%2==0) leaves.Beam(Cel("Foliage"),p,p+P(-.35f*s,.56f,0),.24f,.035f);
                    limb=p;
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                var middle=P(0,2.1f,.32f*side);
                var corner=middle+Vector3.right*(.54f*s);
                leaves.Beam(brass,corner,middle+Vector3.up*.81f,.068f,.061f);
                leaves.Beam(brass,corner,middle-Vector3.up*.81f,.068f,.061f);
            }
        }
        leaves.Loft(Cel("Crystal"),new[]{Ring(P(0,1.68f,0),.03f,.03f,5),
            Ring(P(0,2.1f,0),.32f,.48f,5),Ring(P(0,2.55f,0),.03f,.03f,5)},White);
        var arch=Group("Bower",x,z);
        Surface(arch,frame,"Frostwood bower");
        foreach(int s in new[]{-1,1}) Solid(arch,P(s*2.08f,1.67f,0),P(.76f,3.54f,.72f));
        var door=Group("Twined branches",x,z);
        Surface(door,leaves,"Twined branches");
        var stop=Group("Enchanted hedge",x,z);
        stop.SetParent(door,true);
        Solid(stop,P(0,1.84f,0),P(4.21f,3.8f,.73f));
        return door;
    }

    static void MakeHollowTree()
    {
        var b=new StorybookMesh();
        var timber=Cel("Bark"); var frost=Cel("Snow");
        var bole=Group("The old fox tree",-32,42.85f);
        var hip=P(-.5f,2.7f,.28f);
        var fork=P(.1f,4.5f,.36f);
        b.Loft(timber,new[]{Ring(Vector3.zero,1.32f,1,11),Ring(P(-.26f,1,.1f),.73f,.61f,11),
            Ring(hip,.66f,.55f,11),Ring(fork,.48f,.48f,11)},White,.14f);
        for(int i=0;i<8;i++)
        {
            float a=i*PI/4;
            var d=P(Cos(a),0,Sin(a));
            b.Beam(timber,P(0,.82f,0),d*1.86f,.47f,.08f);
            var elbow=fork+d*(1.15f+.32f*Sin(i*13))+Vector3.up*(.6f+.85f*Cos(i*7));
            var tip=elbow+d*(1.2f+.23f*Cos(i*3))+Vector3.up*(.85f+.69f*Sin(i*13));
            b.Beam(timber,fork,elbow,.37f,.23f);
            b.Beam(timber,elbow,tip,.23f,.077f);
            for(int j=0;j<2;j++)
            {
                var p=j==0?tip:elbow;
                float r=j==0?1.54f:1.75f;
                b.Shell(Cel("Foliage"),new[]{(Ring(p-Vector3.up*.53f,r*.56f,r*.57f,9,a),new Color(.48f,.66f,.83f)),
                    (Ring(p,r,r,9,a),White),(Ring(p+Vector3.up*.32f,r*.87f,r*.87f,9,a),White)},p-Vector3.up*.68f);
                b.Shell(frost,new[]{(Ring(p+Vector3.up*.04f,r*1.02f,r*1.02f,9,a),new Color(.83f,.89f,1)),
                    (Ring(p+Vector3.up*.39f,r*.93f,r*.93f,9,a),White),
                    (Ring(p+Vector3.up*.69f,r*.55f,r*.55f,9,a),White)},null,p+Vector3.up*.81f);
            }
            var bead=elbow+Vector3.down*(1.17f+.45f*Sin(i));
            b.Beam(Cel("Metal"),elbow,bead,.016f,.016f);
            b.Beam(Cel("Amber"),bead,bead-Vector3.up*.22f,.11f,.055f);
        }
        Solid(bole,P(-.26f,1.85f,0),P(1.63f,4,1.36f));
        Surface(bole,b,"The old fox tree");
    }
}
