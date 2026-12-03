using UnityEngine;

[CreateAssetMenu(menuName = "TECHIN/Challenges/Falling icicles")]
public sealed class IcicleChallenge : GrinchChallenge
{
    [Min(.1f)] public float triggerRadius = 2.4f;
    [Min(.01f)] public float acceleration = 18f;
    [Range(0,1)] public float damage = .15f;
}
