using System.Collections.Generic;
using UnityEngine;

public abstract class WorldTarget : MonoBehaviour
{
    private static readonly List<WorldTarget> active = new();
    public static IReadOnlyList<WorldTarget> Active => active;
    protected virtual void OnEnable() => active.Add(this);
    protected virtual void OnDisable() => active.Remove(this);
    [Min(0)] public float promptHeight=.5f;
    public bool PrioritizeWhenVisible { get; set; }
    public virtual Vector3 Point => transform.position;
    public virtual float Range => 2.8f;
    public virtual void SetHighlighted(bool selected) {}
    public abstract string Prompt(MarketAdventure player);
    public abstract void Interact(MarketAdventure player);
}
