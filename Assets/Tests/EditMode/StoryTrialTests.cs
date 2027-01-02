using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class StoryTrialTests
{
    const string Scene = "Assets/Scenes/StoryTrial.unity";
    static SupplyTarget Use(StoryCampaign story,string id)
    {
        var node = Object.FindObjectsByType<SupplyTarget>(FindObjectsInactive.Exclude).Single(n=>n.storyNode==id);
        var motor = story.GetComponent<CharacterController>();
        motor.enabled=false;
        story.transform.position=node.transform.position+new Vector3(-.35f,.2f,-.7f);
        motor.enabled=true;
        Physics.SyncTransforms();
        Assert.IsTrue(ProximityTarget.Reachable(story.transform,node,node.Range),id);
        node.Interact(story.GetComponent<MarketAdventure>());
        return node;
    }

    [Test]
    public void TrialPlacesEachCatalogIdOnce()
    {
        EditorSceneManager.OpenScene(Scene);
        var book=Object.FindAnyObjectByType<StoryCampaign>().book;
        var ids=book.shards.Select(s=>s.id).ToArray();
        Assert.AreEqual(12,ids.Length);
        Assert.AreEqual(12,new HashSet<string>(ids).Count);
        var targets=Object.FindObjectsByType<SupplyTarget>(FindObjectsInactive.Exclude);
        CollectionAssert.AreEquivalent(ids,targets.Where(n=>n.itemId=="shard").Select(n=>n.storyNode));
        Assert.AreEqual(targets.Length,targets.Select(n=>n.storyNode).Distinct().Count());
    }

    [UnityTest]
    public IEnumerator CluesShelterCheckpointAndFinale()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var story=Object.FindAnyObjectByType<StoryCampaign>();
        var player=story.GetComponent<MarketAdventure>();
        Assert.AreEqual(JourneyState.NewGame,story.State);
        story.Begin();
        Use(story,"beacon");
        Use(story,"moon");
        Use(story,"dial");
        Assert.IsFalse(story.HasEvent("dial"));
        Assert.AreEqual(0,story.Count);
        Use(story,"letter");
        Assert.AreEqual(JourneyState.Paused,story.State);
        float time=player.Supplies.Winter.Vitals.MinutesLeft;
        yield return new WaitForSeconds(.7f);
        Assert.AreEqual(time,player.Supplies.Winter.Vitals.MinutesLeft);
        player.ReturnToWorld();
        Use(story,"sun-dial");
        Assert.IsFalse(story.HasEvent("dial"));
        Use(story,"dial");
        Use(story,"courier"); player.ReturnToWorld();
        Use(story,"matches"); Use(story,"wood");
        var stove=Use(story,"stove");
        Assert.IsTrue(stove.Activated);
        Use(story,"ember");
        Assert.IsTrue(story.HasShard("ember"));
        string slot="TECHIN.test.story."+System.Guid.NewGuid();
        story.saveKey=slot; story.SaveCheckpoint();
        time=player.Supplies.Winter.Vitals.MinutesLeft;
        try
        {
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/StoryTrial.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null; yield return null;
            story=Object.FindAnyObjectByType<StoryCampaign>();
            story.saveKey=slot;
            Assert.IsTrue(story.LoadCheckpoint());
            Assert.AreEqual(time,story.GetComponent<MarketAdventure>().Supplies.Winter.Vitals.MinutesLeft);
            Assert.IsFalse(story.Collect("ember"));
            Assert.IsFalse(Object.FindObjectsByType<SupplyTarget>(FindObjectsInactive.Exclude).Any(n=>n.storyNode=="ember"));
            Assert.IsTrue(story.HasEvent("stove"));
            foreach(var shard in story.book.shards) if(!story.HasShard(shard.id)) Use(story,shard.id);
            Assert.AreEqual(12,story.GetComponent<MarketAdventure>().Supplies.Bag.Count("shard"));
            Assert.IsTrue(story.FinaleOpen);
            Use(story,"beacon");
            Assert.AreEqual(JourneyState.Victory,story.State);
            Assert.IsTrue(story.book.quests.Where(q=>!q.optional).All(story.Complete));
            Assert.IsFalse(story.Complete(story.book.quests.Single(q=>System.Array.IndexOf(q.events,"archive") >= 0)));
        }
        finally { JourneyFiles.RemoveTestSlot(slot); PlayerPrefs.Save(); }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator MidnightClosesTheFinaleAndFiresOnce()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var story=Object.FindAnyObjectByType<StoryCampaign>();
        story.Begin();
        var winter=story.GetComponent<MarketAdventure>().Supplies.Winter;
        int signals=0;
        story.StoryEvent += id=>{if(id=="midnight") signals++;};
        winter.Vitals.MinutesLeft=1;
        Use(story,"wait");
        winter.Simulate(10);
        Assert.AreEqual(JourneyState.GameOver,story.State);
        Assert.AreEqual(1,signals);
        Assert.IsFalse(story.Finish());
        Assert.IsFalse(story.Collect("gate"));
        yield return null;
        yield return null;
        var menu=story.GetComponent<MarketAdventure>();
        Assert.Greater(winter.Vitals.Health,0);
        StringAssert.Contains(menu.T("kelrodį","beacon"),menu.LossHint);
        yield return new ExitPlayMode();
    }
}
