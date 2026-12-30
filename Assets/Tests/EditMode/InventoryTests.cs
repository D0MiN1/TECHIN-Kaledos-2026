using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

public sealed class InventoryTests
{
    private ItemCatalog Catalog => Resources.Load<ItemCatalog>("WinterItems");

    [Test]
    public void CatalogUsesStableUniqueIdsAndValidStackLimits()
    {
        var ids = new HashSet<string>();
        foreach (var item in Catalog.items)
        {
            Assert.IsTrue(ids.Add(item.id));
            Assert.IsNotNull(item.icon, item.id);
            Assert.AreEqual(item.width*item.icon.height,item.height*item.icon.width,item.id+" aspect ratio");
            Assert.GreaterOrEqual(item.icon.width,128*item.width,item.id+" tile resolution");
            Assert.Greater(item.grams, 0);
            Assert.Greater(item.stackLimit, 0);
        }
        CollectionAssert.IsSubsetOf(new[] { "wood","matches","medkit","lantern","battery","axe","shard" }, ids);
    }

    [Test]
    public void FillStacksAndRejectSlotAndWeightOverflowAtomically()
    {
        var bag = new ItemStore(Catalog, 4, 18000);
        Assert.IsTrue(bag.Add("wood", 5));
        Assert.IsTrue(bag.Add("wood", 3));
        Assert.AreEqual(6, bag[0].count);
        Assert.AreEqual(2, bag[1].count);
        Assert.IsFalse(bag.Add("matches", 1));
        Assert.IsFalse(bag.Add("wood", int.MaxValue));
        Assert.IsFalse(bag.Add("unknown", 1));
        Assert.AreEqual(12000, bag.Weight);
        Assert.AreEqual(8, bag.Count("wood"));
    }

    [Test]
    public void TransferAndRestoreConserveItemsOnFailureOrRetry()
    {
        var bag = new ItemStore(Catalog, 4, 3500);
        var chest = new ItemStore(Catalog, 2, 1500);
        bag.Add("wood", 2);
        Assert.IsFalse(bag.Transfer(chest, "wood", 2));
        Assert.IsFalse(bag.Transfer(bag, "wood", 1));
        Assert.IsFalse(bag.Transfer(chest, "wood", -1));
        Assert.IsTrue(bag.Transfer(chest, "wood", 1));
        Assert.IsFalse(bag.Transfer(chest, "wood", 1));
        Assert.AreEqual(1, bag.Count("wood"));
        Assert.AreEqual(1, chest.Count("wood"));
        var snapshot = JsonUtility.FromJson<ItemStore.Snapshot>(JsonUtility.ToJson(chest.Capture()));
        Assert.IsTrue(chest.Restore(snapshot));
        Assert.IsTrue(chest.Restore(snapshot));
        snapshot.stacks[0].count = -2;
        Assert.IsFalse(chest.Restore(snapshot));
        Assert.AreEqual(1, chest.Count("wood"));
    }

    [Test]
    public void RotatePreviewMoveAndRestoreExactPlacement()
    {
        var bag = new ItemStore(Catalog, 16, 18000);
        var chest = new ItemStore(Catalog, 32, 80000);
        Assert.IsTrue(bag.Add("axe", 1));
        Assert.IsTrue(bag.Add("matches", 2));
        Assert.IsFalse(bag.Place(0, bag, 0, 0, true), "Cannot cover matches.");
        Assert.IsFalse(bag.Place(0, bag, 3, 0, true), "Cannot extend past the edge.");
        Assert.IsTrue(bag.Place(0, chest, 4, 2, true, true));
        Assert.AreEqual(0, chest.StackCount);
        Assert.IsTrue(bag.Place(0, chest, 4, 2, true));
        Assert.AreEqual(0, bag.Count("axe"));
        var copy = new ItemStore(Catalog, 32, 80000);
        Assert.IsTrue(copy.Restore(chest.Capture()));
        Assert.AreEqual(new RectInt(4,2,3,1), copy.Bounds(copy[0]));
        Assert.AreEqual(chest.Weight, copy.Weight);
    }

