using System;
using UnityEngine;

public enum ItemCategory { Material, Supply, Tool, Clothing, Quest }
public enum ItemAction { None, RestoreStamina, Equip, Light }

[Serializable]
public class ItemSpec
{
    public string id, lt, en;
    public ItemCategory category;
    public ItemAction action;
    [Min(1)] public int stackLimit = 1, grams = 100;
}

public sealed class ItemCatalog : ScriptableObject
{
    public ItemSpec[] items;
    public ItemSpec Find(string id) => Array.Find(items, item => item.id == id);
}
