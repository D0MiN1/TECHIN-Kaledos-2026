using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class BlizzardBanksTests : TrailFixture
{
    static MeshFilter[] Banks() => Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Exclude)
        .Where(m=>m.name=="Blizzard bank").OrderBy(m=>m.transform.position.z).ToArray();

    [UnityTest]
    public IEnumerator VerifyBlizzardBanks()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(8);
        var stop=(BlizzardBanks)station;
        var winter=story.GetComponent<MarketAdventure>().Supplies.Winter;
        stop.Tick(.02f);
        Assert.AreEqual(WinterSky.Blizzard,winter.Sky);
        Assert.IsFalse(stop.Blocked,"No full-height wall on the first frame");
        stop.Tick(.78f);
        var banks=Banks();
        Assert.AreEqual(2,banks.Length);
        float Top(int i) => banks[i].sharedMesh.vertices.Max(v=>v.y)+.36f;
        Assert.That(Top(0),Is.InRange(.18f,.6f));
        Assert.Greater(Top(0),Top(1),"Second drift should fill later");
        var spans=banks[0].GetComponents<BoxCollider>();
        Assert.IsTrue(spans.First().enabled);
        Assert.IsFalse(spans.Last().enabled,"The downwind edge should still be clear");
        float first=Top(0);
        stop.Tick(0);
        Assert.AreEqual(first,Top(0),"Snow must stop while paused");
        stop.Tick(2);
        Assert.IsTrue(stop.Blocked);
        Assert.That(Top(0),Is.InRange(.65f,.82f));
        Assert.IsTrue(spans.All(c=>c.enabled && Mathf.Abs(c.size.y-.72f)<.001f));
        winter.Simulate(34);
        stop.Tick(.2f);
        Assert.IsTrue(stop.Blocked,"Wind should clear the surface gradually");
        stop.Tick(.72f);
        Assert.Less(Top(0),.7f);
        stop.Tick(1);
        Assert.IsFalse(stop.Blocked);
        Assert.IsEmpty(Banks());
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator SnowLeavesRoomForStandingTravellerThenSettles()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(8);
        Place(0,-2);
        var stop=(BlizzardBanks)station;
        stop.Tick(3);
        var spans=Banks()[0].GetComponents<BoxCollider>();
        Assert.IsTrue(spans.First().enabled);
        Assert.IsFalse(spans[4].enabled || spans[5].enabled,"Snow must not push the player up");
        Place(0,-4);
        stop.Tick(.16f);
        Assert.That(spans[4].size.y,Is.InRange(.1f,.3f));
        stop.Tick(.62f);
        Assert.IsTrue(spans.All(c=>c.enabled && Mathf.Abs(c.size.y-.72f)<.001f));
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator CrosswindClearsAfterTwoJumpsWithoutAwardingAShard()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        story=Object.FindAnyObjectByType<StoryCampaign>();
        story.Begin();
        var trail=story.Trail;
        var stop=trail.stops.OfType<BlizzardBanks>().Single();
        var centre=trail.Station(8);
        void Step(float x,float z,float y,float dt)
        {
            trail.Move(centre+new Vector3(x,y,z));
            stop.Tick(dt);
        }
        Step(8,-10,0,.8f);
        Assert.IsTrue(stop.Blocked);
        Assert.IsFalse(story.HasEvent("challenge-08.encountered"));
        Step(2,-4,0,2);
        Assert.IsTrue(story.HasEvent("challenge-08.encountered"));
        Physics.SyncTransforms();
        var motor=story.GetComponent<CharacterController>();
        for(int i=0;i<32;i++) motor.Move(new Vector3(0,-.04f,.1f));
        Assert.Less(motor.transform.position.z,centre.z-2.45f,"Walking into the first bank must stop the player");
        stop.Tick(.1f);
        foreach(float z in new[]{-2f,3f})
        {
            Step(2,z-.45f,.97f,.1f);
            Step(2,z+.45f,.97f,.1f);
            Step(2,z+1,0,.1f);
        }
        Assert.IsTrue(story.HasEvent("challenge-08.completed"));
        Assert.IsTrue(stop.Blocked);
        stop.Tick(.8f);
        Assert.IsTrue(stop.Blocked);
        stop.Tick(1.1f);
        Assert.IsFalse(stop.Blocked);
        Assert.IsEmpty(Banks());
        Assert.IsFalse(trail.Route.shards.Single(t=>t.storyNode=="deep-snow").isActiveAndEnabled);
        Assert.IsFalse(story.Collect("deep-snow"));
        Assert.Zero(story.Count);
        yield return new ExitPlayMode();
    }
}
