using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class TraversalCourse
{
    [MenuItem("TECHIN/Add traversal course to open lab")]
    public static void Build()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/IsometricLab.unity" || GameObject.Find("Traversal course")) return;
        var course = new GameObject("Traversal course").transform;
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/WinterTownArt/Slate.mat");
        void Block(string name, float x, float baseY, float z, float width, float height, float depth)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.SetParent(course, false);
            block.transform.position = new Vector3(x, baseY + height * .5f, z);
            block.transform.localScale = new Vector3(width, height, depth);
            block.GetComponent<Renderer>().sharedMaterial = material;
        }

        for (int i = 0; i < 6; i++)
            Block("Stair " + (i + 1), -7, 0, -5 + i * .65f, 2, .16f * (i + 1), .65f);
        Block("Upper landing", -7, 0, -.45f, 2, .96f, 1.95f);
        Block("Jump platform", -7, 0, 2, 2, 1.35f, 1.65f);
        Block("Passage west wall", 5, 0, -4, .25f, 2, 4);
        Block("Passage east wall", 6.5f, 0, -4, .25f, 2, 4);
        Block("Low lintel", 5.75f, 1.2f, -4, 1.65f, .22f, 1.8f);
        Block("Low hurdle", 1, 0, -7, 2.4f, .65f, .5f);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new System.IO.IOException("Could not save lab.");
    }
}
