using System.Collections.Generic;
using UnityEngine;

// The baked snow mesh has a unit-radius elliptical footprint in local XZ.
[DisallowMultipleComponent]
public sealed class StickySnowdrift : MonoBehaviour
{
    public const float MovementFactor = .5f;
    private static readonly List<StickySnowdrift> active = new();

    private void OnEnable() => active.Add(this);
    private void OnDisable() => active.Remove(this);

    public static bool Covers(Vector3 feet)
    {
        for (int i = 0; i < active.Count; i++)
        {
            Vector3 p = active[i].transform.InverseTransformPoint(feet);
            if (p.y >= -.3f && p.y <= 1.6f && p.x*p.x + p.z*p.z <= 1f) return true;
        }
        return false;
    }
}
