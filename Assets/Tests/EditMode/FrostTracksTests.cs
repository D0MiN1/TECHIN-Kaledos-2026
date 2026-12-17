using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class FrostTracksTests : TrailFixture
{
    [UnityTest]
    public IEnumerator VerifyFrostTracks()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(6);
        var stop = (FrostTracks)station;
        Assert.IsTrue(stop.Safe(new Vector3(0,0,-5)));
        Place(4,0); stop.Tick(.02f);
        Assert.AreEqual(1,story.GetComponent<MarketAdventure>().Supplies.Winter.Vitals.Wetness);
        Assert.Less(story.transform.position.z,ChallengeTrail.Center(6).z-5);
        yield return new ExitPlayMode();
    }
}