    [Test]
    public void MergeStacksAndAutoPackLegacySnapshots()
    {
        var bag = new ItemStore(Catalog, 16, 18000);
        var chest = new ItemStore(Catalog, 32, 80000);
        Assert.IsTrue(bag.Restore(new ItemStore.Snapshot { stacks = new[] {
            new ItemStack("wood", 2), new ItemStack("axe", 1) } }));
        Assert.IsTrue(chest.Add("wood", 2));
        Assert.IsTrue(bag.Place(0, chest, 0, 0, false));
        Assert.AreEqual(4, chest[0].count);
        Assert.AreEqual(1, chest.StackCount);
        Assert.AreEqual(6000, chest.Weight);
        Assert.AreEqual(1, bag.Count("axe"));
    }
    [UnityTest]
    public IEnumerator CollectUseDropAndRecollectThroughWorldInteraction()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/IsometricLab.unity");
        yield return new EnterPlayMode();
        var player = Object.FindAnyObjectByType<MarketAdventure>();
        var supplies = player.Supplies;
        var item = SupplyTarget.CreateDrop(player.transform.position + Vector3.up + Vector3.right, "medkit");
        item.quantity = 2;
        var keyboard = InputSystem.AddDevice<Keyboard>();
        try
        {
            yield return null;
            Physics.SyncTransforms();
            Assert.AreSame(item, ProximityTarget.Nearest(player.transform, WorldTarget.Active, 4.3f));
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
            yield return null;
            yield return null;
            Assert.AreEqual(2, supplies.Bag.Count("medkit"));
            item.Interact(player);
            Assert.AreEqual(2, supplies.Bag.Count("medkit"));
            Assert.IsFalse(supplies.Use("medkit"), "A full health bar must not consume a kit.");
            supplies.Winter.Vitals.TakeDamage(.6f);
            Assert.IsTrue(supplies.Use("medkit"));
            Assert.AreEqual(.85f, supplies.Winter.Vitals.Health, .001f);
            Assert.IsTrue(supplies.Drop("medkit"));
            Assert.IsFalse(supplies.Drop("medkit"));
            var dropped = GameObject.Find("Dropped medkit").GetComponent<SupplyTarget>();
            dropped.Interact(player);
            Assert.AreEqual(1, supplies.Bag.Count("medkit"));
        }
        finally { InputSystem.RemoveDevice(keyboard); }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator MarketChestDoesNotRefillAndMechanismMovesGate()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        yield return new EnterPlayMode();
        var player = Object.FindAnyObjectByType<MarketAdventure>();
        var chest = GameObject.Find("Provision chest").GetComponent<SupplyTarget>();
        chest.Interact(player);
        Assert.IsNotNull(chest.Storage, "Starting chest must be reachable.");
        Assert.IsTrue(chest.Storage.Transfer(player.Supplies.Bag, "axe", 1));
        chest.Interact(player);
        Assert.AreEqual(0, chest.Storage.Count("axe"));
        Assert.IsTrue(player.Supplies.Use("axe"));
        var lever = GameObject.Find("Gate lever").GetComponent<SupplyTarget>();
        var gate = lever.linkedDoor;
        lever.Interact(player);
        Assert.IsFalse(gate.Activated, "Out-of-range lever must do nothing.");
        var motor = player.GetComponent<CharacterController>();
        motor.enabled = false;
        player.transform.position = lever.transform.position + Vector3.back - Vector3.up * .7f;
        Physics.SyncTransforms();
        lever.Interact(player);
        Assert.IsTrue(gate.Activated);
        lever.Interact(player);
        Assert.IsFalse(gate.Activated);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator GatherFuelLightFireReadLetterAndCollectOneShard()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        yield return new EnterPlayMode();
        var player = Object.FindAnyObjectByType<MarketAdventure>();
        var motor = player.GetComponent<CharacterController>();
        var bag = player.Supplies.Bag;
        motor.enabled = false;
        SupplyTarget Approach(string name)
        {
            var target = GameObject.Find(name).GetComponent<SupplyTarget>();
            player.transform.position = new Vector3(target.Point.x, .1f, target.Point.z - .8f);
            Physics.SyncTransforms();
            Assert.IsTrue(ProximityTarget.Reachable(player.transform, target, target.Range), name);
            return target;
        }

        var fire = Approach("Campfire");
        fire.Interact(player);
        Assert.IsFalse(fire.Activated);
        var logs = Approach("Firewood pile");
        int stock = logs.quantity;
        logs.Interact(player);
        Assert.AreEqual(stock - 1, logs.quantity);
        Approach("Matchbox").Interact(player);
        Approach("Campfire").Interact(player);
        Assert.IsTrue(fire.Activated);
        Assert.AreEqual(0, bag.Count("wood"));
        Assert.AreEqual(4, bag.Count("matches"));
        fire.Interact(player);
        Assert.IsFalse(fire.Activated);
        var gate = Approach("Camp gate hinge");
        gate.Interact(player);
        Assert.IsTrue(gate.Activated);
        gate.Interact(player);
        Assert.IsFalse(gate.Activated);
        var shard = Approach("Star fragment");
        shard.Interact(player);
        shard.Interact(player);
        Assert.AreEqual(1, bag.Count("shard"));
        Assert.IsFalse(player.Supplies.Drop("shard"));
        Approach("Sealed letter").Interact(player);
        Assert.IsTrue(player.BlocksMovement);
        yield return new ExitPlayMode();
    }

}
