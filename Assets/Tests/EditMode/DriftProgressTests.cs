using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class DriftProgressTests
{
    static void Place(StoryCampaign story, Vector3 feet)
    {
        var motor = story.GetComponent<CharacterController>();
        motor.enabled = false;
        story.transform.position = feet;
        motor.enabled = true;
        Physics.SyncTransforms();
    }

    [UnityTest]
    public IEnumerator RestoringInsideTheDriftPreservesTheObjectiveAndThePhysicalEffect()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        var story = Object.FindAnyObjectByType<StoryCampaign>();
        var definition = StickySnowdrift.Definition;
        var quest = story.book.quests.Single(q => q.events.Contains(definition.CompletionEvent));
        string slot = "TECHIN.test.drift." + System.Guid.NewGuid();
        try
        {
            story.Begin();
            Assert.AreEqual(ChallengePhase.Available, definition.Phase(story.HasEvent));
            var zone = Object.FindAnyObjectByType<StickySnowdrift>().transform;
            Place(story, zone.position + Vector3.up*.08f);
            yield return null; yield return null;
            Assert.AreEqual(ChallengePhase.Encountered, definition.Phase(story.HasEvent));
            story.saveKey = slot;
            story.SaveCheckpoint();
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/StoryTrial.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null; yield return null;
            story = Object.FindAnyObjectByType<StoryCampaign>();
            story.saveKey = slot;
            Assert.IsTrue(story.LoadCheckpoint());
            int signals = 0;
            story.StoryEvent += id => { if(id == definition.EncounterEvent || id == definition.CompletionEvent) signals++; };
            yield return null; yield return null;
            Assert.IsFalse(story.Complete(quest));
            Assert.AreEqual(0, signals);
            zone = Object.FindAnyObjectByType<StickySnowdrift>().transform;
            Place(story, zone.TransformPoint(new Vector3(0,.08f,-1.5f)));
            float deadline = Time.realtimeSinceStartup + 1;
            while (!story.Complete(quest) && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.IsTrue(story.Complete(quest), $"phase={definition.Phase(story.HasEvent)} state={story.State} signals={signals} pos={story.transform.position} covered={StickySnowdrift.Covers(story.transform.position)}");
            Place(story,zone.position);
            yield return null; yield return null;
            Assert.IsTrue(StickySnowdrift.Covers(story.transform.position));
            Assert.AreEqual(1, signals);
            story.SaveCheckpoint();
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/StoryTrial.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null; yield return null;
            story = Object.FindAnyObjectByType<StoryCampaign>();
            story.saveKey = slot;
            Assert.IsTrue(story.LoadCheckpoint());
            Assert.IsTrue(story.Complete(quest), $"phase={definition.Phase(story.HasEvent)} state={story.State} signals={signals} pos={story.transform.position} covered={StickySnowdrift.Covers(story.transform.position)}");
            Assert.AreEqual(ChallengePhase.Completed,definition.Phase(story.HasEvent));
        }
        finally { JourneyFiles.RemoveTestSlot(slot); PlayerPrefs.Save(); }
        yield return new ExitPlayMode();
    }
}
