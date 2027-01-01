using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EmeraldMistTests : TrailFixture
{
    [UnityTest]
    public IEnumerator OnlyASafeCrossingAwardsTheObjectiveAndTheMistStaysDangerous()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(9);
        const string done="challenge-09.completed";
        void Step(float x,float z) { Place(x,z); station.Tick(.1f); }
        Step(0,-3); Step(0,-1);
        Assert.Less(Vector3.Distance(story.transform.position,story.Trail.StartPoint),.2f);
        Assert.IsFalse(story.HasEvent(done));
        Step(4,3);
        Assert.IsFalse(story.HasEvent(done),"Entering from the far side must not count");
        Step(4,-3); Step(4,-1);
        string save=station.Capture();
        Step(4,-8); Step(4,1); Step(4,3);
        Assert.IsFalse(story.HasEvent(done),"An abandoned attempt must reset");
        station.Restore(save);
        Step(4,1);
        Assert.IsFalse(story.HasEvent(done));
        Step(4,3);
        Assert.IsTrue(story.HasEvent(done));
        Step(0,0);
        Assert.Less(Vector3.Distance(story.transform.position,story.Trail.StartPoint),.2f);
        Assert.IsTrue(story.HasEvent(done));
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator VerifyEmeraldMist()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(9);
        var stop = (EmeraldMist)station;
        Place(4,0); stop.Tick(.1f);
        var mist=GameObject.Find("Emerald vapor").GetComponent<Renderer>();
        Assert.AreEqual("TECHIN/Emerald Vapor",mist.sharedMaterial.shader.name);
        Assert.IsInstanceOf<Texture3D>(mist.sharedMaterial.GetTexture("_Grain"));
        Assert.AreEqual(ChallengeTrail.Center(9).y,mist.bounds.min.y,.001f);
        Assert.AreEqual(Mathf.Sqrt(4.6f),mist.bounds.size.x/2.28f,.001f);
        Assert.Greater(story.transform.position.x,70);
        Place(0,0); stop.Tick(.1f);
        Assert.Less(Vector3.Distance(story.transform.position,story.Trail.StartPoint),.2f);
        yield return new ExitPlayMode();
    }
}
