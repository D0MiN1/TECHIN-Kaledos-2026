using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class HealthTests
{
    private WinterBalance Balance => Resources.Load<WinterBalance>("WinterBalance");

    [Test]
    public void HealthOnlyChangesThroughHitsAndHealing()
    {
        var v = new WinterVitals(Balance);
        v.TakeDamage(-1);
        Assert.AreEqual(1, v.Health);
        v.TakeDamage(.8f);
        v.Advance(100, 1);
        Assert.AreEqual(.2f, v.Health, .001f);
        v.Heal(2);
        Assert.AreEqual(1, v.Health);
        v.TakeDamage(2);
        v.Heal(.5f);
        Assert.IsTrue(v.Ended);
        Assert.AreEqual(0, v.Health);
        foreach (var id in new[] {"food","water","coat"})
            Assert.IsNull(Resources.Load<ItemCatalog>("WinterItems").Find(id));
    }

    [Test]
    public void DeadlineStillEndsTheJourneyOnce()
    {
        var v = new WinterVitals(Balance);
        int count = 0;
        v.Midnight += () => count++;
        v.Advance(v.MinutesLeft, 1);
        v.Advance(1, 1);
        Assert.IsTrue(v.Ended);
        Assert.AreEqual(1, count);
        Assert.AreEqual(1, v.Health);
    }

    [UnityTest]
    public IEnumerator LegacyItemsAreRemovedWithoutLosingHealthToolsOrProgress()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        var s = Object.FindAnyObjectByType<StoryCampaign>();
        var p = s.GetComponent<MarketAdventure>().Supplies;
        string key = "TECHIN.test.legacy." + System.Guid.NewGuid();
        try
        {
            s.saveKey = key;
            const string json = @"{""version"":2,""tool"":""axe"",""clothing"":""coat"",""stamina"":0,
                ""eventsSeen"":[""stove"",""warm-stove""],""shards"":[""ember""],
                ""bag"":{""version"":0,""stacks"":[{""id"":""food"",""count"":2},{""id"":""axe"",""count"":1},
                    {""id"":""water"",""count"":1},{""id"":""coat"",""count"":1},{""id"":""shard"",""count"":1}]},
                ""vitals"":""{\""Health\"":0.2,\""Warmth\"":0,\""Thirst\"":1,\""MinutesLeft\"":180}"",
                ""nodes"":[],""drops"":[{""item"":""food""}],""weather"":{""secondsLeft"":10}}";
            Assert.IsTrue(JourneyFiles.Write(key, json));
            Assert.IsTrue(s.LoadCheckpoint());
            Assert.AreEqual("axe", p.Tool);
            Assert.AreEqual(2, p.Bag.StackCount);
            Assert.AreEqual(1, p.Bag.Count("shard"));
            Assert.IsTrue(s.HasShard("ember") && s.HasEvent("stove"));
            p.Winter.Mode = WinterMode.Hardcore;
            p.Winter.SetLocalSky(WinterSky.Blizzard);
            p.Winter.Simulate(120);
            Assert.AreEqual(.2f, p.Winter.Vitals.Health, .001f);
            Assert.Less(p.Winter.Vitals.MinutesLeft, 180);
        }
        finally { JourneyFiles.RemoveTestSlot(key); }
        yield return new ExitPlayMode();
    }
}
