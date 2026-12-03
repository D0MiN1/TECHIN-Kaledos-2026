using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class StorybookTests
{
    [Test]
    public void OriginalPropsHaveMeshesAndSupportedMaterials()
    {
        string[] names = { "Quill spruce", "Snowcap boulder", "Split rail", "Wayfarer lantern",
            "Gilt gable refuge", "Wind pillow", "Waystar splinter" };
        foreach (var name in names)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Storybook/" + name + ".prefab");
            Assert.IsNotNull(prefab, name);
            var mesh = prefab.GetComponent<MeshFilter>().sharedMesh;
            var materials = prefab.GetComponent<MeshRenderer>().sharedMaterials;
            Assert.Greater(mesh.vertexCount, 0, name);
            Assert.AreEqual(mesh.subMeshCount, materials.Length, name);
            foreach (var material in materials)
                Assert.IsTrue(material && material.shader && material.shader.isSupported, name);
        }
    }

    [UnityTest]
    public IEnumerator ExplorerCanCollectTheGroveShardOnce()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/LanternGrove.unity");
        yield return new EnterPlayMode();
        yield return null;
        var player = Object.FindAnyObjectByType<MarketAdventure>();
        var shard = Object.FindAnyObjectByType<SupplyTarget>();
        Assert.AreEqual("shard", shard.itemId);
        Assert.IsTrue(Camera.main.orthographic);
        var motor = player.GetComponent<CharacterController>();
        motor.enabled = false;
        player.transform.position = shard.transform.position + new Vector3(.9f, .22f, -.2f);
        motor.enabled = true;
        Physics.SyncTransforms();
        Assert.IsTrue(ProximityTarget.Reachable(player.transform, shard, shard.Range));
        int before = player.Supplies.Bag.Count("shard");
        shard.Interact(player);
        shard.Interact(player);
        Assert.AreEqual(before + 1, player.Supplies.Bag.Count("shard"));
        Assert.IsFalse(shard.gameObject.activeSelf);
        yield return new ExitPlayMode();
    }
}
