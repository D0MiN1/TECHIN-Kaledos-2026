using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

public sealed class SnowdriftTests
{
    [UnityTest]
    public IEnumerator MarketDriftsMatchTheirVisibleFootprintsAndAllowDetours()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        yield return new EnterPlayMode();
        var drifts = Object.FindObjectsByType<StickySnowdrift>(FindObjectsInactive.Exclude);
        Assert.AreEqual(3, drifts.Length);
        foreach (var drift in drifts)
        {
            Assert.IsNotNull(drift.GetComponent<MeshFilter>().sharedMesh);
            Assert.IsTrue(StickySnowdrift.Covers(drift.transform.TransformPoint(new Vector3(.9f,0,0))));
            Assert.IsFalse(StickySnowdrift.Covers(drift.transform.TransformPoint(new Vector3(.9f,0,.9f))));
            Assert.IsFalse(StickySnowdrift.Covers(drift.transform.position + Vector3.up*3));
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator WalkRunAndCrouchAtHalfSpeedInOverlappingDrifts()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/IsometricLab.unity");
        yield return new EnterPlayMode();
        var player = Object.FindAnyObjectByType<ExplorerController>();
        var motor = player.GetComponent<CharacterController>();
        Camera.main.GetComponent<IsometricCamera>().yaw = 0;
        var patch = new GameObject("Test drift");
        var runway = GameObject.CreatePrimitive(PrimitiveType.Cube);
        runway.transform.position = new Vector3(40,-.5f,0);
        runway.transform.localScale = new Vector3(10,1,30);
        patch.transform.position = new Vector3(40,0,0);
        patch.transform.localScale = new Vector3(30,1,30);
        patch.AddComponent<StickySnowdrift>();
        new GameObject("Overlap").AddComponent<StickySnowdrift>().transform.SetParent(patch.transform,false);
        var pad = InputSystem.AddDevice<Gamepad>();
        try
        {
            for (int mode = 0; mode < 3; mode++)
            {
                patch.SetActive(false);
                motor.enabled = false;
                player.transform.position = new Vector3(40,.05f,-5);
                motor.enabled = true;
                var state = new GamepadState { leftStick = Vector2.up };
                if (mode == 1) state = state.WithButton(GamepadButton.LeftStick);
                if (mode == 2) state = state.WithButton(GamepadButton.East);
                InputSystem.QueueStateEvent(pad,state);
                float until = Time.time+.55f;
                while (Time.time < until) yield return null;
                float ordinary = player.Speed, stamina = player.Stamina;
                Assert.Greater(ordinary,1);
                patch.SetActive(true);
                until = Time.time+.2f;
                while (Time.time < until) yield return null;
                Assert.That(player.Speed / ordinary, Is.EqualTo(.5f).Within(.025f));
                if (mode == 1) Assert.Less(player.Stamina,stamina);
                patch.SetActive(false);
                until = Time.time+.15f;
                while (Time.time < until) yield return null;
                Assert.That(player.Speed / ordinary, Is.EqualTo(1f).Within(.04f));
            }
        }
        finally { InputSystem.RemoveDevice(pad); Object.Destroy(patch); Object.Destroy(runway); }
        yield return new ExitPlayMode();
    }
}
