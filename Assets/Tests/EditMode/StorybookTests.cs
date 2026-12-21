using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class StorybookTests
{
    [Test]
    public void WinterSurfacesDoNotSampleTheOldBrushOverlay()
    {
        var shader=Shader.Find("TECHIN/Storybook/Painted surface");
        Assert.IsNotNull(shader);
        Assert.IsTrue(shader.isSupported);
        Assert.IsFalse(ShaderUtil.ShaderHasError(shader));
        Assert.AreEqual(-1,shader.FindPropertyIndex("_Brush"));
        Assert.AreEqual(-1,shader.FindPropertyIndex("_Grain"));
    }

    [Test]
    public void SpruceHasContinuousShadingWithinTheReducedTriangleBudget()
    {
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Storybook/Quill spruce.asset");
        Assert.LessOrEqual(mesh.triangles.Length/3,1300);
        Assert.Less(mesh.vertexCount,mesh.triangles.Length/3);
        Assert.Greater(mesh.bounds.size.y,4.7f);
        Assert.AreEqual(3,mesh.subMeshCount);
        foreach(var n in mesh.normals) Assert.AreEqual(1,n.sqrMagnitude,.002f);
    }

    [Test]
    public void FrostwoodBrookIsBelowTheCrossingTrails()
    {
        var forest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/World/Atlas/02 Frostwood.prefab");
        float brook=float.NegativeInfinity,lowestTrail=float.PositiveInfinity;
        int count=0;
        foreach(var f in forest.GetComponentsInChildren<MeshFilter>(true))
        {
            if(f.name!="Trail wash") continue;
            count++;
            if(f.GetComponent<Renderer>().sharedMaterial.name=="Glacier ink") brook=f.sharedMesh.bounds.max.y;
            else lowestTrail=Mathf.Min(lowestTrail,f.sharedMesh.bounds.min.y);
        }
        Assert.AreEqual(8,count);
        Assert.Greater(brook,0);
        Assert.Less(brook,lowestTrail-.002f);
    }

    [Test]
    public void CabinRoofCoversBothEavesAndMeetsTheWalls()
    {
        var probe=new GameObject("Roof probe");
        try
        {
            var roof=probe.AddComponent<MeshCollider>();
            roof.sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Storybook/Gilt gable refuge.asset");
            void Expect(Vector3 origin,Vector3 direction,float range)
            {
                Assert.IsTrue(roof.Raycast(new Ray(origin,direction),out var hit,range),
                    $"Gap from {origin} toward {direction}");
                Assert.Less(Vector3.Dot(hit.normal,direction),0,"Back face at "+hit.point);
            }
            foreach(int side in new[]{-1,1})
            {
                foreach(float x in new[]{-2.27f,-1.52f,-.89f,-.43f,.43f,.89f,1.52f,2.27f})
                {
                    Expect(new Vector3(x,2.65f,side*1.86f),Vector3.up,2.3f);
                    Expect(new Vector3(x,5.5f,side*1.86f),Vector3.down,2.8f);
                }
                Expect(new Vector3(2.28f*side,2.65f,.14f),Vector3.up,.5f);
                Expect(new Vector3(2.6f*side,2.74f,.14f),Vector3.left*side,.61f);
                Expect(new Vector3(1.69f,2.94f,2.4f*side),Vector3.back*side,.91f);
            }
        }
        finally { Object.DestroyImmediate(probe); }
    }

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
