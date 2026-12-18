using UnityEngine;

[CreateAssetMenu(menuName="TECHIN/Challenges/Heavy gift")]
public sealed class GiftChallenge : GrinchChallenge
{
    public Transform parcel;
    [Min(.5f)] public float interval=3;
    [Range(1,12)] public int steps=5;
    [Range(.5f,.95f)] public float minimumSpeed=.6f;
    [Min(1)] public int initialKg=2, addedKg=2;
    public int Stage(float seconds)=>Mathf.Clamp(Mathf.FloorToInt(seconds/interval),0,steps);
    public float Factor(int stage)=>Mathf.Lerp(1,minimumSpeed,stage/(float)steps);
}
