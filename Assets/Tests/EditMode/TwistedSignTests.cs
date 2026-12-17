using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class TwistedSignTests : TrailFixture
{
    [UnityTest]
    public IEnumerator VerifyTwistedSign()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(4);
        var stop = (TwistedSign)station;
        stop.Tick(.02f);
        Assert.IsTrue(story.Trail.Reversed);
        stop.Tick(4);
        Assert.IsFalse(story.Trail.Reversed);
        stop.Tick(.1f);
        Assert.AreEqual(0,stop.Remaining);
        yield return new ExitPlayMode();
    }
}
