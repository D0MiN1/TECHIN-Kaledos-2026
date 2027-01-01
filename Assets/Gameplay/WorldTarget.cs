using System.Collections.Generic;
using UnityEngine;

public abstract class WorldTarget : MonoBehaviour
{
    private static readonly List<WorldTarget> active = new();
    public static IReadOnlyList<WorldTarget> Active => active;
    protected virtual void OnEnable() => active.Add(this);
    protected virtual void OnDisable()
    {
        if (focused) SetHighlighted(false);
        active.Remove(this);
    }
    [Min(0)] public float promptHeight=.5f;
    public bool PrioritizeWhenVisible { get; set; }
    public virtual Vector3 Point => transform.position;
    public virtual float Range => 2.8f;
    // Never instantiate materials or overwrite a prop's existing colour block.
    static readonly int Highlight = Shader.PropertyToID("_InteractionFocus");
    static MaterialPropertyBlock ink;
    Renderer primary, secondary;
    bool focused, hadPrimaryBlock, hadSecondaryBlock;
    protected virtual Renderer PreferredSurface => null;

    public virtual void SetHighlighted(bool selected)
    {
        if (selected == focused) return;
        if (selected && !primary)
        {
            primary = PreferredSurface;
            if (!primary && TryGetComponent<ChaletDoor>(out var door))
            {
                primary = door.left.GetComponent<Renderer>();
                secondary = door.right.GetComponent<Renderer>();
            }
            if (!primary)
            {
                // Some props have a disabled primitive as a pivot, e.g. the cave lamp.
                foreach (var part in GetComponentsInChildren<MeshRenderer>())
                    if (part.enabled && part.name != "Ink edge") { primary = part; break; }
            }
        }
        focused = selected;
        Mark(primary, selected, ref hadPrimaryBlock);
        Mark(secondary, selected, ref hadSecondaryBlock);
    }

    static void Mark(Renderer surface, bool selected, ref bool hadBlock)
    {
        if (!surface) return;
        ink ??= new MaterialPropertyBlock();
        surface.GetPropertyBlock(ink);
        if (selected) hadBlock = !ink.isEmpty;
        else if (!ink.HasFloat(Highlight)) return; // Animation has replaced the block.
        if (!selected && !hadBlock) { surface.SetPropertyBlock(null); return; }
        ink.SetFloat(Highlight, selected ? 1 : 0);
        surface.SetPropertyBlock(ink);
    }
    public abstract string Prompt(MarketAdventure player);
    public abstract void Interact(MarketAdventure player);
}
