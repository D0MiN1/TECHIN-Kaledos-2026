using System.Collections;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine.TestTools;
using NUnit.Framework;
using UnityEngine;

public sealed class TrailArtTests
{
    [Test]
    public void PolarShadersCompile()
    {
        foreach(string name in new[]{"Toon/Northern sky","Toon/Winter Cel","Storybook/Painted surface",
            "Winter Flake","Trail Mist","Echo Light"})
        {
            var shader=Shader.Find("TECHIN/"+name);
            Assert.IsNotNull(shader,name);
            Assert.IsTrue(shader.isSupported,name);
            Assert.IsFalse(UnityEditor.ShaderUtil.ShaderHasError(shader),name);
        }
    }

    [UnityTest]
    public IEnumerator RoadEffectsKeepRewardAndFireAnchorsFixed()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        var story=Object.FindAnyObjectByType<StoryCampaign>();
        story.Begin();
        var shard=story.Trail.Route.shards.Single(n=>n.storyNode=="split-stone");
        Assert.IsFalse(shard.gameObject.activeSelf);
        var fire=GameObject.Find("Embers");
        Assert.IsNotNull(fire);
        var camp=fire.transform.position;
        var at=shard.transform.position;
        var focus=shard.transform.TransformPoint(shard.interactionOffset);
        story.Record(story.book.Find(shard.storyNode).requiredEvent);
        Assert.IsTrue(shard.gameObject.activeSelf);
        story.Trail.Move(at+Vector3.back*1.6f);
        yield return new WaitForSeconds(.21f);
        Assert.Less(Vector3.Distance(focus,shard.transform.TransformPoint(shard.interactionOffset)),.001f);
        Assert.AreEqual(at,shard.transform.position);
        Assert.IsTrue(story.Collect(shard.storyNode));
        yield return null;
        Assert.IsFalse(shard.gameObject.activeSelf);
        Assert.AreEqual(1,story.Count);
        Assert.AreEqual(camp,fire.transform.position);
        yield return new ExitPlayMode();
    }

    [Test]
    public void EveryMovingPartResolvesToOnePaintedSurface()
    {
        var assets=Resources.LoadAll<Mesh>("TrailSculptures").ToDictionary(m=>m.name);
        foreach(var key in new[]{"TrailSculptures","Skater 0","Skater 1","Skater 2","Flipper",
            "Bell keeper","Mittens","Drift","Pipistrelle","Scalloped wing","Storm lamp",
            "Winter mask","Gauntlet","Veil","Witness","Riding boot","Carmine","Juniper",
            "Bramble head","Russet coat","Forepaw","Hindpaw","Brush"})
        {
            Assert.IsTrue(assets.TryGetValue(key,out var mesh),key);
            Assert.AreEqual(1,mesh.subMeshCount,key);
            Assert.Greater(mesh.GetIndexCount(0),0,key);
            Assert.AreEqual(mesh.vertexCount,mesh.colors.Length,key);
            Assert.IsTrue(mesh.bounds.size.sqrMagnitude is >0 and <40,key);
            Assert.IsTrue(mesh.normals.All(n=>float.IsFinite(n.sqrMagnitude) && n.sqrMagnitude>.95f),key);
        }
        Assert.AreEqual(Vector3.one,assets["TrailSculptures"].bounds.size);
        foreach(var key in new[]{"Juniper","Carmine"})
            Assert.AreEqual(.76f,assets[key].bounds.extents.x,.02f,"match avalanche collision radius");
    }
}
