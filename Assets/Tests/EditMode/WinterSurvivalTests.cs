using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class WinterSurvivalTests
{
    private WinterBalance Balance => Resources.Load<WinterBalance>("WinterBalance");

    [Test]
    public void ClothingWindWetnessShelterAndHeatChangeThermalBalance()
    {
        var b = Balance;
        WinterVitals Sample(WinterForecast weather, bool inside = false, bool coat = false, float heat = 0)
        {
            var v = new WinterVitals(b);
            v.Advance(b,b.survival,weather,20,inside,coat,heat,false,false);
            return v;
        }
        var windy = Sample(b.wind);
        var snow = Sample(b.snow);
        Assert.Less(windy.Warmth, Sample(b.clear).Warmth);
        Assert.Greater(snow.Wetness, 0);
        Assert.Greater(Sample(b.snow,coat:true).Warmth,snow.Warmth);
        Assert.Greater(Sample(b.blizzard,inside:true).Warmth,snow.Warmth);
        Assert.Greater(Sample(b.snow,heat:1).Warmth,b.warmth);
        var wet = new WinterVitals(b) { Wetness = 1 };
        wet.Advance(b,b.survival,b.snow,20,false,false,0,false,false);
        Assert.Less(wet.Warmth,snow.Warmth);
        var recovering = new WinterVitals(b) { Health = .5f, Warmth = .8f };
        recovering.Advance(b,b.story,b.clear,10,true,false,1,false,true);
        Assert.Greater(recovering.Health,.5f);
    }

    [Test]
    public void CriticalColdAndDifficultyAffectHealthReservesAndDeadline()
    {
        var b = Balance;
        var story = new WinterVitals(b) { Warmth = 0 };
        var hard = new WinterVitals(b) { Warmth = 0 };
        story.Advance(b,b.story,b.blizzard,10,false,false,0,true,false);
        hard.Advance(b,b.hardcore,b.blizzard,10,false,false,0,true,false);
        Assert.Less(hard.Health,story.Health);
        Assert.Less(story.Health,1);
        Assert.Greater(hard.Thirst,story.Thirst);
        Assert.Less(hard.MinutesLeft,story.MinutesLeft);
        Assert.Greater(b.hardcore.woodCost,b.story.woodCost);
        hard.MinutesLeft = .01f;
        hard.Advance(b,b.hardcore,b.clear,1,true,true,1,false,true);
        Assert.IsTrue(hard.Ended);
    }

    [UnityTest]
    public IEnumerator FindFuelWarmUpRestAndReturnToWinter()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        yield return new EnterPlayMode();
        var player = Object.FindAnyObjectByType<MarketAdventure>();
        var supplies = player.Supplies;
        var w = supplies.Winter;
        var motor = player.GetComponent<CharacterController>();
        motor.enabled = false;
        SupplyTarget Approach(string name)
        {
            var target = GameObject.Find(name).GetComponent<SupplyTarget>();
            player.transform.position = new Vector3(target.Point.x,.22f,target.Point.z-.78f);
            Physics.SyncTransforms();
            Assert.IsTrue(ProximityTarget.Reachable(player.transform,target,target.Range),name);
            return target;
        }

        w.Simulate(15,false,false);
        Assert.IsFalse(w.Inside);
        Assert.Less(w.Vitals.Warmth,w.Balance.warmth);
        var wood = Approach("Firewood pile");
        wood.Interact(player);
        wood.Interact(player);
        Approach("Matchbox").Interact(player);
        var fire = Approach("Campfire");
        fire.Interact(player);
        Assert.IsTrue(fire.Activated);
        float before = w.Vitals.Warmth;
        w.Simulate(10,false,false);
        Assert.IsTrue(w.Inside);
        Assert.Greater(w.Vitals.Warmth,before);
        Assert.Less(fire.FuelLeft,w.Balance.fuelSeconds);
        Assert.IsTrue(fire.Refuel(supplies));
        Assert.AreEqual(0,supplies.Bag.Count("wood"));
        float fuel = fire.FuelLeft, fatigue = w.Vitals.Fatigue, minutes = w.Vitals.MinutesLeft;
        Approach("Cabin bunk").Interact(player);
        Assert.Less(w.Vitals.Fatigue,fatigue);
        Assert.Less(w.Vitals.MinutesLeft,minutes);
        Assert.Less(fire.FuelLeft,fuel);
        w.Simulate(fire.FuelLeft+1,false,false);
        Assert.IsFalse(fire.Activated);
        Approach("Firewood pile");
        w.Simulate(1,false,false);
        Assert.IsFalse(w.Inside);
        Assert.AreNotEqual(w.Balance.initialWeather,w.Sky);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator SuppliesRestoreTheirOwnStatAndRespectFullHealth()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/IsometricLab.unity");
        yield return new EnterPlayMode();
        var supplies = Object.FindAnyObjectByType<PlayerSupplies>();
        var v = supplies.Winter.Vitals;
        foreach (var id in new[]{"water","food","medkit"}) Assert.IsTrue(supplies.Bag.Add(id,1));
        Assert.IsFalse(supplies.Use("medkit"));
        Assert.AreEqual(1,supplies.Bag.Count("medkit"));
        v.Health = .4f;
        float thirst = v.Thirst, hunger = v.Hunger;
        Assert.IsTrue(supplies.Use("water"));
        Assert.Less(v.Thirst,thirst);
        Assert.AreEqual(hunger,v.Hunger);
        Assert.IsTrue(supplies.Use("food"));
        Assert.Less(v.Hunger,hunger);
        Assert.IsTrue(supplies.Use("medkit"));
        Assert.Greater(v.Health,.4f);
        yield return new ExitPlayMode();
    }
}
