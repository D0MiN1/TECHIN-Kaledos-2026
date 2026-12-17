using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EmeraldMistTests : TrailFixture
{
    [UnityTest]
    public IEnumerator VerifyEmeraldMist()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(9);
        var stop = (EmeraldMist)station;
        Place(4,0); stop.Tick(.1f);
        Assert.Greater(story.transform.position.x,70);
        Place(0,0); stop.Tick(.1f);
        Assert.Less(Vector3.Distance(story.transform.position,story.Trail.StartPoint),.2f);
        yield return new ExitPlayMode();
    }
}
