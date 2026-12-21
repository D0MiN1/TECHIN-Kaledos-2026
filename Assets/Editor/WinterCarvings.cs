using System;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class StorybookGrove
{
    // Rebuild geometry in place. Keep prefab connections, material overrides and colliders.
    [MenuItem("TECHIN/World/Carve winter landmarks")]
    static void Carve()
    {
        if(EditorApplication.isPlaying) throw new InvalidOperationException("Leave play mode first.");
        Material Ink(string name)=>AssetDatabase.LoadAssetAtPath<Material>(Dir+name+".mat");
        snow=Ink("Blue porcelain snow"); bark=Ink("Ink bark"); leaf=Ink("Midnight needles");
        rock=Ink("Amethyst slate"); wood=Ink("Honey larch"); red=Ink("Madder lacquer");
        gold=Ink("Old gold"); glass=Ink("Amber lamplight");
        void Replace(string path,StorybookMesh source)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path+".prefab");
            var list=prefab.GetComponent<MeshRenderer>().sharedMaterials;
            if(list.Length!=source.materials.Count || !Array.TrueForAll(list,m=>m && source.materials.IndexOf(m)==Array.IndexOf(list,m)))
                throw new InvalidOperationException("Submesh order changed on "+path);
            var mesh=prefab.GetComponent<MeshFilter>().sharedMesh;
            // Replace the buffers as a unit so the renderer refreshes every submesh immediately.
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
        Replace(Dir+"Quill spruce",FirMesh());
        Replace(Dir+"Gilt gable refuge",CabinMesh());
        Replace(Dir+"Wayfarer lantern",LanternMesh());
        var bell=new StorybookMesh();
        Atlas.CarveBell(bell);
        Replace("Assets/World/Atlas/Pilgrim bell",bell);
        var sign=new StorybookMesh();
        Atlas.CarveSign(sign);
        Replace("Assets/World/Atlas/Trail vane",sign);
        AssetDatabase.SaveAssets();
    }

    static StorybookMesh FirMesh()
    {
        var b=new StorybookMesh();
        b.Beam(bark,P(0,0,0),P(.08f,4.5f,.05f),.19f,.04f,8);
        for(int tier=0;tier<6;tier++)
        {
            // Alternating long drooping boughs and deep cuts in a single closed skirt.
            float y=.52f+tier*.59f, radius=1.44f-.193f*tier;
            int n=(9-tier)*4;
            var hub=P(.11f*Sin(tier*.7f),y,.055f*Cos(tier));
            Vector3[] Boughs(float offset,float size,float lobe,float sag)
            {
                var ring=Ring(hub,radius,radius,n,1.74f*tier);
                for(int i=0;i<n;i++)
                {
                    float arm=i%4==0?1:i%4==2?0:.68f;
                    float uneven=.11f*Sin(i*1.72f+tier)+.06f*Cos(i*3.1f+tier);
                    ring[i]=hub+(ring[i]-hub)*size*(1-lobe*(1-arm)+uneven)
                        +Vector3.up*(offset-sag*(arm+uneven*2));
                }
                return ring;
            }
            float weight=1-tier*.092f;
            b.Loft(leaf,new[]{Boughs(.07f,.47f,.16f,.12f),Boughs(.27f,1,.36f,.42f*weight),
                Boughs(.50f,.80f,.29f,.30f*weight),Boughs(1.05f,.12f,.1f,.04f)},C(tier<2?"8dbdc7":"d4f3e5"),.09f);
            b.Loft(snow,new[]{Boughs(.34f,.59f,.14f,.22f*weight),Boughs(.45f,.92f,.33f,.34f*weight),
                Boughs(.57f,.86f,.29f,.28f*weight),Boughs(.91f,.38f,.17f,.10f),
                Boughs(tier==5?1.48f:1.13f,.043f,0,0)},C(tier<2?"ccdfee":"f7fbff"),.033f);
        }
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
            b.Box(bark,P(x,.36f,-1.64f),P(1.48f,.11f,.17f));
            b.Box(wood,P(x,2.25f,-1.69f),P(1.35f,.20f,.2f));
            for(int j=0;j<7;j++)
            {
                float u=x+(j-3)*.17f;
                b.Beam(bark,P(u,2.22f,-1.8f),P(u+.085f,2.30f,-1.8f),.019f,.019f,4);
                b.Beam(bark,P(u,2.22f,-1.8f),P(u-.085f,2.30f,-1.8f),.019f,.019f,4);
            }
            for(int j=0;j<4;j++)
            {
                float u=(j+.5f)*.51f;
                float h=4.66f-u*1.05f+u*u*.14f;
                b.Beam(bark,P(u*s,h,-1.55f),P(u*s,h,-2.14f),.119f,.116f,8);
                b.Beam(wood,P(u*s,h,-2.14f),P(u*s,h,-2.159f),.082f,.08f,8);
            }
            b.Beam(bark,P(1.89f*s,2.04f,-1.66f),P(2.39f*s,2.72f,-1.85f),.078f,.096f,5);
            b.Beam(snow,P(x-.48f,2.12f,-1.8f),P(x+.48f,2.12f,-1.8f),.069f,.083f,7);
            for(int j=0;j<4;j++)
            {
                var p=P(s*(1.64f+.12f*j),2.77f-.061f*j,-2.07f);
                b.Beam(snow,p,p+P(0,-.165f-.18f*Cos(j*3+s)*Cos(j*3+s),0),.052f,.004f,5);
            }
        }
        b.Box(bark,P(0,2.12f,-1.72f),P(1.35f,.18f,.25f));
        b.Box(red,P(0,2.12f,-1.86f),P(1.2f,.093f,.043f));
        b.Beam(gold,P(0,2.12f,-1.88f),P(0,2.12f,-1.93f),.108f,.084f,4);
    }
}
