using System.Linq;
using NUnit.Framework;
using UnityEngine;

public sealed class TrailArtTests
{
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
