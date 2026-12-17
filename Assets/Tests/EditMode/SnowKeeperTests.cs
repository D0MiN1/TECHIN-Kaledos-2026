using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class SnowKeeperTests : TrailFixture
{
    [UnityTest]
    public IEnumerator VerifySnowKeeper()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(12);
        var stop = (SnowKeeper)station;
        Place(0,-2); stop.Tick(.02f); stop.Answer(24);
        Assert.Less(story.transform.position.x,10);
        Place(0,-2); stop.Tick(.02f); stop.Answer(25);
        Assert.IsTrue(story.HasEvent("challenge-12.completed"));
        yield return new ExitPlayMode();
    }
}
