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
        var dissolve = camera.GetComponent<WallDissolve>();
        rig.smoothCamera = false;
        rig.size = 4;
        float near = camera.nearClipPlane;
        var target = new RenderTexture(384, 256, 24);
        camera.targetTexture = target;
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        wall.transform.rotation = camera.transform.rotation;
        wall.transform.position = rig.target.position + Vector3.up - camera.transform.forward * 3;
        wall.transform.localScale = new Vector3(8, 6, .3f);
        try
        {
            dissolve.enabled = false;
            for (int i = 0; i < 5; i++) yield return null;
            var hidden = ReadFrame(target);
            dissolve.enabled = true;
            for (int i = 0; i < 5; i++) yield return null;
            var revealed = ReadFrame(target);
            wall.SetActive(false);
            for (int i = 0; i < 5; i++) yield return null;
            var clear = ReadFrame(target);
            int center = 0, outside = 0, matched = 0, reference = 0;
            for (int y = 0; y < target.height; y++)
            for (int x = 0; x < target.width; x++)
            {
                int index = y * target.width + x;
                var a = hidden[index];
                var b = revealed[index];
                var c = clear[index];
                if (Mathf.Abs(x-192) < 20 && Mathf.Abs(y-128) < 22 &&
                    Mathf.Abs(a.r-c.r) + Mathf.Abs(a.g-c.g) + Mathf.Abs(a.b-c.b) > 48)
                {
                    reference++;
                    Color expected = QualitySettings.activeColorSpace == ColorSpace.Linear
                        ? Color.Lerp(((Color)a).linear, ((Color)c).linear, .8f).gamma
                        : Color.Lerp(a, c, .8f);
                    Color32 mix = expected;
                    if (Mathf.Abs(b.r-mix.r) + Mathf.Abs(b.g-mix.g) + Mathf.Abs(b.b-mix.b) < 30) matched++;
                }
                if (Mathf.Abs(a.r-b.r) + Mathf.Abs(a.g-b.g) + Mathf.Abs(a.b-b.b) < 32) continue;
                if (Mathf.Abs(x-192) < 65 && Mathf.Abs(y-128) < 65) center++;
                else outside++;
            }
            Assert.That(center, Is.GreaterThan(120), "A hidden player must change visible pixels.");
            Assert.That(outside, Is.LessThan(30), "The foreground outside the opening must remain visible.");
            Assert.Greater(reference, 200);
            Assert.Greater(matched, reference * .8f, "Opening must blend 80% scenery with 20% wall.");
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
