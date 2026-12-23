using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class LostPenguinsTests : TrailFixture
{
    [UnityTest]
    public IEnumerator GiftTurnsTheFlockIntoGuides()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        story=Object.FindAnyObjectByType<StoryCampaign>();
        story.Begin();
        var trail=story.Trail;
        var flock=(LostPenguins)trail.stops.Find(t=>t.Number==13);
        var bell=trail.Route.bells[1].position;
        trail.Move(bell+Vector3.back*1.6f);
        var actor=story.GetComponent<CharacterController>();
        actor.Move(Vector3.down*.24f);
        Assert.Less(actor.transform.position.y,.25f);
        story.Record("challenge-04.completed");
        story.Record("challenge-11.completed");
        // Let the flock reach the traveller before the gift. One starts next to the bell already.
        trail.Move(bell+new Vector3(-2,0,-5));
        for(int i=0;i<24;i++) flock.Tick(.05f);
        var bird=GameObject.Find("Penguin").transform;
        var before=bird.position;
        flock.Give();
        Assert.IsTrue(flock.Paid);
        Assert.AreEqual(before,bird.position);
        flock.Tick(.05f);
        Assert.That(Vector3.Distance(before,bird.position),Is.InRange(.01f,.14f));
        story.Record("echo.lake");
        var waiting=bird.position;
        trail.Move(bell+Vector3.forward*9);
        for(int i=0;i<50;i++) flock.Tick(.1f);
        Assert.AreEqual(waiting.x,bird.position.x,.01f);
        Assert.AreEqual(waiting.z,bird.position.z,.01f);
        trail.Move(new Vector3(-36,0,89));
        for(int i=0;i<50;i++) flock.Tick(.1f);
        Assert.Less(Vector3.Distance(bird.position,new Vector3(-39,0,83)),2.8f);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator VerifyLostPenguins()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(13);
        var stop = (LostPenguins)station;
        story.Record("challenge-04.completed");
        stop.Tick(.01f);
        stop.Give();
        Assert.IsFalse(stop.Paid);
        story.Record("challenge-05.completed"); story.Record("challenge-12.completed");
        stop.Tick(.01f);
        int before=stop.Points;
        stop.Give(); stop.Give();
        Assert.AreEqual(before-1,stop.Points);
        Assert.IsTrue(stop.Paid);
        yield return new ExitPlayMode();
    }
}
