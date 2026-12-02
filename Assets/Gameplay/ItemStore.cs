using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct ItemStack
{
    public string id;
    public int count, x, y;
    public bool rotated;
    public ItemStack(string id, int count) : this() { this.id = id; this.count = count; }
}

public sealed class ItemStore
{
    [Serializable] public class Snapshot { public int version; public ItemStack[] stacks; }
    private List<ItemStack> stacks = new();
    public readonly ItemCatalog Catalog;
    public readonly int Slots, Capacity, Columns;
    public int Rows => (Slots + Columns - 1) / Columns;
    public int Weight { get; private set; }
    public int StackCount => stacks.Count;
    public ItemStack this[int index] => stacks[index];
    public ItemStore(ItemCatalog catalog, int slots, int capacity)
    {
        Catalog = catalog;
        Slots = slots;
        Capacity = capacity;
        Columns = Mathf.Clamp(slots >= 32 ? 8 : 4, 1, slots);
    }

    public int Count(string id)
    {
        int count = 0;
        foreach (var stack in stacks) if (stack.id == id) count += stack.count;
        return count;
    }

    public RectInt Bounds(ItemStack s)
    {
        var item = Catalog.Find(s.id);
        return new RectInt(s.x,s.y,s.rotated ? item.height : item.width,s.rotated ? item.width : item.height);
    }

    private bool Fits(ItemStack s, int ignore = -1)
    {
        var r = Bounds(s);
        if (r.x < 0 || r.y < 0 || r.x >= Columns || r.y >= Rows || r.xMax > Columns || r.yMax > Rows ||
            (r.yMax - 1) * Columns + r.xMax > Slots) return false;
        for (int i = 0; i < stacks.Count; i++)
            if (i != ignore && r.Overlaps(Bounds(stacks[i]))) return false;
        return true;
    }

    private bool Pack(ref ItemStack s)
    {
        var item = Catalog.Find(s.id);
        for (int turn = 0; turn < (item.width == item.height ? 1 : 2); turn++)
        {
            s.rotated = turn != 0;
            for (s.y = 0; s.y < Rows; s.y++)
                for (s.x = 0; s.x < Columns; s.x++)
                    if (Fits(s)) return true;
        }
        return false;
    }

    public bool Add(string id, int count)
    {
        var item = Catalog.Find(id);
        if (item == null || count <= 0 || item.stackLimit <= 0 || item.grams <= 0 ||
            (long)item.grams * count > Capacity - Weight) return false;
        var original = stacks;
        stacks = new List<ItemStack>(original);
        int remaining = count;
        for (int i = 0; i < stacks.Count && remaining > 0; i++)
        {
            var s = stacks[i];
            if (s.id != id) continue;
            int fill = Math.Min(remaining, item.stackLimit - s.count);
            s.count += fill;
            stacks[i] = s;
            remaining -= fill;
        }
        while (remaining > 0)
        {
            var s = new ItemStack(id, Math.Min(item.stackLimit, remaining));
            if (!Pack(ref s)) { stacks = original; return false; }
            stacks.Add(s);
            remaining -= s.count;
        }
        Weight += item.grams * count;
        return true;
    }

    public bool RemoveAt(int index, int count)
    {
        if (index < 0 || index >= stacks.Count || count <= 0) return false;
        var s = stacks[index];
        if (s.count < count) return false;
        Weight -= Catalog.Find(s.id).grams * count;
        s.count -= count;
        if (s.count == 0) stacks.RemoveAt(index); else stacks[index] = s;
        return true;
    }

    public bool Remove(string id, int count)
    {
        if (count <= 0 || Count(id) < count) return false;
        for (int i = stacks.Count - 1; i >= 0 && count > 0; i--)
        {
            var s = stacks[i];
            if (s.id != id) continue;
            int take = Math.Min(count, s.count);
            RemoveAt(i, take);
            count -= take;
        }
        return true;
    }

    public bool Transfer(ItemStore to, string id, int count)
    {
        if (to == null || to == this || Catalog != to.Catalog || count <= 0 || Count(id) < count) return false;
        return to.Add(id, count) && Remove(id, count);
    }

    public bool Place(int index, ItemStore to, int x, int y, bool rotated, bool preview = false)
    {
        if (to == null || to.Catalog != Catalog || index < 0 || index >= stacks.Count) return false;
        var s = stacks[index];
        int mass = Catalog.Find(s.id).grams * s.count;
        if (to != this && mass > to.Capacity - to.Weight) return false;
        s.x = x; s.y = y; s.rotated = rotated;
        int merge = -1;
        if (!to.Fits(s, to == this ? index : -1))
        {
            for (int i = 0; i < to.stacks.Count; i++)
            {
                var other = to[i];
                if ((to != this || i != index) && other.x == x && other.y == y && other.id == s.id &&
                    other.count <= Catalog.Find(s.id).stackLimit - s.count) { merge = i; break; }
            }
            if (merge < 0) return false;
        }
        if (preview) return true;
        if (merge >= 0)
        {
            var other = to[merge];
            other.count += s.count;
            to.stacks[merge] = other;
        }
        else if (to == this) { stacks[index] = s; return true; }
        else to.stacks.Add(s);
        to.Weight += mass;
        RemoveAt(index, s.count);
        return true;
    }

    public Snapshot Capture() => new Snapshot { version = 1, stacks = stacks.ToArray() };
    public bool Restore(Snapshot snapshot)
    {
        if (snapshot?.stacks == null || snapshot.version < 0 || snapshot.version > 1) return false;
        var validated = new ItemStore(Catalog, Slots, Capacity);
        foreach (var s in snapshot.stacks)
        {
            if (snapshot.version == 0) { if (!validated.Add(s.id, s.count)) return false; continue; }
            var item = Catalog.Find(s.id);
            if (item == null || s.count < 1 || s.count > item.stackLimit ||
                (long)item.grams * s.count > Capacity - validated.Weight || !validated.Fits(s)) return false;
            validated.stacks.Add(s);
            validated.Weight += item.grams * s.count;
        }
        stacks = validated.stacks;
        Weight = validated.Weight;
        return true;
    }
}
