using System;
using UnityEngine;

public sealed class TrailAction : WorldTarget
{
    string lt,en;
    public Vector3 focusOffset;
    public override Vector3 Point=>transform.position+focusOffset;
    Action use;
    public static TrailAction Attach(Transform part,string lt,string en,Action use)
    {
        var target=part.gameObject.AddComponent<TrailAction>();
        target.lt=lt; target.en=en; target.use=use;
        return target;
    }
    public override string Prompt(MarketAdventure player) => player.T(lt,en);
    public override void Interact(MarketAdventure player)
    {
        if(!player.BlocksMovement && ProximityTarget.Reachable(player.transform,this,Range)) use();
    }
}
