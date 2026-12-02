using System;
using UnityEngine;

public enum ItemCategory { Material, Supply, Tool, Clothing, Quest }
public enum ItemAction { None, Eat, Equip, Light, Drink, Heal }

[Serializable]
public class ItemSpec
{
    public string id, lt, en;
    [Min(1)] public int width = 1, height = 1;
    public Texture2D icon;
    public ItemCategory category;
    public ItemAction action;
    [Min(1)] public int stackLimit = 1, grams = 100;
}

public sealed class ItemCatalog : ScriptableObject
{
    public ItemSpec[] items;
    public ItemSpec Find(string id)
    {
        foreach (var item in items) if (item.id == id) return item;
        return null;
    }
}
