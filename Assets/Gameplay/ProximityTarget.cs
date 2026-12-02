using System.Collections.Generic;
using UnityEngine;

public static class ProximityTarget
{
    private static readonly RaycastHit[] hits = new RaycastHit[16];
    public static bool Reachable(Transform player, WorldTarget target, float range)
    {
        if (!target || !target.isActiveAndEnabled) return false;
        Vector3 origin = player.position + Vector3.up * 1.65f;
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

    public static T Nearest<T>(Transform player, IReadOnlyList<T> candidates, float range) where T : WorldTarget
    {
        T best = null;
        Vector3 origin = player.position + Vector3.up * 1.65f;
        for (int i = 0; i < candidates.Count; i++)
        {
            var target = candidates[i];
            if (!Reachable(player, target, range)) continue;
            best = target;
            range = Vector3.Distance(origin, target.Point);
        }
        return best;
    }
}
