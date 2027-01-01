using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class IcicleTests
{
    const string Scene = "Assets/Scenes/StoryTrial.unity";
    static FallingIcicle Forest() => Object.FindObjectsByType<FallingIcicle>(FindObjectsInactive.Exclude)
        .Single(ice=>ice.rockId=="forest-ledge");
    static void Place(StoryCampaign story, Vector3 feet)
    {
        var motor=story.GetComponent<CharacterController>(); motor.enabled=false;
        story.transform.position=feet; motor.enabled=true; Physics.SyncTransforms();
    }

    [UnityTest]
    public IEnumerator ProximityFullSecondPauseAndDodge()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode(); yield return null;
        var story=Object.FindAnyObjectByType<StoryCampaign>();
        story.Begin();
        var ice=Forest();
        var vitals=story.GetComponent<MarketAdventure>().Supplies.Winter.Vitals;
        var origin=ice.transform.position;
        Place(story,origin+Vector3.forward*(ice.challenge.triggerRadius+.1f));
        ice.Advance(.1f);
        Assert.AreEqual(FallingIcicle.Phase.Waiting,ice.State);
        Place(story,origin+Vector3.forward*(ice.challenge.triggerRadius-.1f));
        ice.Advance(.1f);
        ice.Advance(.25f);
        Assert.Greater(Quaternion.Angle(Quaternion.identity,ice.spike.localRotation),1f);
        story.Pause(true);
        ice.Advance(3);
        Assert.AreEqual(.25f,ice.Capture().elapsed);
        story.Pause(false);
        Place(story,origin+Vector3.forward*3);
        ice.Advance(.749f);
        Assert.AreEqual(FallingIcicle.Phase.Shaking,ice.State);
        ice.Advance(.0011f);
        Assert.AreEqual(FallingIcicle.Phase.Falling,ice.State);
        float startY=ice.spike.position.y;
        ice.Advance(.2f);
        Assert.Less(ice.spike.position.y,startY);
        float health=vitals.Health;
        ice.Advance(1);
        Assert.AreEqual(health,vitals.Health);
        Assert.AreEqual(FallingIcicle.Phase.Spent,ice.State);
        Assert.IsTrue(story.HasEvent(ice.challenge.CompletionEvent));
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator BridgeApproachCatchesStraightRunsButLeavesAnEscape()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode(); yield return null;
        var story=Object.FindAnyObjectByType<StoryCampaign>();
        story.Begin(); yield return null;
        var ice=Forest();
        var motor=story.GetComponent<CharacterController>();
        var vitals=story.GetComponent<MarketAdventure>().Supplies.Winter.Vitals;
        var origin=ice.transform.position;
        Assert.Less(ice.spike.GetComponent<Renderer>().bounds.size.y,.46f);
        foreach(float speed in new[]{5f,7.25f})
        {
            foreach(bool dodge in new[]{false,true})
            {
                ice.Restore(default);
                float dt=Time.deltaTime;
                float distance=speed*1.17f;
                Place(story,origin+Vector3.up*.04f-Vector3.forward*(distance+speed*dt));
                motor.Move(Vector3.forward*(speed*dt));
                ice.Advance(dt);
                Assert.AreEqual(FallingIcicle.Phase.Shaking,ice.State,$"Speed {speed}, position {story.transform.position}");
                float health=vitals.Health;
                for(int frame=1;frame<=30;frame++)
                {
                    float t=frame*.05f;
                    Place(story,origin+new Vector3(dodge?Mathf.Min(1.48f,t*2):.57f,.04f,speed*t-distance));
                    ice.Advance(.05f);
                }
                Assert.AreEqual(FallingIcicle.Phase.Spent,ice.State);
                Assert.AreEqual(dodge?health:health-ice.challenge.damage,vitals.Health,.0001f);
            }
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator SavedWarningResumesAndCanHitOnlyOnce()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode(); yield return null;
        var story=Object.FindAnyObjectByType<StoryCampaign>(); story.Begin();
        var ice=Forest(); Place(story,ice.transform.position);
        ice.Advance(.01f); ice.Advance(.375f);
        string key="TECHIN.test.icicle."+System.Guid.NewGuid();
        try
        {
            story.saveKey=key; story.SaveCheckpoint();
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/StoryTrial.unity",new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            story=Object.FindAnyObjectByType<StoryCampaign>(); story.saveKey=key;
            Assert.IsTrue(story.LoadCheckpoint());
            ice=Forest();
            Assert.AreEqual(FallingIcicle.Phase.Shaking,ice.State);
            Assert.AreEqual(.375f,ice.Capture().elapsed);
            var vitals=story.GetComponent<MarketAdventure>().Supplies.Winter.Vitals;
            float health=vitals.Health;
            ice.Advance(2); ice.Advance(2);
            Assert.AreEqual(health-ice.challenge.damage,vitals.Health,.00001f);
            story.SaveCheckpoint();
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/StoryTrial.unity",new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            story=Object.FindAnyObjectByType<StoryCampaign>(); story.saveKey=key;
            Assert.IsTrue(story.LoadCheckpoint());
            ice=Forest();
            Assert.AreEqual(FallingIcicle.Phase.Spent,ice.State);
            Assert.IsFalse(ice.spike.gameObject.activeSelf);
            Assert.IsFalse(ice.enabled);
        }
        finally { JourneyFiles.RemoveTestSlot(key); PlayerPrefs.Save(); }
        yield return new ExitPlayMode();
    }
}
