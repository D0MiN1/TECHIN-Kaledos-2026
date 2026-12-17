using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class FallingLaughterTests : TrailFixture
{
    [UnityTest]
    public IEnumerator VerifyFallingLaughter()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(14);
        var stop = (FallingLaughter)station;
        Place(4,-5); stop.Tick(.2f); stop.Tick(8);
        Assert.IsTrue(story.HasEvent("challenge-14.completed"));
        yield return new ExitPlayMode();
    }
}
