using System.Collections.Generic;
using UnityEngine;

// The baked snow mesh has a unit-radius elliptical footprint in local XZ.
[DisallowMultipleComponent]
public sealed class StickySnowdrift : MonoBehaviour
{
    public const float MovementFactor = .5f;
    private static readonly List<StickySnowdrift> active = new();

    public static SnowdriftChallenge Definition { get; private set; }

    private void OnEnable()
    {
        if (!Definition) Definition = Resources.Load<SnowdriftChallenge>("StickySnowChallenge");
        // Only challenge snow is soft enough to wade through. The ordinary banks are solid.
        if(TryGetComponent<MeshCollider>(out var crust)) crust.enabled=false;
        if(TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh && filter.sharedMesh.name=="Wind pillow")
            filter.sharedMesh=Resources.Load<Mesh>("Wading snow");
        active.Add(this);
    }
    private void OnDisable() => active.Remove(this);

    public static bool Covers(Vector3 feet)
    {
        for (int i = 0; i < active.Count; i++)
        {
            Vector3 p = active[i].transform.InverseTransformPoint(feet);
            if (p.y >= -Definition.belowSurface && p.y <= Definition.aboveSurface && p.x*p.x + p.z*p.z <= 1f) return true;
        }
        return false;
    }
}
