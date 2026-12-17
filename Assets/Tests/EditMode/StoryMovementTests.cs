using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

public sealed class StoryMovementTests
{
    [UnityTest]
    public IEnumerator WalkForwardFromTheVillageGate()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        var story = Object.FindAnyObjectByType<StoryCampaign>();
        var keyboard = InputSystem.AddDevice<Keyboard>();
        try
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Enter));
            float deadline = Time.realtimeSinceStartup + 2;
            while (story.State != JourneyState.Playing && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.AreEqual(JourneyState.Playing,story.State);
            var motor = story.GetComponent<CharacterController>();
            while (!motor.isGrounded && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.IsTrue(motor.isGrounded);
            var start = story.transform.position;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
            float until = Time.time + .7f;
            while (Time.time < until) yield return null;
            var delta = story.transform.position - start;
            float forward = Vector3.Dot(delta, Camera.main.GetComponent<ExplorerCamera>().GroundDirection(Vector2.up));
            Assert.Greater(forward, 2f, $"Start {start}, displacement {delta}");
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
            deadline = Time.realtimeSinceStartup + 1;
            while (story.State != JourneyState.Paused && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.AreEqual(JourneyState.Paused, story.State);
            var paused = story.transform.position;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.DownArrow));
            yield return null;
            yield return null;
            Assert.AreEqual(paused, story.transform.position);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
            deadline = Time.realtimeSinceStartup + 1;
            while (story.State != JourneyState.Playing && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.AreEqual(JourneyState.Playing, story.State);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.DownArrow));
            until = Time.time + .5f;
            while (Time.time < until) yield return null;
            Assert.Greater(Vector3.Distance(paused, story.transform.position), 1f);
        }
        finally { InputSystem.RemoveDevice(keyboard); }
        yield return new ExitPlayMode();
    }
}
