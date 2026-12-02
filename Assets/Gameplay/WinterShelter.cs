using UnityEngine;

// Local volume, independent of trigger delivery and controller enabled state.
public sealed class WinterShelter : MonoBehaviour
{
    public Vector3 size = new(4,3,4);
    public bool Contains(Vector3 point)
    {
        var local = transform.InverseTransformPoint(point);
        return Mathf.Abs(local.x) <= size.x*.5f && Mathf.Abs(local.y) <= size.y*.5f && Mathf.Abs(local.z) <= size.z*.5f;
    }
}
