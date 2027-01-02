using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestRunner;
using UnityEngine.TestTools;

[assembly: TestRunCallback(typeof(JourneyTestSlots))]

// Play-mode fixtures that never explicitly save can now hit a milestone.
// Give them a private slot before their first player update.
public sealed class JourneyTestSlots : ITestRunCallback
{
    string slot;

    public void TestStarted(ITest test)
    {
        if(test.IsSuite) return;
        slot="TECHIN.test.session."+System.Guid.NewGuid();
        SceneManager.sceneLoaded+=Assign;
    }

    void Assign(Scene scene,LoadSceneMode mode)
    {
        if(!Application.isPlaying) return;
        var story=Object.FindAnyObjectByType<StoryCampaign>();
        if(story && story.gameObject.scene==scene) story.saveKey=slot;
    }

    void Clear()
    {
        SceneManager.sceneLoaded-=Assign;
        if(slot!=null) JourneyFiles.RemoveTestSlot(slot);
        slot=null;
    }

    public void TestFinished(ITestResult result) { if(!result.Test.IsSuite) Clear(); }
    public void RunStarted(ITest testsToRun) {}
    public void RunFinished(ITestResult testResults) => Clear();
}

public sealed class AutosaveTests
{
    [Test]
    public void NewestValidSaveWinsAcrossBothSlotsAndTheirBackups()
    {
        string key="TECHIN.test.order."+System.Guid.NewGuid();
        try
        {
            string manual=JourneyFiles.TestPath(key);
            string auto=JourneyFiles.TestPath(key,true);
            string Latest()
            {
                string loaded=null;
                Assert.IsTrue(JourneyFiles.Load(key,json=>{loaded=json;return true;}));
                return loaded;
            }
            Assert.IsTrue(JourneyFiles.Write(key,"first",true));
            Assert.IsTrue(JourneyFiles.Exists(key));
            Assert.AreEqual("first",Latest());
            Assert.IsTrue(JourneyFiles.Write(key,"manual"));
            Assert.IsTrue(JourneyFiles.Write(key,"last",true));
            var now=System.DateTime.UtcNow;
            File.SetLastWriteTimeUtc(auto,now.AddSeconds(3));
            Assert.AreEqual("last",Latest());
            File.SetLastWriteTimeUtc(manual,now.AddSeconds(5));
            Assert.AreEqual("manual",Latest());
            File.WriteAllText(manual,"broken");
            Assert.AreEqual("last",Latest());
            File.WriteAllText(auto,"broken");
            File.SetLastWriteTimeUtc(auto+".bak",now.AddSeconds(2));
            Assert.AreEqual("first",Latest());
        }
        finally { JourneyFiles.RemoveTestSlot(key); }
    }

    [UnityTest]
    public IEnumerator EveryOfficialCompletionEventWritesProgress()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        var story=Object.FindAnyObjectByType<StoryCampaign>();
        StringAssert.StartsWith("TECHIN.test.",story.saveKey);
        story.Begin();
        var events=story.book.quests.SelectMany(q=>q.events)
            .Where(id=>id.StartsWith("challenge-") && id.EndsWith(".completed")).Distinct().ToArray();
        Assert.AreEqual(21,events.Length);
        string file=JourneyFiles.TestPath(story.saveKey,true);
        foreach(var id in events)
        {
            story.Record(id);
            float timeout=Time.realtimeSinceStartup+2;
            while((!File.Exists(file) || !File.ReadAllText(file).Contains(id)) && Time.realtimeSinceStartup<timeout)
                yield return null;
            StringAssert.Contains(id,File.ReadAllText(file));
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator OnlyNewMilestonesSaveAndTheStolenShardIsAtomic()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        var story=Object.FindAnyObjectByType<StoryCampaign>();
        StringAssert.StartsWith("TECHIN.test.",story.saveKey);
        story.Begin();
        string file=JourneyFiles.TestPath(story.saveKey,true);
        var player=story.GetComponent<MarketAdventure>();
        var trail=story.Trail;
        story.Record("challenge-01.encountered");
        Assert.IsFalse(story.Collect("fox-track"));
        story.Record("echo.brass");
        Assert.IsFalse(story.Collect(StolenShard.Id));
        yield return new WaitForSecondsRealtime(.18f);
        Assert.IsFalse(story.CanResume);
        trail.Shadow.Tick(6);
        var elf=trail.Shadow.Runner;
        trail.Move(elf.position+Vector3.back);
        Physics.SyncTransforms();
        elf.GetComponent<TrailAction>().Interact(player);
        Assert.AreEqual(JourneyState.Paused,story.State);
        yield return new WaitForSecondsRealtime(.18f);
        Assert.IsTrue(story.CanResume);
        string snapshot=File.ReadAllText(file);
        StringAssert.Contains("challenge-20.completed",snapshot);
        StringAssert.Contains(StolenShard.Id,snapshot);
        Assert.AreEqual(snapshot,File.ReadAllText(file+".bak"),"No half-finished chase save");
        player.ReturnToWorld();
        story.Record("another-event");
        story.Record("challenge-20.completed");
        Assert.IsFalse(story.Collect(StolenShard.Id));
        yield return new WaitForSecondsRealtime(.18f);
        Assert.AreEqual(snapshot,File.ReadAllText(file));
        player.Supplies.Winter.Vitals.TakeDamage(1);
        story.Record("challenge-02.completed");
        yield return new WaitForSecondsRealtime(.18f);
        Assert.AreEqual(snapshot,File.ReadAllText(file));
        Assert.IsFalse(story.SaveCheckpoint());
        yield return new ExitPlayMode();
    }
}
