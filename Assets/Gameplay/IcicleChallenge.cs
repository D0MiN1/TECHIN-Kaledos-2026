using UnityEngine;

[CreateAssetMenu(menuName = "TECHIN/Challenges/Falling icicles")]
public sealed class IcicleChallenge : GrinchChallenge
{
    [Min(.1f)] public float triggerRadius = 2.4f;
    [Min(.01f)] public float acceleration = 42f;
    [Range(.3f,.8f)] public float spread = .62f;
    [Range(0,1)] public float damage = .15f;
}
