using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class VillageTrailTests
{
    static void Walk(CharacterController motor, float x, float z)
    {
        var goal = new Vector2(x, z);
        for (int step = 0; step < 200; step++)
        {
            var p = motor.transform.position;
            var delta = goal - new Vector2(p.x, p.z);
            if (delta.magnitude < .12f) return;
            delta = Vector2.ClampMagnitude(delta, .15f);
            motor.Move(new Vector3(delta.x, -.07f, delta.y));
        }
        Assert.Fail($"Blocked on the way to {goal} at {motor.transform.position}");
    }

    static SupplyTarget Use(string name, MarketAdventure player)
    {
        var target = GameObject.Find(name).GetComponent<SupplyTarget>();
        Assert.IsTrue(ProximityTarget.Reachable(player.transform, target, target.Range), name);
        target.Interact(player);
        return target;
    }

    [UnityTest]
    public IEnumerator WalkBothRoutesLightStoveAndFindOneShard()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/VillageTrail.unity");
        yield return new EnterPlayMode();
        yield return null;
        var player = Object.FindAnyObjectByType<MarketAdventure>();
        var motor = player.GetComponent<CharacterController>();
        var winter = player.Supplies.Winter;
        Walk(motor, 0, -9);
        Use("Courier matches", player);
        Walk(motor, 0, -6);
        Walk(motor, -6, -4);
        Walk(motor, -7, 1);
        Assert.IsFalse(StickySnowdrift.Covers(player.transform.position));
        Use("Forest woodpile", player);
        Assert.Greater(player.Supplies.Bag.Count("wood"), 0);
        Walk(motor, -5, 5);
        Walk(motor, 0, 6);
        Walk(motor, 0, 8);
        var stove = Use("Refuge stove", player);
        Assert.IsTrue(stove.Activated);
        winter.Vitals.TakeDamage(.6f);
        winter.Simulate(100);
        Assert.IsTrue(winter.Inside);
        Assert.AreEqual(.4f,winter.Vitals.Health,.001f);
        Assert.IsTrue(stove.Activated, "A story stove does not need refuelling.");
        // Try walking through the rear wall, then return through the actual doorway.
        for(int i=0;i<60;i++) motor.Move(new Vector3(0,-.04f,.12f));
        Assert.Less(player.transform.position.z, 10.4f);
        Walk(motor, 0, 5);
        Walk(motor, 4, 5);
        Walk(motor, 4, 9.5f);
        Walk(motor, 7, 9.5f);
        var shard = Use("Waystar splinter", player);
        shard.Interact(player);
        Assert.AreEqual(1,player.Supplies.Bag.Count("shard"));
        Walk(motor, 4, 9.5f);
        Walk(motor, 4, 5);
        Walk(motor, 0, 5);
        Walk(motor, 0, -1);
        Assert.IsTrue(StickySnowdrift.Covers(player.transform.position));
        Walk(motor, 0, -11);
        yield return new ExitPlayMode();
    }
}
