using System;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class StorybookGrove
{
    [MenuItem("TECHIN/Art/Refresh woodland")]
    static void RefreshWoodland()
    {
        Material Ink(string name)=>AssetDatabase.LoadAssetAtPath<Material>(Dir+name+".mat");
        snow=Ink("Blue porcelain snow"); bark=Ink("Ink bark");
        leaf=Ink("Midnight needles"); rock=Ink("Amethyst slate");
        void Replace(string name,StorybookMesh source)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Dir+name+".prefab");
            var list=prefab.GetComponent<MeshRenderer>().sharedMaterials;
            if(list.Length!=source.materials.Count || !Array.TrueForAll(list,m=>m && source.materials.IndexOf(m)==Array.IndexOf(list,m)))
                throw new InvalidOperationException("Submesh order changed on "+name);
            var mesh=prefab.GetComponent<MeshFilter>().sharedMesh;
            source.Bake(mesh.name,mesh);
            EditorUtility.SetDirty(mesh);
        }
        Replace("Quill spruce",FirMesh());
        Replace("Snowcap boulder",StoneMesh(false));
        // A wind-scoured walking lane, with deeper powder at both sides of the physical trigger.
        var bowl=new StorybookMesh();
        Vector3[] Ridge(float radius,float y,float lip)
        {
            var ring=Ring(P(0,y,0),radius,radius,32);
            for(int j=0;j<ring.Length;j++)
            {
                var p=ring[j];
                ring[j].y+=lip*p.x*p.x+.029f*Sin(j*PI*.25f+radius);
            }
            return ring;
        }
        bowl.Shell(snow,new[]{(Ridge(1.05f,-.07f,0),C("8faad9")),(Ridge(.96f,.109f,.27f),C("c7dafa")),
            (Ridge(.78f,.207f,.704f),White),(Ridge(.58f,.232f,.52f),C("e6f4ff")),
            (Ridge(.28f,.213f,.19f),C("cbdff5"))},top:P(.03f,.208f,0));
        const string path="Assets/Gameplay/Resources/Wading snow.asset";
        var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        var bank=bowl.Bake("Wading snow",old);
        if(!old) AssetDatabase.CreateAsset(bank,path);
        else EditorUtility.SetDirty(bank);
        AssetDatabase.SaveAssets();
    }

    // Rebuild geometry in place. Keep prefab connections, material overrides and colliders.
    [MenuItem("TECHIN/World/Carve winter landmarks")]
    static void Carve()
    {
        if(EditorApplication.isPlaying) throw new InvalidOperationException("Leave play mode first.");
        Material Ink(string name)=>AssetDatabase.LoadAssetAtPath<Material>(Dir+name+".mat");
        snow=Ink("Blue porcelain snow"); bark=Ink("Ink bark"); leaf=Ink("Midnight needles");
        rock=Ink("Amethyst slate"); wood=Ink("Honey larch"); red=Ink("Madder lacquer");
        gold=Ink("Old gold"); glass=Ink("Amber lamplight");
        void UpdateMesh(Mesh mesh,StorybookMesh source)
        {
            if(mesh.subMeshCount!=source.materials.Count)
                throw new InvalidOperationException("Submesh count changed on "+mesh.name);
            var fresh=source.Bake(mesh.name);
            mesh.Clear(false);
            mesh.vertices=fresh.vertices;
            mesh.normals=fresh.normals;
            mesh.colors=fresh.colors;
            mesh.subMeshCount=fresh.subMeshCount;
            for(int j=0;j<mesh.subMeshCount;j++) mesh.SetTriangles(fresh.GetTriangles(j),j);
            UnityEngine.Object.DestroyImmediate(fresh);
            EditorUtility.SetDirty(mesh);
        }
        void Replace(string path,StorybookMesh source)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path+".prefab");
            var list=prefab.GetComponent<MeshRenderer>().sharedMaterials;
            if(list.Length!=source.materials.Count || !Array.TrueForAll(list,m=>m && source.materials.IndexOf(m)==Array.IndexOf(list,m)))
                throw new InvalidOperationException("Submesh order changed on "+path);
            UpdateMesh(prefab.GetComponent<MeshFilter>().sharedMesh,source);
        }
        Replace(Dir+"Quill spruce",FirMesh());
        wood=Ink("Honey larch");
        Replace(Dir+"Rose hip spray",Briar());
        var reed=new StorybookMesh();
        Atlas.CarveReed(reed);
        Replace("Assets/World/Atlas/Candle reed",reed);
        Replace(Dir+"Snowcap boulder",StoneMesh(false));
        Replace(Dir+"Wind pillow",StoneMesh(true));
        Replace("Assets/World/Atlas/Basalt crown",Atlas.CliffMesh(false));
        Replace("Assets/World/Atlas/Cavern basalt",Atlas.CliffMesh(true));
        Replace(Dir+"Gilt gable refuge",CabinMesh());
        Replace(Dir+"Wayfarer lantern",LanternMesh());
        foreach(int side in new[]{-1,1})
        {
            string path=side<0?"West skyline":"East skyline";
            UpdateMesh(AssetDatabase.LoadAssetAtPath<Mesh>("Assets/World/Atlas/"+path+".asset"),Atlas.Skyline(side));
        }
        var forest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/World/Atlas/02 Frostwood.prefab");
        var paths=Array.FindAll(forest.GetComponentsInChildren<MeshFilter>(true),f=>f.name=="Trail wash");
        if(paths.Length!=8) throw new InvalidOperationException("Check the Frostwood path layout.");
        for(int i=0;i<paths.Length;i++)
        {
            var trail=Atlas.ForestPath(i);
            if(paths[i].GetComponent<Renderer>().sharedMaterial!=trail.materials[0])
                throw new InvalidOperationException("Check the Frostwood path order.");
            UpdateMesh(paths[i].sharedMesh,trail);
        }
        UpdateMesh(AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Toon/Village rampart.asset"),Atlas.Rampart());
        var bell=new StorybookMesh();
        Atlas.CarveBell(bell);
        Replace("Assets/World/Atlas/Pilgrim bell",bell);
        var sign=new StorybookMesh();
        Atlas.CarveSign(sign);
        Replace("Assets/World/Atlas/Trail vane",sign);
        AssetDatabase.SaveAssets();
    }

    static StorybookMesh Briar()
    {
        var b=new StorybookMesh();
        for(int i=0;i<6;i++)
        {
            float a=i*2.39f, h=.53f+.18f*Cos(i*7.75f);
            var d=P(Cos(a),0,Sin(a));
            var side=P(-d.z,0,d.x);
            var fork=d*.19f+P(.03f,h*.63f,0);
            b.Beam(wood,d*.091f-P(0,.026f,0),fork,.018f,.012f,3);
            foreach(int s in new[]{-1,1})
            {
                var tip=d*(.34f+.09f*s)+side*(.064f*s)+P(0,h-.065f*s,0);
                b.Beam(wood,fork,tip,.012f,.007f,3);
                b.Shell(red,new[]{(Ring(tip,.053f,.049f,5),C("ffd9d9"))},
                    tip-Vector3.up*.053f,tip+Vector3.up*.065f);
                var edge=Vector3.up*.039f+side*(.046f*s);
                var leaf=fork+side*s*.21f+P(0,.08f,0);
                b.Face(wood,d,C("f2aa6d"),fork,leaf-edge,leaf+d*.078f,leaf+edge);
                b.Face(wood,-d,C("9d5346"),fork,leaf-edge,leaf+d*.078f,leaf+edge);
            }
        }
        return b;
    }

    static StorybookMesh FirMesh()
    {
        var b=new StorybookMesh();
        b.Beam(bark,P(0,-.055f,0),P(.044f,1.12f,.03f),.185f,.13f,7);
        // A single continuous profile per tier, from needles underneath to the rolled snow edge.
        for(int tier=0;tier<6;tier++)
        {
            int branches=9-tier, n=branches*3;
            float radius=1.48f-.192f*tier, y=.57f+tier*.59f;
            float turn=tier*2.38f;
            var hub=P(.075f*Sin(tier*.91f)+tier*.013f,y,.074f*Cos(tier*.8f));
            var tips=new Vector3[n]; var join=new Vector3[n];
            var brim=new Vector3[n]; var shoulder=new Vector3[n]; var crown=new Vector3[n];
            for(int i=0;i<n;i++)
            {
                int arm=i/3;
                float r=.95f+.101f*Sin(arm*5.2f+tier*2.1f)+.067f*Cos(arm*2.6f+tier);
                float bend=.085f*Cos(arm*3.1f+tier);
                bool notch=i%3==0;
                float angle=turn+(arm+(notch?0:(i%3==1?.36f:.64f)+bend))*2*PI/branches;
                var dir=P(Cos(angle),0,Sin(angle));
                float reach=notch?.719f+.079f*Cos(i+tier):r*(i%3==1?1:.94f);
                reach*=1+.066f*Sin(angle*2.08f+tier);
                float fall=(notch?.064f:.204f+.114f*Sin(arm*4.4f+tier))*(1-.092f*tier);
                fall+=.038f*Cos(angle*3.1f+tier);
                Vector3 Point(float width,float height)=>hub+dir*radius*width+Vector3.up*height;
                tips[i]=Point(reach,.09f-fall);
                join[i]=Point(reach*.86f,.29f-fall*.96f);
                brim[i]=Point(reach*.943f,.387f-fall*.93f);
                shoulder[i]=Point(.16f+reach*.57f,.54f-fall*.57f);
                crown[i]=Point(.21f+reach*.14f,(tier==5?.986f:.85f)-fall*.46f);
            }
            float sun=tier/5f;
            var shade=Color.Lerp(C("868ec0"),C("c8e7ff"),sun);
            var fresh=Color.Lerp(C("e6f4ff"),White,sun);
            b.Shell(leaf,new[]{(tips,Color.Lerp(C("9fd5c7"),C("d1ffdd"),sun)),(join,C("86b0ba"))},
                bottom:hub+Vector3.up*.235f);
            b.Shell(snow,new[]{(join,shade),(brim,fresh),(shoulder,White),(crown,tier==5?White:shade)},
                top:hub+P(.11f,tier==5?1.48f:.98f,-.035f));
        }
        // A small snow well roots the trunk in the ground.
        b.Shell(snow,new[]{(Ring(P(0,-.045f,0),.64f,.52f,9),C("d1dff3")),
            (Ring(P(.04f,.116f,0),.31f,.29f,9),C("bdd1ec"))},top:P(.03f,.085f,0));
        return b;
    }

    static void Joinery(StorybookMesh b)
    {
        // Recessed clapboard seams, carved shutters and the same chevrons as the roadside bells.
        foreach(int s in new[]{-1,1})
        {
            float x=1.25f*s;
            for(int j=0;j<12;j++)
            {
                float y=.33f+j*.19f;
                b.Box(bark,P(x,y,-1.602f),P(1.33f,.017f,.018f));
                b.Box(bark,P(2.023f*s,y,0),P(.014f,.019f,3.04f));
            }
            for(int i=0;i<2;i++)
            {
                float edge=x+(i-.5f)*.96f;
                b.Box(wood,P(edge,1.43f,-1.732f),P(.18f,1.08f,.116f));
                b.Box(bark,P(edge,1.42f,-1.801f),P(.115f,.94f,.03f));
                for(int j=0;j<3;j++)
                {
                    var p=P(edge,1.1f+j*.32f,-1.825f);
                    b.Beam(red,p,p+Vector3.back*.017f,.064f,.062f,4);
                }
            }
            b.Box(bark,P(x,.82f,-1.72f),P(1.12f,.13f,.38f));
            b.Box(gold,P(x,.82f,-1.916f),P(1.09f,.026f,.017f));
            b.Box(bark,P(x,.36f,-1.64f),P(1.22f,.11f,.17f));
            b.Box(wood,P(x,2.25f,-1.69f),P(1.35f,.20f,.2f));
            for(int j=0;j<7;j++)
            {
                float u=x+(j-3)*.17f;
                b.Beam(bark,P(u,2.22f,-1.8f),P(u+.085f,2.30f,-1.8f),.019f,.019f,4);
                b.Beam(bark,P(u,2.22f,-1.8f),P(u-.085f,2.30f,-1.8f),.019f,.019f,4);
            }
            for(int j=0;j<4;j++)
            {
                float u=(j+.5f)/5f;
                var start=Roof(s,u,-1.51f)+Vector3.down*.068f;
                var end=Roof(s,u,-2.05f)+P(0,-.068f,-.09f);
                b.Beam(bark,start,end,.119f,.116f,8);
                b.Beam(wood,end,end+Vector3.back*.019f,.082f,.08f,8);
            }
            b.Beam(bark,P(1.89f*s,2.04f,-1.66f),Roof(s,.94f,-1.85f),.078f,.096f,5);
            b.Beam(snow,P(x-.48f,2.12f,-1.8f),P(x+.48f,2.12f,-1.8f),.069f,.083f,7);
            for(int j=0;j<4;j++)
            {
                var p=Roof(s,.78f+.054f*j,-2.05f)+P(0,.14f,-.027f);
                b.Beam(snow,p,p+P(0,-.165f-.18f*Cos(j*3+s)*Cos(j*3+s),0),.052f,.004f,5);
            }
        }
        b.Box(bark,P(0,2.12f,-1.72f),P(1.35f,.18f,.25f));
        b.Box(red,P(0,2.12f,-1.86f),P(1.2f,.093f,.043f));
        b.Beam(gold,P(0,2.12f,-1.88f),P(0,2.12f,-1.93f),.108f,.084f,4);
    }
}
