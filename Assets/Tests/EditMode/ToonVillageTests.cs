using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEditor;
using UnityEditor.SceneManagement;

public class ToonVillageTests
{
    const string Scene="Assets/Scenes/MainWorld.unity";
    [Test]
    public void PaletteAndFestivalMeshesAreComplete()
    {
        EditorSceneManager.OpenScene(Scene);
        foreach(var name in new[]{"Snow","Ice","Water","Rock","Wood","Foliage","Terrain","Metal","Fabric","Crystal"})
        {
            var surface=AssetDatabase.LoadAssetAtPath<Material>("Assets/Toon/Toon "+name+".mat");
            Assert.IsNotNull(surface,name);
            Assert.AreEqual("TECHIN/Toon/Winter Cel",surface.shader.name);
            Assert.AreEqual(1,surface.shaderKeywords.Count(k=>k.StartsWith("_FINISH_")));
            Assert.GreaterOrEqual(surface.FindPass("ShadowCaster"),0);
        }
        foreach(var filter in GameObject.Find("Winter festival").GetComponentsInChildren<MeshFilter>())
        {
            var mesh=filter.sharedMesh;
            Assert.Less(mesh.vertexCount,65535,filter.name);
            Assert.AreEqual(mesh.vertexCount-1,mesh.triangles.Max(),filter.name);
        }
        var preview=Object.FindAnyObjectByType<ToonVillage>();
        var story=preview.GetComponent<StoryCampaign>();
        Assert.AreEqual(12,preview.GetComponent<WorldRoute>().shards.Length);
        Assert.Greater(preview.outlines.Length,12);
        Assert.AreEqual("TECHIN.MainWorld.v1",story.saveKey);
        Assert.IsFalse(Camera.main.orthographic);
        Assert.AreEqual(1,EditorBuildSettings.scenes.Count(s=>s.enabled));
    }

    [UnityTest]
    public IEnumerator LightPreviewPreservesMissionAndRespondsToQuality()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var mood=Object.FindAnyObjectByType<ToonVillage>();
        var story=mood.GetComponent<StoryCampaign>();
        var winter=mood.GetComponent<MarketAdventure>().Supplies.Winter;
        int firstFrame=Time.frameCount;
        yield return new WaitUntil(()=>Time.frameCount>=firstFrame+2);
        var bell=story.Trail.Route.bells[0];
        var pin=Camera.main.WorldToViewportPoint(bell.position+Vector3.up*1.6f);
        Assert.That(pin.x,Is.InRange(.53f,.82f));
        Assert.That(pin.y,Is.InRange(.25f,.64f));
        Assert.Greater(pin.z,0);
        Assert.IsFalse(Physics.Linecast(Camera.main.transform.position,bell.position+Vector3.up*1.6f-
            Camera.main.transform.forward*.65f,~0,QueryTriggerInteraction.Ignore));
        Assert.AreNotEqual(0,Camera.main.cullingMask);
        Assert.AreEqual(JourneyState.NewGame,story.State);
        story.Begin();
        story.Pause(true);
        var minutes=winter.Vitals.MinutesLeft;
        var settings=GameOptions.Current;
        var width=settings.inkWidth;
        var effects=settings.toonAccents;
        try
        {
            for(int i=0;i<5;i++)
            {
                var copy=settings.Copy();
                copy.Preset(i);
                settings.inkWidth=copy.inkWidth;
                settings.toonAccents=copy.toonAccents;
                mood.previewNight=i%2;
                int frame=Time.frameCount;
                yield return new WaitUntil(()=>Time.frameCount>=frame+2);
                Assert.AreEqual(settings.fov,Camera.main.fieldOfView,.01f);
                Assert.AreEqual(i%2,Shader.GetGlobalVector("_ToonWeather").x);
                Assert.AreEqual(settings.inkWidth,Shader.GetGlobalFloat("_ToonInk"));
                Assert.IsTrue(mood.outlines.All(r=>r.enabled==(settings.inkWidth>0)));
                Assert.AreEqual(minutes,winter.Vitals.MinutesLeft);
            }
            story.Pause(false);
            mood.previewNight=-1;
            // The first unpaused WorldRoute.LateUpdate applies the village forecast.
            int resumeFrame=Time.frameCount;
            yield return new WaitUntil(()=>Time.frameCount>=resumeFrame+2);
            winter.SetLocalSky(WinterSky.Blizzard);
            int blizzardFrame=Time.frameCount;
            yield return new WaitUntil(()=>Time.frameCount>=blizzardFrame+2);
            Assert.AreEqual(WinterSky.Blizzard,winter.Sky);
            Assert.AreEqual(1,Shader.GetGlobalVector("_ToonWeather").w);
            Assert.AreEqual(21,story.Trail.stops.Count+2,"Drifts and icicles are independent of trail stops");
            foreach(string name in new[]{"WinterCel","Ink","NorthSky"})
            {
                var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Toon/"+name+".shader");
                Assert.IsFalse(ShaderUtil.ShaderHasError(shader),name);
            }
        }
        finally { settings.inkWidth=width; settings.toonAccents=effects; }
        yield return new ExitPlayMode();
    }
}
