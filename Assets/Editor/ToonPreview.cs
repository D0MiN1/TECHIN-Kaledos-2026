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
                    materials[i]=r.name=="Trail wash"?Cel("Terrain"):
                        name=="Quill spruce" && materials[i]==snow ? Cel("Bough snow") : replacement;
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
        Camera.main.GetComponent<ThirdPersonCamera>().pitch=8;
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
            if(mesh.vertexCount>=65535) throw new System.InvalidOperationException(name+" needs a smaller batch");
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
        // Draw the plaza as alternating radial courses around the existing compass.
        var slate=Cel("Rock");
        for(int course=0;course<7;course++)
        {
            float innerR=2.12f+course*.41f;
            int blocks=24+course*5;
            for(int j=0;j<blocks;j++)
            {
                float start=(j+course*.5f)*2*PI/blocks;
                float end=start+2*PI/blocks;
                Vector3 Tile(float a,float r)=>P(r*Cos(a),.058f,r*Sin(a));
                var tint=Color.Lerp(Hex("9EABDF"),Hex("F8F3FF"),.5f+.5f*Sin(7*course+j*21f));
                b.Face(slate,Vector3.up,tint,Tile(start+.004f,innerR),Tile(start+.004f,innerR+.386f),
                    Tile(end-.004f,innerR+.386f),Tile(end-.004f,innerR));
            }
        }
        for(int j=0;j<64;j++)
        {
            float a=j*PI/32;
            Vector3 Path(float angle,float r)=>P(Cos(angle)*r,.062f,Sin(angle)*r);
            b.Face(brass,Vector3.up,White,Path(a,4.92f),Path(a,4.976f),Path(a+PI/32,4.976f),Path(a+PI/32,4.92f));
            if(j%2==0)
            {
                var p=Path(a,4.71f);
                var radial=P(Cos(a),0,Sin(a));
                var tangent=Vector3.Cross(radial,Vector3.up);
                b.Face(brass,Vector3.up,White,p-radial*.13f,p-tangent*.087f,p+radial*.13f,p+tangent*.087f);
            }
        }
        Save("Northstar paving");
        // Details follow the original prefab transforms, including rotated and scaled homes.
        int house=0;
        foreach(var f in GameObject.Find("01 Starlight Square").GetComponentsInChildren<MeshFilter>())
        {
            var t=f.transform;
            if(t.name=="Ink edge") continue;
            Vector3 AtLocal(float x,float y,float z)=>t.TransformPoint(P(x,y,z));
            float scale=t.lossyScale.x;
            void Bar(Material pigment,Vector3 a,Vector3 c,float radius)=>
                b.Beam(pigment,t.TransformPoint(a),t.TransformPoint(c),scale*radius,scale*radius,6);
            var street=b;
            if(f.sharedMesh.name is "Gilt gable refuge" or "Bell tower") b=new StorybookMesh();
            if(f.sharedMesh.name=="Gilt gable refuge")
            {
                foreach(int side in new[]{-1,1})
                {
                    Vector3 Wall(float y,float z)=>P(2.035f*side,y,z);
                    foreach(float z in new[]{-1.42f,-.5f,.73f,1.43f})
                        Bar(rope,Wall(.05f,z),Wall(2.72f,z),.083f);
                    foreach(float y in new[]{.33f,.82f,2.1f,2.43f})
                        Bar(rope,Wall(y,-1.62f),Wall(y,1.61f),.071f);
                    for(int j=0;j<9;j++)
                    {
                        float u=j*.276f;
                        if(u<.84f || u>2) Bar(rope,Wall(u+.19f,-1.47f),Wall(u+.19f,1.47f),.019f);
                    }
                    Bar(rope,Wall(.84f,-1.44f),Wall(2.07f,-.51f),.058f);
                    Bar(rope,Wall(.84f,1.44f),Wall(2.07f,.74f),.058f);
                    for(int j=0;j<16;j++)
                    {
                        float z=-1.98f+j*.26f;
                        float y=2.74f+.345f*Pow(Abs(z)/2.05f,3);
                        Puff(frost,AtLocal(side*2.48f,y,z),scale*.178f,scale*(.116f+.05f*Cos(j*8)),scale*.225f,9);
                        if(j%3==0)
                            b.Beam(Cel("Ice"),AtLocal(side*2.49f,y,z),AtLocal(side*2.49f,y-.28f-.12f*Sin(j),z),.073f,.009f,5);
                    }
                    for(int j=0;j<6;j++)
                        Puff(frost,AtLocal(2*side,.11f,-1.4f+j*.54f),.42f*scale,(.23f+.07f*Sin(j*14))*scale,.49f*scale);
                    for(int j=0;j<8;j++)
                    {
                        float z=-.41f+.15f*j;
                        Puff(fir,AtLocal(side*2.135f,.93f,z),.11f*scale,.127f*scale,.146f*scale,8);
                        if(j%2==1) Puff(ribbon,AtLocal(side*2.24f,.975f,z),.054f*scale,.06f*scale,.046f*scale,7);
                    }
                }
            }
            if(f.sharedMesh.name=="Bell tower")
            {
                for(int tier=0;tier<3;tier++)
                {
                    float y=2.35f*tier;
                    float r=2.2f-.47f*tier;
                    for(int j=0;j<8;j++)
                    {
                        Vector3 RingPoint(int n,float h,float radius)
                        {
                            float a=(n+.5f)*PI/4;
                            return P(Sin(a)*radius,y+h,Cos(a)*radius);
                        }
                        Bar(rope,RingPoint(j,.02f,r*.78f),RingPoint(j,1.78f,r*.75f),.081f);
                        Bar(brass,RingPoint(j,1.73f,r),RingPoint(j+1,1.73f,r),.039f);
                        Bar(rope,RingPoint(j,.41f,r*.81f),RingPoint(j+1,.41f,r*.81f),.071f);
                        Bar(rope,RingPoint(j,.41f,r*.79f),RingPoint(j,1.76f,r*.98f),.048f);
                        float a=j*PI/4;
                        var v=P(Sin(a),0,Cos(a));
                        var right=Vector3.Cross(v,Vector3.up);
                        var window=v*(r*.7f+.213f)+Vector3.up*(y+.985f);
                        Bar(rope,window-right*.23f,window+right*.23f,.028f);
                        Bar(rope,window-Vector3.up*.44f,window+Vector3.up*.44f,.024f);
                        Bar(rope,window+right*.225f+Vector3.up*.45f,window-right*.225f+Vector3.up*.45f,.055f);
                        for(int k=0;k<4;k++)
                        {
                            var cap=Vector3.Lerp(RingPoint(j,2,r*.952f),RingPoint(j+1,2,r*.952f),k*.25f);
                            Puff(frost,t.TransformPoint(cap),r*.161f,.155f+.049f*Cos(j*k),r*.16f,8);
                        }
                    }
                }
                Rosette(AtLocal(0,9.33f,0),.55f);
            }
            if(street!=b)
            {
                Save(f.sharedMesh.name=="Bell tower"?"Campanile trim":"Chalet trim "+(++house),.61f);
                b=street;
            }
            if(f.sharedMesh.name=="Wayfarer lantern")
            {
                Puff(frost,AtLocal(.5f,2.16f,0),.232f,.096f,.232f);
                for(int j=0;j<4;j++)
                {
                    var p=P(.5f,1.88f,0);
                    var v=P(Cos(j*PI/2),0,Sin(j*PI/2));
                    var axis=Vector3.Cross(v,Vector3.up);
                    var mid=p+v*.148f;
                    Bar(brass,mid+axis*.128f,mid-Vector3.up*.18f,.012f);
                    Bar(brass,mid-axis*.128f,mid-Vector3.up*.18f,.012f);
                }
                Bar(brass,P(.5f,1.54f,0),P(.5f,1.42f,0),.028f);
                Puff(brass,AtLocal(.5f,1.42f,0),.046f,.06f,.046f,8);
                for(int j=0;j<7;j++) Puff(frost,AtLocal(-.14f+j*.128f,2.48f+j*.027f,0),.115f,.061f,.107f,8);
            }
            if(f.sharedMesh.name=="Post rider")
            {
                Puff(frost,AtLocal(.2f,2,0),.098f,.094f,.098f);
                for(int j=0;j<15;j++)
                {
                    float a=2*PI*j/15;
                    Puff(frost,AtLocal(.3f*Cos(a),1.57f,.3f*Sin(a)),.08f,.082f,.08f,8);
                }
                foreach(int side in new[]{-1,1})
                {
                    Puff(rope,AtLocal(side*.16f,.093f,-.069f),.144f,.095f,.194f);
                    Puff(fir,AtLocal(side*.43f,.57f,-.16f),.112f,.139f,.104f);
                    Puff(frost,AtLocal(side*.14f,1.286f,-.18f),.153f,.117f,.114f);
                    for(int j=0;j<10;j++)
                    {
                        Vector3 Glass(int k)=>P(side*.089f+.067f*Cos(k*PI/5),1.434f+.067f*Sin(k*PI/5),-.272f);
                        Bar(brass,Glass(j),Glass(j+1),.01f);
                    }
                }
                Puff(frost,AtLocal(0,1.2f,-.217f),.19f,.204f,.149f);
                Puff(Cel("Wood"),AtLocal(0,1.381f,-.268f),.066f,.055f,.065f);
                Bar(brass,P(-.029f,1.433f,-.272f),P(.029f,1.433f,-.272f),.01f);
                Bar(rope,P(-.233f,1.206f,-.19f),P(.192f,.81f,-.361f),.039f);
                Rosette(AtLocal(.24f,.78f,-.398f),.083f);
            }
        }
        Save("Yule joinery",.61f);
        var tree=P(5,0,-3);
        for(int tier=0;tier<5;tier++)
        {
            float h=1.24f+1.2f*tier;
            float radius=2.06f-tier*.325f;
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
