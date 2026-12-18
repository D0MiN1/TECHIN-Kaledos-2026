using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class ThirdPersonAuthoring
{
    [MenuItem("TECHIN/World/Install third person")]
    public static void Apply()
    {
        var scene=EditorSceneManager.GetActiveScene();
        if(scene.name!="MainWorld" || Application.isPlaying) throw new System.InvalidOperationException();
        Install(Object.FindAnyObjectByType<ExplorerController>());
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    public static void Install(ExplorerController player)
    {
        TravellerMotion.Bind(player.animator);
        var lens=Camera.main;
        if(lens.TryGetComponent<WallDissolve>(out var cut)) Object.DestroyImmediate(cut);
        if(lens.TryGetComponent<IsometricCamera>(out var old)) Object.DestroyImmediate(old);
        lens.orthographic=false;
        lens.nearClipPlane=.055f;
        var rig=lens.GetComponent<ThirdPersonCamera>() ?? lens.gameObject.AddComponent<ThirdPersonCamera>();
        rig.target=player.transform;
        var data=new SerializedObject(player);
        data.FindProperty("rig").objectReferenceValue=rig;
        data.ApplyModifiedPropertiesWithoutUndo();
        lens.transform.rotation=Quaternion.Euler(rig.pitch,rig.yaw,0);
        lens.transform.position=player.transform.position+Vector3.up*1.45f-lens.transform.forward*rig.distance;
    }
}
