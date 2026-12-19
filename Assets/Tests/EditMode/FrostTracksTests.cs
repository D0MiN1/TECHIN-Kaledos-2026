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
        Place(1.35f*Mathf.Sin(5.5f),5); stop.Tick(.02f);
        Place(0,6); stop.Tick(.02f);
        Assert.IsFalse(story.HasEvent("challenge-06.completed"));
        Place(4,0); stop.Tick(.02f);
        Assert.AreEqual(1,story.GetComponent<MarketAdventure>().Supplies.Winter.Vitals.Wetness);
        Assert.Less(story.transform.position.z,ChallengeTrail.Center(6).z-5);
        for(int i=0;i<=10;i++)
        {
            Place(1.35f*Mathf.Sin(i*.55f),i-5); stop.Tick(.12f);
            if(i==5) stop.Restore(stop.Capture());
        }
        Place(0,6); stop.Tick(.12f);
        Assert.IsTrue(story.HasEvent("challenge-06.completed"));
        yield return new ExitPlayMode();
    }
}
