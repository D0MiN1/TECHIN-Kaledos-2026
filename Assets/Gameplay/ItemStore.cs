using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct ItemStack
{
    public string id;
    public int count;
    public ItemStack(string id, int count) { this.id = id; this.count = count; }
}

public sealed class ItemStore
{
    [Serializable] public class Snapshot { public ItemStack[] stacks; }
    private readonly List<ItemStack> stacks = new();
    public readonly ItemCatalog Catalog;
    public readonly int Slots, Capacity;
    public int Weight { get; private set; }
    public int StackCount => stacks.Count;
    public ItemStack this[int index] => stacks[index];
    public ItemStore(ItemCatalog catalog, int slots, int capacity)
    {
        Catalog = catalog;
        Slots = slots;
        Capacity = capacity;
    }

    public int Count(string id)
    {
        int count = 0;
        foreach (var stack in stacks) if (stack.id == id) count += stack.count;
        return count;
    }

    public bool Add(string id, int count)
    {
        var item = Catalog.Find(id);
        if (item == null || count <= 0 || item.grams <= 0 || item.stackLimit <= 0 ||
            (long)item.grams * count > Capacity - Weight) return false;
        long room = (long)(Slots - stacks.Count) * item.stackLimit;
        foreach (var stack in stacks) if (stack.id == id) room += item.stackLimit - stack.count;
        if (room < count) return false;
        Weight += item.grams * count;
        for (int i = 0; i < stacks.Count && count > 0; i++)
        {
            var stack = stacks[i];
            if (stack.id != id) continue;
            int fill = Math.Min(count, item.stackLimit - stack.count);
            stacks[i] = new ItemStack(id, stack.count + fill);
            count -= fill;
        }
        while (count > 0)
        {
            int fill = Math.Min(count, item.stackLimit);
            stacks.Add(new ItemStack(id, fill));
            count -= fill;
        }
        return true;
    }

    public bool Remove(string id, int count)
    {
        if (count <= 0 || Count(id) < count) return false;
        Weight -= Catalog.Find(id).grams * count;
        for (int i = stacks.Count - 1; i >= 0 && count > 0; i--)
        {
            var stack = stacks[i];
            if (stack.id != id) continue;
            int take = Math.Min(count, stack.count);
            if (take == stack.count) stacks.RemoveAt(i);
            else stacks[i] = new ItemStack(id, stack.count - take);
            count -= take;
        }
        return true;
    }

    public bool Transfer(ItemStore to, string id, int count)
    {
        if (to == null || to == this || Catalog != to.Catalog || count <= 0 || Count(id) < count) return false;
        return to.Add(id, count) && Remove(id, count);
    }

    public Snapshot Capture() => new Snapshot { stacks = stacks.ToArray() };
    public bool Restore(Snapshot snapshot)
    {
        if (snapshot?.stacks == null) return false;
        var checkedStore = new ItemStore(Catalog, Slots, Capacity);
        foreach (var entry in snapshot.stacks)
            if (!checkedStore.Add(entry.id, entry.count)) return false;
        stacks.Clear();
        stacks.AddRange(checkedStore.stacks);
        Weight = checkedStore.Weight;
        return true;
    }
}
