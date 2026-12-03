using UnityEngine;

[CreateAssetMenu(menuName="TECHIN/Challenges/Sticky snowdrifts")]
public sealed class SnowdriftChallenge : GrinchChallenge
{
    [Min(0)] public float belowSurface = .3f;
    [Min(0)] public float aboveSurface = 1.6f;
}
