using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class VisibilityTests
{
    private static Color32[] ReadFrame(RenderTexture target)
    {
        var previous = RenderTexture.active;
        RenderTexture.active = target;
        var copy = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        copy.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
        copy.Apply();
        var pixels = copy.GetPixels32();
        Object.Destroy(copy);
        RenderTexture.active = previous;
        return pixels;
    }

    [UnityTest]
    public IEnumerator OpaqueWallRevealsOnlyTheTravellerArea()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/IsometricLab.unity");
        yield return new EnterPlayMode();
        var camera = Camera.main;
        var rig = camera.GetComponent<IsometricCamera>();
        var mist = camera.GetComponent<TravellerMist>();
        rig.smoothCamera = false;
        rig.size = 4;
        float near = camera.nearClipPlane;
        var target = new RenderTexture(384, 256, 24);
        camera.targetTexture = target;
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.rotation = camera.transform.rotation;
        wall.transform.position = rig.target.position + Vector3.up - camera.transform.forward * 3;
        wall.transform.localScale = new Vector3(8, 6, .3f);
        try
        {
            mist.enabled = false;
            for (int i = 0; i < 5; i++) yield return null;
            var hidden = ReadFrame(target);
            mist.enabled = true;
            for (int i = 0; i < 5; i++) yield return null;
            var revealed = ReadFrame(target);
            int center = 0, outside = 0;
            for (int y = 0; y < target.height; y++)
            for (int x = 0; x < target.width; x++)
            {
                int index = y * target.width + x;
                var a = hidden[index];
                var b = revealed[index];
                if (Mathf.Abs(a.r-b.r) + Mathf.Abs(a.g-b.g) + Mathf.Abs(a.b-b.b) < 32) continue;
                if (Mathf.Abs(x-192) < 65 && Mathf.Abs(y-128) < 65) center++;
                else outside++;
            }
            Assert.That(center, Is.GreaterThan(120), "A hidden player must change visible pixels.");
            Assert.That(outside, Is.LessThan(30), "The foreground outside the mist must remain visible.");
            Assert.AreEqual(near, camera.nearClipPlane);
        }
        finally
        {
            camera.targetTexture = null;
            Object.Destroy(wall);
            Object.Destroy(target);
        }
        yield return new ExitPlayMode();
    }
}
