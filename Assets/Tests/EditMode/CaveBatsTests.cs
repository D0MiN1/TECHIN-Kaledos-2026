using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class CaveBatsTests : TrailFixture
{
    [UnityTest]
    public IEnumerator VerifyCaveBats()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(10);
        var stop = (CaveBats)station;
        stop.Tick(.1f); Assert.IsTrue(stop.Guarding);
        Place(0,-4);
        ProximityTarget.Nearest(story.transform,WorldTarget.Active,2).Interact(story.GetComponent<MarketAdventure>());
        Place(0,-1); stop.Tick(.1f);
        Assert.IsFalse(stop.Guarding);
        stop.Tick(9); Assert.Zero(stop.Charge);
        yield return new ExitPlayMode();
    }
}
