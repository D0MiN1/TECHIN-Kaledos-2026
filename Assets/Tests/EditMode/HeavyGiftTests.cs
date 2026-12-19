using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class HeavyGiftTests
{
    const string Scene="Assets/Scenes/MainWorld.unity";

    static void MeetKeeper(StoryCampaign story)
    {
        story.Trail.Move(new Vector3(0,11,160));
        var keeper=story.Trail.stops.OfType<SnowKeeper>().Single();
        keeper.Tick(.01f);
        keeper.Answer(25);
        Assert.IsTrue(story.Trail.Gift.Carrying);
    }

    [UnityTest]
    public IEnumerator WeightPauseCheckpointAndOneDelivery()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var s=Object.FindAnyObjectByType<StoryCampaign>();
        string key="TECHIN.test.gift."+System.Guid.NewGuid().ToString("N");
        try
        {
            s.Begin();
            var g=s.Trail.Gift;
            g.Handoff();
            Assert.IsFalse(g.Carrying);
            MeetKeeper(s);
            Assert.AreEqual(2,g.Kg);
            var parcel=GameObject.Find("Keeper's parcel").transform;
            Assert.Less(s.transform.InverseTransformPoint(parcel.position).z,-.3f);
            g.Tick(2.99f);
            Assert.AreEqual(1,g.SpeedFactor);
            s.Pause(true);
            g.Tick(30);
            Assert.Zero(g.Stage);
            s.Pause(false);
            g.Tick(.02f);
            Assert.AreEqual(4,g.Kg);
            g.Tick(4.5f);
            Assert.AreEqual(2,g.Stage);
            g.Handoff();
            Assert.AreEqual(2,g.Stage);
            s.saveKey=key;
            Assert.IsTrue(s.SaveCheckpoint());
            SceneManager.LoadScene("MainWorld");
            yield return null; yield return null;
            s=Object.FindAnyObjectByType<StoryCampaign>();
            s.saveKey=key;
            Assert.IsTrue(s.LoadCheckpoint());
            g=s.Trail.Gift;
            Assert.IsTrue(g.Carrying);
            Assert.AreEqual(2,g.Stage);
            g.Tick(1.5f);
            Assert.AreEqual(3,g.Stage);
            g.Tick(100);
            Assert.AreEqual(12,g.Kg);
            Assert.AreEqual(.6f,g.SpeedFactor,.001f);
            var beacon=GameObject.Find("beacon").GetComponent<SupplyTarget>();
            Assert.IsFalse(g.Deliver(beacon));
            s.Trail.Move(beacon.transform.position+Vector3.back);
            Physics.SyncTransforms();
            beacon.Interact(s.GetComponent<MarketAdventure>());
            Assert.IsTrue(g.Delivered);
            Assert.IsFalse(g.Carrying);
            Assert.IsFalse(g.Deliver(beacon));
            Assert.AreEqual(1,g.SpeedFactor);
            Assert.AreEqual(JourneyState.Playing,s.State);
            Assert.IsTrue(s.SaveCheckpoint());
            SceneManager.LoadScene("MainWorld");
            yield return null; yield return null;
            s=Object.FindAnyObjectByType<StoryCampaign>();
            s.saveKey=key;
            Assert.IsTrue(s.LoadCheckpoint());
            Assert.IsTrue(s.Trail.Gift.Delivered);
            Assert.IsFalse(s.Trail.Gift.Carrying);
            Assert.IsTrue(s.Complete(s.book.quests.Single(q=>q.events.Contains("challenge-16.completed"))));
        }
        finally { JourneyFiles.RemoveTestSlot(key); }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator LoadedWalkOnDriftAndBridge()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var s=Object.FindAnyObjectByType<StoryCampaign>();
        s.Begin();
        MeetKeeper(s);
        s.Trail.Gift.Tick(20);
        Camera.main.GetComponent<ThirdPersonCamera>().yaw=0;
        var keyboard=InputSystem.AddDevice<Keyboard>();
        var controller=s.GetComponent<ExplorerController>();
        try
        {
            s.Trail.Move(new Vector3(-2,0,37));
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W));
            float deadline=Time.time+2;
            while(controller.Speed<1.38f && Time.time<deadline) yield return null;
            Assert.IsTrue(StickySnowdrift.Covers(s.transform.position));
            Assert.AreEqual(1.5f,controller.Speed,.12f);
            s.Trail.Move(new Vector3(-8,0,109));
            deadline=Time.time+1;
            while(controller.Speed<2.9f && Time.time<deadline) yield return null;
            Assert.AreEqual(3,controller.Speed,.12f);
            deadline=Time.time+9;
            while(s.transform.position.z<129 && Time.time<deadline) yield return null;
            Assert.GreaterOrEqual(s.transform.position.z,129,$"On bridge: {s.transform.position}, speed {controller.Speed}, key {keyboard.wKey.isPressed}");
            Assert.Greater(s.transform.position.y,5.9f);
            Assert.IsTrue(s.Trail.Gift.Carrying);
        }
        finally { InputSystem.RemoveDevice(keyboard); }
        yield return new ExitPlayMode();
    }
}
