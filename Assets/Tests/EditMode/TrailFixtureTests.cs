using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class TrailFixtureTests
{
    [Test]
    public void RoadsideSolidsFollowTheVisibleUpperAndLowerParts()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        Physics.SyncTransforms();
        var props=Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Exclude)
            .Where(f=>f.sharedMesh && f.name!="Ink edge").ToLookup(f=>f.sharedMesh.name);
        foreach(string name in new[]{"Post","Trail vane","Log cache","Clockwork","Pilgrim bell"})
        {
            Assert.IsNotEmpty(props[name],name);
            foreach(var filter in props[name])
            {
                var t=filter.transform;
                var solids=t.GetComponents<Collider>().Where(c=>c.enabled && !c.isTrigger).ToArray();
                void Probe(float x,float y,float z,bool expected=true)
                {
                    var p=t.TransformPoint(x,y,z);
                    Assert.AreEqual(expected,solids.Any(c=>(p-c.ClosestPoint(p)).sqrMagnitude<.00001f),
                        $"{t.name} at {t.position}, local sample {x}, {y}, {z}");
                }
                foreach(int side in new[]{-1,1})
                {
                    switch(name)
                    {
                        case "Post":
                            Probe(.42f*side,1.27f,0); Probe(.4f*side,.42f,0,false); break;
                        case "Trail vane":
                            Probe(side,side<0?1.42f:1.9f,0); Probe(side,.92f,0,false); break;
                        case "Log cache":
                            Probe(.52f*side,.19f,.55f); Probe(0,.95f,0); Probe(.48f*side,.87f,0,false); break;
                        case "Clockwork":
                            Probe(.58f*side,1.23f,0); Probe(0,.19f,.33f*side); break;
                        case "Pilgrim bell":
                            Probe(.775f*side,1.6f,0); Probe(0,1.3f,.49f*side);
                            Probe(0,.19f,.81f*side); Probe(0,.65f,.75f*side,false); break;
                    }
                }
            }
        }
    }
}
