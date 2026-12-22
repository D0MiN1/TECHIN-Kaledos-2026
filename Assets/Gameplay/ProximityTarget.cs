using System.Collections.Generic;
using UnityEngine;

public static class ProximityTarget
{
    private static readonly RaycastHit[] hits = new RaycastHit[16];
    static Vector3 Eye(Transform player) => player.position + Vector3.up *
        (player.TryGetComponent<ExplorerController>(out var actor) && actor.IsCrouched ? .88f : 1.65f);

    public static bool Reachable(Transform player, WorldTarget target, float range) =>
        Reachable(player,target,range,Eye(player));

    static bool Reachable(Transform player, WorldTarget target, float range, Vector3 origin)
    {
        if (!target || !target.isActiveAndEnabled) return false;
        Vector3 offset = target.Point - origin;
        float distance = offset.magnitude;
        if (distance > Mathf.Min(target.Range, range)) return false;
        int count = Physics.RaycastNonAlloc(origin, offset.normalized, hits, distance, ~0, QueryTriggerInteraction.Ignore);
        var results = hits;
        if (count == hits.Length)
        {
            results = Physics.RaycastAll(origin, offset.normalized, distance, ~0, QueryTriggerInteraction.Ignore);
            count = results.Length;
        }
        float nearest = float.PositiveInfinity;
        Transform surface = null;
        for (int i = 0; i < count; i++)
        {
            var hit = results[i];
            if (hit.transform.IsChildOf(player) || hit.distance >= nearest) continue;
            nearest = hit.distance;
            surface = hit.transform;
        }
        return !surface || surface.IsChildOf(target.transform);
    }

    public static T Nearest<T>(Transform player, IReadOnlyList<T> candidates, float range, Camera view = null) where T : WorldTarget
    {
        T best = null;
        float nearest=range;
        Vector3 origin = Eye(player);
        for (int i = 0; i < candidates.Count; i++)
        {
            var target = candidates[i];
            // A boot carried by the hound must stay recoverable even inside a flock.
            bool urgent=view && target && target.PrioritizeWhenVisible;
            if (!Reachable(player, target, urgent ? range : nearest, origin)) continue;
            if (view)
            {
                var point=view.WorldToViewportPoint(target.Point);
                if(point.z<=0 || point.x<0 || point.x>1 || point.y<0 || point.y>1) continue;
            }
            if (urgent) return target;
            best = target;
            nearest = Vector3.Distance(origin, target.Point);
        }
        return best;
    }
}
