using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

internal static partial class Atlas
{
    // Only the small, static terrain meshes use their triangles. Interactive props
    // and moving pieces keep primitive colliders independent of their visual detail.
    static void FitTerrain(Transform t)
    {
        if(t.TryGetComponent<BoxCollider>(out var box)) Object.DestroyImmediate(box);
        if(!t.TryGetComponent<MeshCollider>(out var surface))
            surface=t.gameObject.AddComponent<MeshCollider>();
        surface.sharedMesh=t.GetComponent<MeshFilter>().sharedMesh;
        surface.convex=t.name=="Snowcap boulder";
    }

    static void FitEscarpment(Transform rock,Mesh mesh)
    {
        rock.GetComponent<MeshFilter>().sharedMesh=mesh;
        rock.GetComponent<MeshCollider>().sharedMesh=mesh;
    }

    // Leave the trap directly over the lane. Only move its support, with the cap
    // spanning from the new column position back to the original icicle.
    static void ClearBridgeApproaches(Transform pass)
    {
        foreach(Transform t in pass)
        {
            var p=t.localPosition;
            if(t.name=="Basalt crown" && Mathf.Abs(p.z-120) is >=8 and <10)
            {
                if(p.x is >=11 and <12.65f) p.x=12.65f;
                if(p.x is >=-4 and < -3.1f) p.x=-3.1f;
            }
            else if(t.name=="Wind pillow" && p.x is >7 and <10.5f && p.z is >108 and <112)
                p.x=11.4f;
            else if(t.name is "Wayfarer lantern" or "Pool of amber" && Mathf.Abs(p.x+10)<.01f &&
                p.z is 110 or 131) p.x=-10.85f;
            if(t.localPosition!=p) t.localPosition=p;
        }
        foreach(Transform ledge in pass.Find("Icicle ledges"))
        {
            ledge.Find("Cliff pillar").localPosition=P(2.56f,0,0);
            var lip=ledge.Find("Ice lip");
            lip.localPosition=P(1.34f,3.2f,0);
            lip.localScale=P(1.84f,.6f,.87f);
        }
    }

    [MenuItem("TECHIN/World/Clear bridge approaches")]
    public static void RefitApproaches()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
            throw new System.InvalidOperationException("Save edits and exit Play mode first.");
        using var scope=new PrefabUtility.EditPrefabContentsScope(Dir+"05 Shattered Pass.prefab");
        ClearBridgeApproaches(scope.prefabContentsRoot.transform);
    }

    [MenuItem("TECHIN/World/Refit world collisions")]
    static void RefitWorldCollisions()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
            throw new System.InvalidOperationException("Save edits and exit Play mode first.");
        foreach(string name in new[]{"Basalt crown","Cavern basalt","Rime quartz","Aurora quartz",
            "Snowcap boulder","Split rail","Wayfarer lantern","Post rider"})
        {
            string folder=name is "Snowcap boulder" or "Split rail" or "Wayfarer lantern"?"Assets/Storybook/":Dir;
            using var scope=new PrefabUtility.EditPrefabContentsScope(folder+name+".prefab");
            var t=scope.prefabContentsRoot.transform;
            FitPropCollision(t);
        }
        // The tall stacks share the crown prefab but override its mesh in this region.
        using(var scope=new PrefabUtility.EditPrefabContentsScope(Dir+"05 Shattered Pass.prefab"))
        {
            foreach(Transform t in scope.prefabContentsRoot.transform)
                if(t.name=="Basalt crown") FitEscarpment(t,t.GetComponent<MeshFilter>().sharedMesh);
        }
    }
}
