using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class Atlas
{
    const string PreviewPath="Assets/Scenes/ToonVillage.unity";
    [MenuItem("TECHIN/Toon/Bake village preview")]
    public static void BakePreview()
    {
        if(EditorApplication.isPlaying || Enumerable.Range(0,EditorSceneManager.sceneCount)
            .Any(i=>EditorSceneManager.GetSceneAt(i).isDirty))
            throw new System.InvalidOperationException("Save open scenes first.");
        Palette();
        var scene=EditorSceneManager.OpenScene(Scene);
        if(!EditorSceneManager.SaveScene(scene,PreviewPath,true)) throw new System.Exception(PreviewPath);
        scene=EditorSceneManager.OpenScene(PreviewPath);
        var village=GameObject.Find("01 Starlight Square").transform;
        var actor=Object.FindAnyObjectByType<ExplorerController>();
        actor.GetComponent<StoryCampaign>().saveKey="TECHIN.ToonReview.v1";
        var mood=actor.gameObject.AddComponent<ToonVillage>();
        mood.key=Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude).First(l=>l.type==LightType.Directional);
        RenderSettings.skybox=Cel("Sky");
        RenderSettings.sun=mood.key;
        RenderSettings.fogColor=mood.duskFog;
        var strokes=new List<Renderer>();
        var swatches=new Dictionary<Material,Material>{
            [snow]=Cel("Snow"),[ice]=Cel("Ice"),[rock]=Cel("Rock"),[bark]=Cel("Bark"),
            [wood]=Cel("Wood"),[gold]=Cel("Metal"),[pine]=Cel("Foliage"),[red]=Cel("Crimson"),
            [glow]=Cel("Amber"),[magic]=Cel("Crystal"),[Ink("Verdigris starfire")]=Cel("Crystal")
        };
        var hero=actor.animator.transform;
        foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
        {
            bool player=r.transform.IsChildOf(hero);
            if(!player && !r.transform.IsChildOf(village) &&
                !(r.name=="Hearth rafters" && r.transform.position.z<18) &&
                !(r.transform.root.name.StartsWith("08") && r.transform.position.z<18)) continue;
            var filter=r.GetComponent<MeshFilter>();
            if(!filter || !filter.sharedMesh) continue;
            string name=filter.sharedMesh.name;
            var materials=r.sharedMaterials;
            for(int i=0;i<materials.Length;i++)
                if(materials[i] && swatches.TryGetValue(materials[i],out var replacement))
                    materials[i]=r.name=="Trail wash"?Cel("Terrain"):replacement;
            if(player)
            {
                var copy=Object.Instantiate(filter.sharedMesh);
                copy.name=name;
                SmoothSeams(copy,.78f);
                var dye=copy.colors;
                var surface=new List<int>(); var brass=new List<int>();
                var tri=copy.triangles;
                for(int i=0;i<tri.Length;i+=3)
                {
                    Color c=dye[tri[i]].gamma;
                    var list=c.r>.88f && c.g>.59f && c.b<.43f ? brass : surface;
                    for(int j=0;j<3;j++) list.Add(tri[i+j]);
                }
                materials=new[]{Cel("Fabric")};
                if(brass.Count>0)
                {
                    copy.subMeshCount=2;
                    copy.SetTriangles(surface,0); copy.SetTriangles(brass,1);
                    foreach(int index in brass) dye[index]=Color.white;
                    copy.colors=dye;
                    materials=new[]{Cel("Fabric"),Cel("Metal")};
                }
                filter.sharedMesh=Asset(copy,ToonDir+name+".asset");
                if(r.name=="Head") r.transform.localScale=Vector3.one*1.12f;
                if(r.name.StartsWith("Foot")) r.transform.localScale=P(1.11f,1,1.08f);
            }
            r.sharedMaterials=materials;
            if(PrefabUtility.IsPartOfPrefabInstance(r)) PrefabUtility.RecordPrefabInstancePropertyModifications(r);
            if(!player && name is not ("Post rider" or "Ribbon parcel" or "Wayfarer lantern" or "Clockwork")) continue;
            var outline=new GameObject("Ink edge");
            outline.transform.SetParent(r.transform,false);
            outline.AddComponent<MeshFilter>().sharedMesh=filter.sharedMesh;
            var line=outline.AddComponent<MeshRenderer>();
            line.sharedMaterials=Enumerable.Repeat(Cel("Ink"),filter.sharedMesh.subMeshCount).ToArray();
            line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows=false;
            strokes.Add(line);
        }
        mood.outlines=strokes.ToArray();
        VillageFinery();
        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(scene)) throw new System.Exception(PreviewPath);
    }

    // Only smooth matching vertices on the copied preview mesh, retaining crisp planar facets.
    static void SmoothSeams(Mesh mesh,float strength)
    {
        var sums=new Dictionary<Vector3,Vector3>();
        var points=mesh.vertices;
        var normals=mesh.normals;
        for(int i=0;i<points.Length;i++)
        {
            sums.TryGetValue(points[i],out var sum);
            sums[points[i]]=sum+normals[i];
        }
        for(int i=0;i<points.Length;i++)
            normals[i]=Vector3.Lerp(normals[i],sums[points[i]].normalized,strength).normalized;
        mesh.normals=normals;
    }

    static void VillageFinery()
    {
        var detail=new GameObject("Winter festival").transform;
        var frost=Cel("Snow"); var lamp=Cel("Amber"); var fir=Cel("Foliage");
        var ribbon=Cel("Crimson"); var brass=Cel("Metal"); var rope=Cel("Bark");
        var b=new StorybookMesh();
        void Save(string name,float smooth=0)
        {
            var obj=new GameObject(name);
            obj.transform.SetParent(detail,false);
            var mesh=b.Bake(name);
            if(smooth>0) SmoothSeams(mesh,smooth);
            obj.AddComponent<MeshFilter>().sharedMesh=Asset(mesh,ToonDir+name+".asset");
            obj.AddComponent<MeshRenderer>().sharedMaterials=b.materials.ToArray();
            b=new StorybookMesh();
        }
        void Puff(Material m,Vector3 p,float w,float h,float d,int count=12)
        {
            Vector3[] Tier(float level,float scale)=>Ring(p+Vector3.up*(level*h),w*scale,d*scale,count);
            b.Loft(m,new[]{Tier(-.94f,.32f),Tier(-.55f,.81f),Tier(.05f,1),Tier(.61f,.77f),Tier(.92f,.39f),Tier(1,.09f)},White);
        }
        void Rosette(Vector3 p,float r)
        {
            for(int j=0;j<16;j++)
            {
                Vector3 Ray(int k)=>p+P(Sin(k*PI/8),Cos(k*PI/8),0)*r*(k%4==0?1:k%2==0?.74f:.4f);
                foreach(int side in new[]{-1,1})
                    b.Face(j%2==0?lamp:brass,Vector3.forward*side,White,Ray(j),Ray(j+1),p+Vector3.forward*(r*.25f*side));
            }
        }
        // Flocked edges give the footpaths a broken, rounded silhouette.
        foreach(int s in new[]{-1,1})
        {
            for(int i=0;i<33;i++)
            {
                float z=-11+i*.84f;
                if(Abs(z+2)<2 || Abs(z-5)<1 || Abs(z+8)<.8f) continue;
                float r=.36f+.2f*Sin(i*13.4f);
                Puff(frost,P(s*(3.25f+.57f*Sin(i*1.85f)),0,z),r,.05f+r*.22f,r*1.32f);
            }
            for(int i=0;i<11;i++)
            {
                float x=s*(3.19f+i*.39f);
                Puff(frost,P(x,0,-6.84f+.18f*Cos(i*3)),.59f,.23f+.13f*Sin(i*2),.48f);
            }
            for(int j=0;j<2;j++)
            {
                float z=j==0?0:-12;
                Puff(frost,P(s*2,.05f,z),.75f,.34f,.78f);
            }
        }
        for(int i=0;i<26;i++)
        {
            float a=i*PI/13;
            Puff(frost,P(8.9f+3.1f*Cos(a),0,-9.6f+1.93f*Sin(a)),.52f,.17f+.11f*Sin(i*5),.44f);
        }
        Save("Snow scallops",.91f);
        Vector3[] Shore(float r)=>Ring(P(8.9f,.042f,-9.6f),3.1f*r,1.93f*r,36);
        var outer=Shore(1);var inner=Shore(.44f);
        for(int j=0;j<36;j++)
        {
            inner[j]+=P(.21f*Sin(j*.87f),0,.085f*Cos(j*1.76f));
            inner[j].x+=.65f;
        }
        for(int j=0;j<36;j++)
        {
            int k=(j+1)%36;
            b.Face(Cel("Ice"),Vector3.up,White,outer[j],outer[k],inner[k],inner[j]);
            b.Face(Cel("Water"),Vector3.up,White,inner[j],inner[k],P(9.55f,.042f,-9.6f));
        }
        Save("Glass spring");
        // Evergreen swags, hanging medallions and a woven crimson banner on each arch.
        foreach(float z in new[]{0f,-12f})
        foreach(int s in new[]{-1,1})
        {
            Vector3 Post(float y)=>P(2*s,y,z-.43f);
            b.Box(ribbon,Post(1.91f),P(.47f,1.78f,.034f));
            b.Face(ribbon,Vector3.back,White,Post(1.03f)-Vector3.right*.235f,Post(.72f),Post(1.03f)+Vector3.right*.235f);
            foreach(int edge in new[]{-1,1})
            {
                var v=P(.215f*edge,0,-.024f);
                b.Beam(brass,Post(1.03f)+v,Post(2.83f)+v,.016f,.016f);
                b.Beam(brass,Post(1.03f)+v,Post(.75f)+Vector3.back*.025f,.016f,.012f);
            }
            Rosette(Post(1.84f)+Vector3.back*.04f,.196f);
            Vector3 GarlandPoint(float t)=>P(s*(.29f+1.72f*t),3.83f-.74f*t-.32f*Sin(t*PI),z-.397f);
            for(int i=0;i<18;i++)
            {
                var p=GarlandPoint(i/18f);
                b.Beam(fir,p,GarlandPoint((i+1)/18f),.094f,.116f);
                b.Beam(fir,p,p+P(.13f*s,-.17f,-.04f),.096f,.01f);
                if(i%3==0) Puff(i%2==0?lamp:ribbon,p+P(0,-.093f,-.095f),.062f,.066f,.062f,7);
            }
            foreach(float u in new[]{.42f,.77f})
            {
                var p=GarlandPoint(u);
                b.Beam(brass,p,p-Vector3.up*.31f,.012f,.012f);
                Rosette(p-Vector3.up*.37f,.098f);
            }
        }
        Save("Solstice regalia");
        var tree=P(5,0,-3);
        for(int tier=0;tier<5;tier++)
        {
            float h=1.24f+1.2f*tier;
            float radius=2.2f-tier*.36f;
            Vector3 LightPoint(int j)
            {
                float a=j*PI/32+tier*.45f;
                return tree+P(radius*Cos(a),h+.17f*Cos(a*7),radius*Sin(a));
            }
            for(int j=0;j<64;j++)
            {
                var p=LightPoint(j);
                b.Beam(rope,p,LightPoint(j+1),.015f,.015f,4);
                if(j%2==0) Puff(lamp,p,.051f,.059f,.051f,6);
                if(j%5==1)
                {
                    b.Beam(brass,p,p-Vector3.up*.15f,.012f,.012f,4);
                    Puff(j%2==0?brass:ribbon,p-Vector3.up*.22f,.111f,.136f,.111f,8);
                }
            }
        }
        Rosette(tree+Vector3.up*7.72f,.67f);
        Save("Festival spruce lights",.46f);
    }
}
