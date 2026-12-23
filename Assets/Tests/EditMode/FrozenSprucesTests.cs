using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class FrozenSprucesTests : TrailFixture
{
    [UnityTest]
    public IEnumerator VerifyFrozenSpruces()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(11);
        var stop = (FrozenSpruces)station;
        var v=story.GetComponent<MarketAdventure>().Supplies.Winter.Vitals;
        float before=v.Health;
        stop.Tick(.6f); Assert.AreEqual(before,v.Health);
        int VisibleSpikes() => System.Array.FindAll(Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude),
            t=>t.name=="Ice needle").Length;
        Assert.AreEqual(2,VisibleSpikes());
        var warning=stop.Capture();
        story.Trail.Move(ChallengeTrail.Center(11)+Vector3.up);
        stop.Tick(1);
        Assert.AreEqual(before,v.Health);
        stop.Restore(warning);
        Assert.AreEqual(2,VisibleSpikes());
        Place(0,0);
        stop.Tick(1); stop.Tick(2);
        Assert.AreEqual(before-.09f,v.Health,.001f);
        Assert.IsTrue(story.HasEvent("challenge-11.completed"));
        yield return new ExitPlayMode();
    }
}
