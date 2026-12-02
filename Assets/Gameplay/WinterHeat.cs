using UnityEngine;

public sealed class WinterHeat : MonoBehaviour
{
    [Range(0,1)] public float strength = .6f;
    [Min(.1f)] public float radius = 3;
}
