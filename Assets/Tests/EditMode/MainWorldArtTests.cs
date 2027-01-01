using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class MainWorldArtTests
{
    const string Scene="Assets/Scenes/MainWorld.unity";

    [Test]
    public void WorldModelsHaveCompleteGeometryPaintAndMaterialSlots()
    {
        EditorSceneManager.OpenScene(Scene);
        var meshes=new HashSet<Mesh>();
        var shaders=new HashSet<Shader>();
        foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
            Assert.Zero(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject),t.name);
        foreach(var filter in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include))
        {
            var mesh=filter.sharedMesh;
            Assert.IsTrue(mesh,filter.name);
            var materials=filter.GetComponent<MeshRenderer>().sharedMaterials;
            Assert.AreEqual(mesh.subMeshCount,materials.Length,mesh.name);
            foreach(var mat in materials)
            {
                Assert.IsTrue(mat && mat.shader && mat.shader.name!="Hidden/InternalErrorShader",mesh.name);
                if(shaders.Add(mat.shader))
                    Assert.IsTrue(mat.shader.isSupported && !ShaderUtil.ShaderHasError(mat.shader),mat.shader.name);
                if(mat.shader.name is "TECHIN/Toon/Winter Cel" or "TECHIN/Storybook/Painted surface")
                    Assert.IsTrue(mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Color),mesh.name);
            }
            if(!meshes.Add(mesh)) continue;
            Assert.Positive(mesh.vertexCount,mesh.name);
            for(int i=0;i<mesh.subMeshCount;i++) Assert.Positive(mesh.GetIndexCount(i),mesh.name);
            Assert.IsTrue(mesh.vertices.All(p=>float.IsFinite(p.sqrMagnitude)),mesh.name);
            var normals=mesh.normals;
            Assert.AreEqual(mesh.vertexCount,normals.Length,mesh.name);
            Assert.IsTrue(normals.All(n=>float.IsFinite(n.sqrMagnitude) && n.sqrMagnitude>.8f),mesh.name);
        }
        Debug.Log($"MainWorld: {meshes.Count} unique authored meshes, {shaders.Count} shaders.");
    }

    [UnityTest]
    public IEnumerator SelectingAPropKeepsItsPaintAndReleasesBothDoorLeaves()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var story=Object.FindAnyObjectByType<StoryCampaign>();
        story.Begin();
        // The three music boxes are installed after the first world update.
        int frame=Time.frameCount;
        yield return new WaitUntil(()=>Time.frameCount>=frame+3);
        var block=new MaterialPropertyBlock();
        const string key="_InteractionFocus";
        var issues=new List<string>();
        var targets=WorldTarget.Active.Where(t=>t && t.isActiveAndEnabled).ToArray();
        Assert.AreEqual(3,targets.Count(t=>t.name.StartsWith("Music box ")));
        foreach(var t in targets)
        {
            t.SetHighlighted(false);
            t.SetHighlighted(true);
            var marked=t.GetComponentsInChildren<MeshRenderer>().Where(r=>{
                r.GetPropertyBlock(block);
                return r.enabled && block.GetFloat(key)>.99f && r.sharedMaterials.Any(m=>m.HasProperty(key));
            }).ToArray();
            if(marked.Length!=(t.GetComponent<ChaletDoor>()?2:1)) issues.Add($"{t.name} at {t.Point}");
            t.SetHighlighted(false);
            foreach(var r in marked)
            {
                r.GetPropertyBlock(block);
                Assert.Zero(block.GetFloat(key),r.name);
            }
        }
        var sign=story.Trail.Route.bells[0].GetComponent<TrailAction>();
        var mesh=sign.GetComponent<MeshRenderer>();
        var custom=new MaterialPropertyBlock();
        custom.SetColor("_BaseColor",Color.cyan);
        mesh.SetPropertyBlock(custom);
        sign.SetHighlighted(true);
        sign.enabled=false;
        mesh.GetPropertyBlock(block);
        Assert.AreEqual(Color.cyan,block.GetColor("_BaseColor"));
        Assert.Zero(block.GetFloat(key));
        CollectionAssert.IsEmpty(issues);
        Debug.Log($"MainWorld: {targets.Length} active targets checked for selection and release.");
        yield return new ExitPlayMode();
    }
}
