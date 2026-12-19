using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class LostPenguinsTests : TrailFixture
{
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
