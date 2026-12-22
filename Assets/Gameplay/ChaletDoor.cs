using System.Collections;
using UnityEngine;

// A fixed interaction point between two solid leaves. Only moving doors need a tick.
[DisallowMultipleComponent, RequireComponent(typeof(SupplyTarget))]
public sealed class ChaletDoor : MonoBehaviour
{
    public Transform left, right;
    public const float HalfWidth = .525f;
    const float Travel = .59f;
    const float Duration = .46f;
    public bool Moving { get; private set; }
    float progress;

    public bool Occupied(CharacterController actor, Vector3 feet)
    {
        var local = transform.InverseTransformPoint(feet);
        float margin = (actor.radius + actor.skinWidth + .08f) / transform.lossyScale.x;
        return Mathf.Abs(local.x) < HalfWidth + margin && Mathf.Abs(local.z) < .068f + margin
            && local.y < 1.77f && local.y > -actor.height / transform.lossyScale.y;
    }

    void Place()
    {
        float offset = HalfWidth * .5f + Travel * Mathf.SmoothStep(0, 1, progress);
        left.localPosition = Vector3.left * offset;
        right.localPosition = Vector3.right * offset;
    }

    internal void Snap(bool open)
    {
        StopAllCoroutines();
        Moving = false;
        progress = open ? 1 : 0;
        Place();
    }

    internal void Slide(SupplyTarget door, MarketAdventure player)
    {
        if (Moving) return;
        var actor = player.GetComponent<CharacterController>();
        if (door.Activated && Occupied(actor, actor.transform.position))
        {
            player.Notify(player.T("Pasitrauk nuo slenksčio.", "Step clear of the doorway."));
            return;
        }
        StartCoroutine(SlideLeaves(door, player, actor));
    }

    IEnumerator SlideLeaves(SupplyTarget door, MarketAdventure player, CharacterController actor)
    {
        Moving = true;
        door.SetSlidingOpen(!door.Activated);
        while (true)
        {
            if (!player.BlocksMovement)
            {
                if (!door.Activated && Occupied(actor, actor.transform.position))
                    door.SetSlidingOpen(true);
                float goal = door.Activated ? 1 : 0;
                progress = Mathf.MoveTowards(progress, goal, Time.deltaTime / Duration);
                Place();
                if (progress == goal) break;
            }
            yield return null;
        }
        Moving = false;
    }
}
