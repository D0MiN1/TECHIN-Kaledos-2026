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
    public IEnumerator TabTogglesInventoryAndKLeavesTheWorldRunning()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        var player=Object.FindAnyObjectByType<MarketAdventure>();
        player.Story.Begin();
        var keyboard=InputSystem.AddDevice<Keyboard>();
        try
        {
            foreach(var (key,open) in new[]{(Key.K,false),(Key.Tab,true),(Key.Tab,false),(Key.I,true),(Key.Escape,false)})
            {
                int ticks=0;
                _=keyboard[key].wasPressedThisFrame;
                void Press()
                {
                    if(InputState.currentUpdateType!=InputUpdateType.Dynamic || ticks>=2) return;
                    InputState.Change(keyboard,ticks++==0?new KeyboardState(key):new KeyboardState());
                    keyboard.MakeCurrent();
                }
                InputSystem.onAfterUpdate+=Press;
                try
                {
                    float deadline=Time.realtimeSinceStartup+3;
                    while(ticks<2 && Time.realtimeSinceStartup<deadline) yield return null;
                    Assert.AreEqual(2,ticks);
                    Assert.AreEqual(open,player.InventoryOpen,key.ToString());
                    Assert.AreEqual(open?JourneyState.Paused:JourneyState.Playing,player.Story.State);
                }
                finally { InputSystem.onAfterUpdate-=Press; }
            }
        }
        finally { InputSystem.RemoveDevice(keyboard); }
        yield return new ExitPlayMode();
    }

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
            Assert.Greater(player.Speed,5f);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            until = Time.time + .5f;
            while (Time.time < until) yield return null;
            Assert.Less(player.Speed,.1f);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.I));
            float menuDeadline = Time.realtimeSinceStartup + 1;
            while (!adventure.BlocksMovement && Time.realtimeSinceStartup < menuDeadline) yield return null;
            Assert.IsTrue(adventure.BlocksMovement);
        }
        finally { InputSystem.RemoveDevice(keyboard); }
        yield return new ExitPlayMode();
    }
}
