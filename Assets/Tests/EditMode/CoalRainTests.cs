using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class CoalRainTests : TrailFixture
{
    [UnityTest]
    public IEnumerator CindersLeaveTheFurnacesAndLandOnTheTradeRoad()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        story=Object.FindAnyObjectByType<StoryCampaign>();
        story.Begin();
        var rain=(CoalRain)story.Trail.stops.Find(t=>t.Number==3);
        story.Trail.Move(story.Trail.Station(3));
        rain.Tick(0);
        var particles=Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude);
        var coal=System.Array.FindAll(particles,t=>t.name=="Coal" && t.parent.name=="Winter pass");
        Assert.AreEqual(3,coal.Length);
        foreach(var c in coal)
        {
            Assert.That(c.position.x,Is.InRange(35f,39f));
            Assert.AreEqual(74,c.position.z,.01f);
        }
        rain.Tick(.99f);
        foreach(var c in coal) Assert.Less(Vector3.Distance(c.position,story.Trail.Station(3)),2);
        rain.Tick(3.1f);
        foreach(var c in coal) Assert.IsFalse(c.gameObject.activeSelf);
        Assert.IsTrue(story.HasEvent("challenge-03.completed"));
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator VerifyCoalRain()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(3);
        var stop = (CoalRain)station;
        stop.Tick(1.2f);
        Assert.Greater(stop.Age,1);
        stop.Tick(3);
        Assert.IsTrue(story.HasEvent("challenge-03.completed"));
        yield return new ExitPlayMode();
    }
}
