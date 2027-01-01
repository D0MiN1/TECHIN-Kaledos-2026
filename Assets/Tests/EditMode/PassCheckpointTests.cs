using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class PassCheckpointTests
{
    [UnityTest]
    public IEnumerator VillageLanternAndCheckpointPreserveGateAndSign()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        string slot="TECHIN.test.pass."+System.Guid.NewGuid().ToString("N");
        try
        {
            var story=Object.FindAnyObjectByType<StoryCampaign>();
            story.Begin();
            void Use(Vector3 position)
            {
                story.Trail.Move(position);
                Physics.SyncTransforms();
                var target=ProximityTarget.Nearest(story.transform,WorldTarget.Active,2);
                Assert.IsInstanceOf<TrailAction>(target, $"Missing target at {position}");
                target.Interact(story.GetComponent<MarketAdventure>());
            }
            Use(new Vector3(-2,0,-5));
            Assert.AreEqual(ChallengeTrail.East,story.transform.position.x,.01f);
            Use(ChallengeTrail.Center(5)+new Vector3(-3,0,-2));
            story.Trail.Move(ChallengeTrail.Center(4));
            yield return null;
            yield return null;
            Assert.IsTrue(story.Trail.Reversed);
            story.saveKey=slot;
            Assert.IsTrue(story.SaveCheckpoint());
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/StoryTrial.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            yield return null;
            story=Object.FindAnyObjectByType<StoryCampaign>();
            story.saveKey=slot;
            Assert.IsTrue(story.LoadCheckpoint());
            Assert.IsTrue(story.Trail.Reversed);
            Assert.IsTrue(story.HasEvent("key.west"));
            var gate=(KeyGate)story.Trail.stops.Find(s=>s.Number==5);
            Assert.IsTrue(gate.Locked);
            Assert.IsFalse(gate.HasPiece(2));
            Use(ChallengeTrail.Center(5)+new Vector3(3,0,-2));
            Use(ChallengeTrail.Center(5)+new Vector3(0,0,1));
            Assert.IsFalse(gate.Locked);
        }
        finally { JourneyFiles.RemoveTestSlot(slot); }
        yield return new ExitPlayMode();
    }
}
