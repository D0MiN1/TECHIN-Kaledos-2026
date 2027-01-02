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
    public void OnlyTheFatalHitChoosesTheHint()
    {
        var v = new WinterVitals(Balance);
        v.TakeDamage(.9f, DamageSource.Icicle);
        Assert.AreEqual(DamageSource.Unspecified, v.FatalHit);
        v.TakeDamage(.2f, DamageSource.IceNeedle);
        v.TakeDamage(1, DamageSource.RollingOrnament);
        v.Advance(v.MinutesLeft, 1);
        Assert.AreEqual(DamageSource.IceNeedle, v.FatalHit);
        Assert.Greater(v.MinutesLeft, 0);
        StringAssert.DoesNotContain("FatalHit", JsonUtility.ToJson(v));

        var timedOut = new WinterVitals(Balance);
        timedOut.TakeDamage(.1f, DamageSource.Penguin);
        timedOut.Advance(timedOut.MinutesLeft, 1);
        timedOut.TakeDamage(1, DamageSource.CaveSpike);
        Assert.AreEqual(DamageSource.Unspecified, timedOut.FatalHit);
        Assert.Greater(timedOut.Health, 0);
    }

    [Test]
    public void AccumulatedHitsKeepDisplayedHealthAndWarningInSync()
    {
        var v = new WinterVitals(Balance);
        v.TakeDamage(.15f);
        v.TakeDamage(.65f);
        Assert.AreEqual(20, v.HealthPercent);
        v.Heal(Balance.medicine);
        Assert.AreEqual(65, v.HealthPercent);
        v.TakeDamage(.35f);
        Assert.AreEqual(30, v.HealthPercent);
        Assert.IsTrue(v.IsHurt);
        v.Health = .001f;
        Assert.AreEqual(1, v.HealthPercent);
    }

    [Test]
    public void FlashRestartsOnRepeatedHitsAndLowHealthClearsAfterHealing()
    {
        var v = new WinterVitals(Balance);
        float now = Time.unscaledTime;
        v.TakeDamage(0);
        Assert.Zero(v.HitFlash(now));
        v.TakeDamage(.7f);
        Assert.AreEqual(1, v.HitFlash(now), .001f);
        Assert.Greater(v.HitFlash(now+.2f), 0);
        Assert.Zero(v.HitFlash(now+1));
        Assert.IsTrue(v.IsHurt);
        v.TakeDamage(.1f);
        Assert.AreEqual(1, v.HitFlash(Time.unscaledTime), .001f);
        Assert.IsTrue(v.IsHurt);
        v.Heal(Balance.medicine);
        Assert.IsFalse(v.IsHurt);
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
            Assert.IsTrue(p.Winter.Vitals.IsHurt);
            Assert.Zero(p.Winter.Vitals.HitFlash(Time.unscaledTime), "Loading is not an impact.");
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
