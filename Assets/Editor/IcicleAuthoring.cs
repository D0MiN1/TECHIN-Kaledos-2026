using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class IcicleAuthoring
{
    const string Module = "Assets/World/VillageTrail.prefab";
    const string MeshPath = "Assets/World/Splintered icicle.asset";

    static Mesh Crystal()
    {
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
        if(existing) return existing;
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        // Separate facets keep the edges bright in the isometric view.
        void Face(Vector3 a, Vector3 b, Vector3 c)
        {
            int i=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            triangles.Add(i); triangles.Add(i+1); triangles.Add(i+2);
        }
        Vector3 Ring(int i,float radius,float y)
        {
            float angle = 2*Mathf.PI*i/7;
            return new Vector3(Mathf.Cos(angle)*radius,y,Mathf.Sin(angle)*radius*.83f);
        }
        for(int i=0;i<7;i++)
        {
            var a=Ring(i,.19f,.04f); var b=Ring(i+1,.19f,.04f);
            var c=Ring(i,.32f,-.2f); var d=Ring(i+1,.32f,-.2f);
            Face(a,b,c); Face(b,d,c); Face(c,d,new Vector3(.045f,-1,0)); Face(b,a,Vector3.up*.04f);
        }
        var mesh=new Mesh { name="Splintered icicle" };
        mesh.SetVertices(vertices); mesh.SetTriangles(triangles,0); mesh.RecalculateNormals();
        AssetDatabase.CreateAsset(mesh,MeshPath);
        return mesh;
    }

    public static void Install(Transform module)
    {
        if(module.Find("Icicle ledges")) return;
        var group=new GameObject("Icicle ledges").transform; group.SetParent(module,false);
        var boulder=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Storybook/Snowcap boulder.prefab");
        var ice=AssetDatabase.LoadAssetAtPath<Material>("Assets/Storybook/Glacier ink.mat");
        var mesh=Crystal();
        void Ledge(string id, Vector3 position, float yaw)
        {
            var root=new GameObject(id).transform; root.SetParent(group,false);
            root.localPosition=position; root.localRotation=Quaternion.Euler(0,yaw,0);
            void Rock(string name,Vector3 center,Vector3 scale)
            {
                var rock=(GameObject)PrefabUtility.InstantiatePrefab(boulder,root);
                rock.name=name; rock.transform.localPosition=center; rock.transform.localScale=scale;
            }
            Rock("Cliff pillar",new Vector3(1.7f,0,0),new Vector3(.95f,4.6f,1.1f));
            Rock("Ice lip",new Vector3(.88f,3.2f,0),new Vector3(1.3f,.6f,.87f));
            var spike=new GameObject("Hanging crystal").transform; spike.SetParent(root,false);
            spike.localPosition=Vector3.up*3.3f;
            spike.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            spike.gameObject.AddComponent<MeshRenderer>().sharedMaterial=ice;
            var trap=root.gameObject.AddComponent<FallingIcicle>();
            trap.rockId=id; trap.spike=spike; trap.challenge=Resources.Load<IcicleChallenge>("IcicleChallenge");
        }
        Ledge("forest-ledge",new Vector3(-6,0,-3),180);
        Ledge("split-stone-ledge",new Vector3(7,0,7.2f),0);
    }

    [MenuItem("TECHIN/World/Install official icicle ledges")]
    static void Bake()
    {
        using(var scope=new PrefabUtility.EditPrefabContentsScope(Module))
            Install(scope.prefabContentsRoot.transform);
    }
}
