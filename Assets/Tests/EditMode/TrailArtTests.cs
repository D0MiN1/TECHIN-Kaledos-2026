using System.Collections;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine.TestTools;
using NUnit.Framework;
using UnityEngine;

public sealed class TrailArtTests
{
    [Test]
    public void RoadPaintFollowsBothSummitGradesWithoutGaps()
    {
        int count=0;
        foreach(var path in UnityEditor.AssetDatabase.FindAssets("t:Mesh",new[]{"Assets/World/Atlas"}))
        {
            string file=UnityEditor.AssetDatabase.GUIDToAssetPath(path);
            if(!file.Contains(" wash ") || file.Contains("/02 ") || !file.EndsWith(".asset")) continue;
            var mesh=UnityEditor.AssetDatabase.LoadAssetAtPath<Mesh>(file);
            Assert.AreEqual(1,mesh.subMeshCount,file);
            Assert.Greater(mesh.vertexCount,60,file);
            foreach(var p in mesh.vertices)
            {
                float height=6*Mathf.Clamp01((p.z-112)/16)+5*Mathf.Clamp01((p.z-144)/12);
                Assert.IsTrue(p.y-height is >.01f and <.03f,file);
            }
            count++;
        }
        Assert.AreEqual(17,count);
    }

    [Test]
    public void PolarShadersCompile()
    {
        foreach(string name in new[]{"Toon/Northern sky","Toon/Winter Cel","Storybook/Painted surface",
            "Winter Flake","Trail Mist","Emerald Vapor","Echo Light"})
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
            "Bell keeper","Mittens","Drift","Pipistrelle","Scalloped wing","Night pinion","Storm lamp",
            "Winter mask","Gauntlet","Veil","Witness","Riding boot","Carmine","Juniper",
            "Bramble head","Russet coat","Forepaw","Hindpaw","Brush",
            "Turned vane","Regulator case","Pendulum hatch","Regulator hands","Carillon","Signal star",
            "Music box 0","Music box 1","Music box 2","Wax seal","Walnut lid","Ribbon parcel",
            "Echo C","Echo H","Echo A","Impact ring","Hot coal","Cold cinder","Rime dart",
            "Vault lance","Sole tread","Heel tread","Avalanche outcrop","Snow plume","Print border",
            "Ice break","Wool sock","Keepsake box","Old parchment","Sepia mount","Enamel chip",
            "Soot chip","Star spark","Slide chevron","Fissure","Chimney soot","Emerald veil","Vault smoke",
            "Lamp plinth","Powder curl","Wind scallops","Shadow gauntlet","Furnace wake","Double compass","Seal escapement","Skating ripple",
            "Ice spray","Archive quill","Rime fringe","Holly cockade","Sleigh chime","Skating blades",
            "Echo burst","Carol strand","Parcel harness","Weight stud","Solstice filigree","Bramble badge",
            "Ruby wheel","Twilight ribbon","Keepsake lock"})
        {
            Assert.IsTrue(assets.TryGetValue(key,out var mesh),key);
            Assert.AreEqual(1,mesh.subMeshCount,key);
            Assert.Greater(mesh.GetIndexCount(0),0,key);
            Assert.AreEqual(mesh.vertexCount,mesh.colors.Length,key);
            Assert.IsTrue(mesh.bounds.size.sqrMagnitude is >0 and <40,key);
            Assert.IsTrue(mesh.normals.All(n=>float.IsFinite(n.sqrMagnitude) && n.sqrMagnitude>.95f),key);
        }
        foreach(var name in new[]{"Crosswind 0","Crosswind 1"})
        {
            var bank=assets[name];
            Assert.AreEqual(1,bank.subMeshCount);
            Assert.AreEqual(bank.vertexCount,bank.colors.Length);
            Assert.IsTrue(bank.normals.All(n=>float.IsFinite(n.sqrMagnitude) && n.sqrMagnitude>.95f));
            Assert.GreaterOrEqual(bank.bounds.size.x,10f);
            Assert.Less(bank.bounds.size.x,11f);
            Assert.AreEqual(.36f,bank.bounds.max.y,.08f,"snow should meet the jump collider");
        }
        Assert.AreEqual(Vector3.one,assets["TrailSculptures"].bounds.size);
        foreach(var key in new[]{"Juniper","Carmine"})
            Assert.AreEqual(.76f,assets[key].bounds.extents.x,.02f,"match avalanche collision radius");
    }
}
