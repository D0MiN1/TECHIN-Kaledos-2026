using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

public sealed class TraversalTests
{
    private static void Place(CharacterController motor, float x, float z)
    {
        motor.enabled = false;
        motor.transform.position = new Vector3(x, .05f, z);
        motor.enabled = true;
        Physics.SyncTransforms();
    }

    [UnityTest]
    public IEnumerator ClimbStepsJumpAndLandWithController()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/IsometricLab.unity");
        yield return new EnterPlayMode();
        var player = Object.FindAnyObjectByType<ExplorerController>();
        var motor = player.GetComponent<CharacterController>();
        Camera.main.GetComponent<IsometricCamera>().yaw = 0;
        var pad = InputSystem.AddDevice<Gamepad>();
        try
        {
            Place(motor, -7, -6.5f);
            var forward = new GamepadState { leftStick = Vector2.up };
            InputSystem.QueueStateEvent(pad, forward);
            float timeout = Time.time + 3;
            while (player.transform.position.z < -.65f && Time.time < timeout) yield return null;
            Assert.Greater(player.transform.position.y, .85f, "Climb the staircase");
            InputSystem.QueueStateEvent(pad, forward.WithButton(GamepadButton.South));
            float peak = player.transform.position.y;
            timeout = Time.time + 2;
            while (player.transform.position.z < 1.8f && Time.time < timeout)
            {
                yield return null;
                peak = Mathf.Max(peak, player.transform.position.y);
            }
            InputSystem.QueueStateEvent(pad, new GamepadState());
            timeout = Time.time + .7f;
            while (Time.time < timeout) yield return null;
            Assert.Greater(peak, 1.75f, "Jump across the gap");
            Assert.That(player.transform.position.y, Is.EqualTo(1.35f).Within(.12f));
            Assert.IsTrue(motor.isGrounded);
        }
        finally { InputSystem.RemoveDevice(pad); }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator CrouchForClearanceBlockWallAndClimbRamp()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/IsometricLab.unity");
        yield return new EnterPlayMode();
        var player = Object.FindAnyObjectByType<ExplorerController>();
        var motor = player.GetComponent<CharacterController>();
        Camera.main.GetComponent<IsometricCamera>().yaw = 0;
        var kb = InputSystem.AddDevice<Keyboard>();
        try
        {
            Place(motor, 5.75f, -7);
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.W));
            float timeout = Time.time + 1;
            while (Time.time < timeout) yield return null;
            Assert.That(player.transform.position.z, Is.InRange(-5.6f, -4.9f), "Lintel blocks standing entry");
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.W, Key.LeftCtrl));
            timeout = Time.time + 1.8f;
            while (player.transform.position.z < -4 && Time.time < timeout) yield return null;
            Assert.Greater(player.transform.position.z, -4.2f);
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D));
            timeout = Time.time + .6f;
            while (Time.time < timeout) yield return null;
            Assert.IsTrue(player.IsCrouched, "Ceiling blocks standing");
            Assert.Less(player.transform.position.x, 6.2f, "Side wall holds");
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.W));
            timeout = Time.time + 1.4f;
            while (player.IsCrouched && Time.time < timeout) yield return null;
            Assert.IsFalse(player.IsCrouched, "Stand after leaving lintel");
            Place(motor, -4, -2.6f);
            timeout = Time.time + 1.5f;
            while (player.transform.position.z < 2 && Time.time < timeout) yield return null;
            Assert.Greater(player.transform.position.y, .8f, $"Climb ramp: pos={player.transform.position}, speed={player.Speed}, crouch={player.IsCrouched}, W={kb.wKey.isPressed}, dt={Time.deltaTime}, blocks={player.GetComponent<MarketAdventure>().BlocksInput}");
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.I, Key.W));
            yield return null;
            yield return null;
            Vector3 paused = player.transform.position;
            timeout = Time.time + .3f;
            while (Time.time < timeout) yield return null;
            Assert.AreEqual(paused, player.transform.position);
        }
        finally { InputSystem.RemoveDevice(kb); }
        yield return new ExitPlayMode();
    }
}
