using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

public static class IsometricFoundation
{
    [MenuItem("TECHIN/Build Isometric Prototype Scenes")]
    public static void Build()
    {
        const string main="Assets/Scenes/SampleScene.unity";
        const string test="Assets/Scenes/IsometricLab.unity";
        if(System.IO.File.Exists(test)) throw new System.InvalidOperationException("Lab already exists.");
        var scene=EditorSceneManager.OpenScene(main);
        var player=Object.FindAnyObjectByType<ExplorerController>();
        var camera=Camera.main;
        var vendor=Object.FindObjectsByType<MarketVendor>(FindObjectsInactive.Exclude).OrderBy(v=>v.stallId).First();
        player.name="Explorer";
        var avatar=Object.Instantiate(vendor.gameObject,player.transform);
        avatar.name="Traveller";
        avatar.transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.Euler(0,180,0));
        Object.DestroyImmediate(avatar.GetComponent<MarketVendor>());
        Object.DestroyImmediate(avatar.GetComponent<Collider>());
        player.animator=avatar.AddComponent<Animator>();
        player.animator.applyRootMotion=false;
        camera.transform.SetParent(null,true);
        var rig=camera.gameObject.AddComponent<IsometricCamera>();
        rig.target=player.transform;
        camera.orthographic=true;
        camera.orthographicSize=rig.size;
        camera.transform.rotation=Quaternion.Euler(rig.pitch,rig.yaw,0);
        camera.transform.position=player.transform.position+Vector3.up-camera.transform.forward*rig.distance;
        if(!EditorSceneManager.SaveScene(scene,main))throw new System.Exception("Main scene save failed");
        // Save a small derivative using the real player, camera and market materials.
        vendor.transform.parent.SetParent(null,true);
        var stall=vendor.transform.parent;
        stall.position=new Vector3(3,0,3);
        foreach(var root in scene.GetRootGameObjects())
            if(root.transform!=player.transform && root.transform!=camera.transform && root.transform!=stall &&
                !root.GetComponent<Light>() && root.name!="Platform") Object.DestroyImmediate(root);
        var platform=GameObject.Find("Platform");
        platform.transform.localScale=new Vector3(19,1,18);
        player.transform.position=new Vector3(0,.1f,-4);
        var ramp=GameObject.CreatePrimitive(PrimitiveType.Cube);
        ramp.name="Walkable 15 degree incline";
        ramp.transform.localScale=new Vector3(3,.24f,6);
        ramp.transform.SetPositionAndRotation(new Vector3(-4,.66f,1),Quaternion.Euler(-15,0,0));
        var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name="Sightline wall";
        wall.transform.localScale=new Vector3(2.5f,3,.35f);
        wall.transform.position=vendor.transform.position+new Vector3(0,1.5f,-2);
        foreach(var go in new[]{ramp,wall})go.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/WinterTownArt/Slate.mat");
        camera.transform.position=player.transform.position+Vector3.up-camera.transform.forward*rig.distance;
        if(!EditorSceneManager.SaveScene(scene,test,true))throw new System.Exception("Lab save failed");
        EditorSceneManager.OpenScene(main);
    }
}
