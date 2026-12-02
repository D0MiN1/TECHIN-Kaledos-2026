using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

public sealed class ExplorerPlayTests
{
    [UnityTest]
    public IEnumerator WalkSprintRecoverAndOpenInventory()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/IsometricLab.unity");
        yield return new EnterPlayMode();
        var player=Object.FindAnyObjectByType<ExplorerController>();
        var adventure=player.GetComponent<MarketAdventure>();
        var keyboard=InputSystem.AddDevice<Keyboard>();
        var start=player.transform.position;
        try
        {
            var motor = player.GetComponent<CharacterController>();
            float settleDeadline = Time.realtimeSinceStartup + 5;
            while (!motor.isGrounded && Time.realtimeSinceStartup < settleDeadline) yield return null;
            Assert.IsTrue(motor.isGrounded, "Wait for the scene and input devices to settle before walking.");
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.LeftShift));
            float until = Time.time + .6f;
            float maxSwing = 0;
            while (Time.time < until)
            {
                yield return null;
                var hip = player.animator.transform.Find("Hip L");
                maxSwing = Mathf.Max(maxSwing, Quaternion.Angle(Quaternion.identity, hip.localRotation));
            }
            Assert.Greater(maxSwing, 10, "The walking leg must visibly swing.");
            var delta=player.transform.position-start;
            Assert.Greater(delta.x,.2f);
            Assert.Greater(delta.z,.2f);
            Assert.Less(player.Stamina,1f);
            float spent=player.Stamina;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            until = Time.time + .5f;
            while (Time.time < until) yield return null;
            Assert.Greater(player.Stamina,spent);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.I));
            float menuDeadline = Time.realtimeSinceStartup + 1;
            while (!adventure.BlocksMovement && Time.realtimeSinceStartup < menuDeadline) yield return null;
            Assert.IsTrue(adventure.BlocksMovement);
        }
        finally { InputSystem.RemoveDevice(keyboard); }
        yield return new ExitPlayMode();
    }
}

