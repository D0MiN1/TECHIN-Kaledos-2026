using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class EchoTests
{
    [UnityTest]
    public IEnumerator EchoFollowsTheCutInsteadOfTheCliff()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        var s=Object.FindAnyObjectByType<StoryCampaign>();
        s.Begin();
        int frame=Time.frameCount;
        yield return new WaitUntil(()=>Time.frameCount>=frame+2);
        var route=s.Trail.Route;
        var player=s.GetComponent<MarketAdventure>();
        for(int i=0;i<2;i++)
        {
            var bell=route.bells[i];
            s.Trail.Move(bell.position-bell.forward*1.6f);
            Physics.SyncTransforms();
            bell.GetComponent<TrailAction>().Interact(player);
            player.ReturnToWorld();
        }
        Assert.AreEqual(2,route.Voices);
        var star=System.Array.Find(route.shards,n=>n.storyNode=="hoarfrost");
        s.Trail.Move(star.transform.position+Vector3.forward*.94f);
        Physics.SyncTransforms();
        star.Interact(player);
        Assert.IsTrue(s.HasShard("hoarfrost"));
        s.Trail.Move(new Vector3(-8,0,81));
        Assert.IsTrue(route.SoundCompass());
        Assert.AreSame(route.bells[2],route.Bearing);
        Assert.Less(route.EchoPoint(5).z,79,"Follow the bend south to the tunnel");
        Assert.That(route.EchoPoint(13).z,Is.InRange(70f,74f));
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator RingEachBellOnceAndRestoreTheChord()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        var s=Object.FindAnyObjectByType<StoryCampaign>();
        var p=s.GetComponent<MarketAdventure>();
        var r=s.Trail.Route;
        var key="TECHIN.test.chord."+System.Guid.NewGuid().ToString("N");
        try
        {
            s.Begin();
            yield return null; yield return null;
            Assert.IsTrue(r.SoundCompass());
            Assert.AreSame(r.bells[0],r.Bearing);
            Assert.AreEqual(18,r.Cooldown,.2f);
            Assert.IsFalse(r.SoundCompass());
            for(int i=0;i<3;i++)
            {
                var t=r.bells[i];
                // Stand at the front of the bell. From the path the moving penguins
                // can legitimately be closer to the player than the bell is.
                s.Trail.Move(t.position-t.forward*.94f);
                Physics.SyncTransforms();
                var target=ProximityTarget.Nearest(s.transform,WorldTarget.Active,2.8f);
                Assert.IsNotNull(target);
                Assert.AreSame(t.GetComponent<TrailAction>(),target,$"Bell {i} at {t.position}");
                p.Supplies.Winter.Vitals.Health=.25f;
                target.Interact(p);
                Assert.AreEqual(i+1,r.Voices);
                Assert.AreEqual(i+1,s.Trail.Gate.Count);
                Assert.AreEqual(.49f,p.Supplies.Winter.Vitals.Health,.001f);
                float left=r.Cooldown;
                yield return null; yield return null;
                Assert.AreEqual(left,r.Cooldown);
                p.ReturnToWorld();
                target.Interact(p);
                Assert.AreEqual(.49f,p.Supplies.Winter.Vitals.Health,.001f);
                p.ReturnToWorld();
            }
            s.saveKey=key;
            Assert.IsTrue(s.SaveCheckpoint());
            SceneManager.LoadScene("MainWorld");
            yield return null; yield return null;
            s=Object.FindAnyObjectByType<StoryCampaign>();
            s.saveKey=key;
            Assert.IsTrue(s.LoadCheckpoint());
            yield return null; yield return null;
            r=s.Trail.Route;
            Assert.AreEqual(3,r.Voices);
            Assert.IsTrue(s.Trail.Gate.Locked);
            Assert.AreEqual(3,s.Trail.Gate.Count);
            var v=s.GetComponent<MarketAdventure>().Supplies.Winter.Vitals;
            float before=v.Health;
            Assert.IsTrue(r.SoundCompass());
            Assert.AreEqual(9,r.Cooldown,.2f);
            Assert.AreEqual(before,v.Health,.001f);
            Assert.Zero(s.Count);
        }
        finally { JourneyFiles.RemoveTestSlot(key); }
        yield return new ExitPlayMode();
    }
}
