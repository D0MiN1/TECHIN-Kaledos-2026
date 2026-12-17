using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class CoalRainTests : TrailFixture
{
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
