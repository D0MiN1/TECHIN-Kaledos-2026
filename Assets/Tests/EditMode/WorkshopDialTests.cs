using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class WorkshopDialTests
{
    const string Scene="Assets/Scenes/MainWorld.unity";

    [Test]
    public void DialsHaveSeparateFacesAndShareOnlyTheMovingNeedle()
    {
        EditorSceneManager.OpenScene(Scene);
        var pair=Object.FindObjectsByType<CelestialDial>(FindObjectsInactive.Include);
        Assert.AreEqual(2,pair.Length);
        Assert.AreNotSame(pair[0].GetComponent<MeshFilter>().sharedMesh,pair[1].GetComponent<MeshFilter>().sharedMesh);
        Assert.AreSame(pair[0].pointer.GetComponent<MeshFilter>().sharedMesh,pair[1].pointer.GetComponent<MeshFilter>().sharedMesh);
        foreach(var dial in pair)
        {
            var node=dial.GetComponent<SupplyTarget>();
            Assert.AreSame(dial.pointer,node.focusRenderer.transform);
            Assert.AreEqual(dial.pointer.position,node.Point);
            Assert.IsTrue(dial.GetComponent<BoxCollider>().enabled);
            Assert.IsTrue(dial.face.sharedMaterials[dial.lightSlot].HasProperty("_Glow"));
            foreach(var filter in dial.GetComponentsInChildren<MeshFilter>())
            {
                var mesh=filter.sharedMesh;
                Assert.AreEqual(mesh.subMeshCount,filter.GetComponent<Renderer>().sharedMaterials.Length);
                Assert.Less(mesh.triangles.Length/3,5000);
            }
        }
    }

    [UnityTest]
    public IEnumerator TurnRejectUnlockAndRestore()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var story=Object.FindAnyObjectByType<StoryCampaign>();
        story.Begin();
        var key="TECHIN.test.dials."+System.Guid.NewGuid().ToString("N");
        SupplyTarget Node(string id)=>Object.FindObjectsByType<SupplyTarget>(FindObjectsInactive.Include)
            .Single(t=>t.storyNode==id);
        void Use(SupplyTarget target)
        {
            story.Trail.Move(target.transform.position+Vector3.back*1.35f);
            Physics.SyncTransforms();
            var actor=story.GetComponent<MarketAdventure>();
            Assert.AreSame(target,ProximityTarget.Nearest(story.transform,WorldTarget.Active,actor.Supplies.Winter.InteractionRange));
            target.Interact(actor);
        }
        try
        {
            var moon=Node("dial");
            var sun=Node("sun-dial");
            var wrong=sun.GetComponent<CelestialDial>();
            var right=moon.GetComponent<CelestialDial>();
            var baseRotation=moon.transform.rotation;
            var atRest=wrong.pointer.localRotation;
            var shard=Node("old-dial");
            Use(moon);
            Assert.IsFalse(moon.Activated || right.Turning || shard.isActiveAndEnabled);
            story.Record("letter");
            var winter=story.GetComponent<MarketAdventure>().Supplies.Winter;
            float minutes=winter.Vitals.MinutesLeft;
            Use(sun);
            Assert.IsTrue(wrong.Turning);
            // The first attempt happens before repairing the clock (challenge 19).
            Assert.AreEqual(2,winter.ClockScale);
            Assert.AreEqual(minutes-story.book.searchSeconds*winter.Balance.gameMinutesPerSecond*winter.Rules.clock*winter.ClockScale,
                winter.Vitals.MinutesLeft,.001f);
            minutes=winter.Vitals.MinutesLeft;
            Use(sun);
            Assert.AreEqual(minutes,winter.Vitals.MinutesLeft,"One cost per turn");
            // The editor runner can resume a test before the next game frame.
            float timeout=Time.realtimeSinceStartup+4;
            float peak=0;
            while(wrong.Turning && Time.realtimeSinceStartup<timeout)
            {
                yield return null;
                peak=Mathf.Max(peak,Quaternion.Angle(atRest,wrong.pointer.localRotation));
            }
            Assert.Greater(peak,10);
            Assert.IsFalse(wrong.Turning || shard.isActiveAndEnabled || story.HasEvent("dial"));
            Assert.Less(Quaternion.Angle(atRest,wrong.pointer.localRotation),.1f);

            Use(moon);
            Assert.IsTrue(moon.Activated && right.Turning && shard.isActiveAndEnabled);
            Assert.AreEqual(0,story.Count,"Revealing the shard must not collect it");
            timeout=Time.realtimeSinceStartup+4;
            while(right.Turning && Time.realtimeSinceStartup<timeout) yield return null;
            Assert.IsFalse(right.Turning);
            Assert.IsFalse(story.Trail.Route.seals[0].activeSelf);
            Assert.Less(Quaternion.Angle(right.mount,right.pointer.localRotation),.1f);
            Use(moon);
            Assert.IsTrue(moon.Activated);
            Assert.IsFalse(right.Turning);
            Assert.AreEqual(baseRotation,moon.transform.rotation);
            story.saveKey=key;
            Assert.IsTrue(story.SaveCheckpoint());
            SceneManager.LoadScene("MainWorld");
            yield return null; yield return null;
            story=Object.FindAnyObjectByType<StoryCampaign>();
            story.saveKey=key;
            Assert.IsTrue(story.LoadCheckpoint());
            yield return null; yield return null;
            moon=Node("dial");
            right=moon.GetComponent<CelestialDial>();
            Assert.IsTrue(moon.Activated && Node("old-dial").isActiveAndEnabled);
            Assert.Less(Quaternion.Angle(right.mount,right.pointer.localRotation),.1f);
            Assert.IsFalse(story.Trail.Route.seals[0].activeSelf);
            Use(Node("old-dial"));
            Assert.AreEqual(1,story.Count);
            Assert.IsFalse(story.Collect("old-dial"));
        }
        finally { JourneyFiles.RemoveTestSlot(key); }
        yield return new ExitPlayMode();
    }
}
