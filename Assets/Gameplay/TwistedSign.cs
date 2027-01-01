using UnityEngine;
using static ChallengeTrail;

public sealed class TwistedSign : TrailStop
{
    public override int Number => 4;
    bool touching;
    Transform compass,post;
    float touchDistanceSquared;
    public float Remaining { get; private set; }
    protected override void Build()
    {
        post=world.Figure(null,"Turned vane",center);
        compass=world.Figure(post,"Double compass",Vector3.up*2.28f);
        var pole=post.gameObject.AddComponent<CapsuleCollider>();
        pole.center=Vector3.up*1.04f;
        pole.radius=.095f;
        pole.height=2.08f;
        var body=Player.GetComponent<CharacterController>();
        // Register contact on the outside of the pole, including the controller skin.
        float reach=body.radius+body.skinWidth+pole.radius+.025f;
        touchDistanceSquared=reach*reach;
    }
    public override void Tick(float dt)
    {
        var p=Local;
        bool contact=p.y>-.5f && p.y<2.08f && p.x*p.x+p.z*p.z<touchDistanceSquared;
        if(contact && !touching)
        {
            Enter(); Remaining=4;
            if(world.Hound?.LoseScent(6)==true)
                Hint("Kairė ↔ dešinė · 4 s. Ženklas suklaidino ir šunį!",
                    "Left ↔ right · 4 s. The sign fooled the hound too!");
            else Hint("Kairė ↔ dešinė · 4 s","Left ↔ right · 4 s");
        }
        else if(Remaining>0)
        {
            Remaining=Mathf.Max(0,Remaining-dt);
            if(Remaining==0) Complete();
        }
        if(Remaining>0 || world.Reversed || Near)
        {
            float spin=1-Remaining*.25f;
            float twist=360*Mathf.SmoothStep(0,1,spin*2);
            post.localRotation=Quaternion.Euler(0,twist,0);
            compass.localRotation=Quaternion.Euler(0,-twist-720*spin,0);
            float pulse=Mathf.Sin(spin*8*Mathf.PI);
            Tint(compass,Remaining>0?Color.Lerp(Green,Color.white,.5f+.45f*pulse):Color.white);
        }
        touching=contact;
        world.Reversed=Remaining>0;
    }
    public override string Capture() => JsonUtility.ToJson(new State{seconds=Remaining,contact=touching});
    [System.Serializable] class State { public float seconds; public bool contact; }
    public override void Restore(string json)
    {
        var state=JsonUtility.FromJson<State>(json);
        Remaining=state.seconds; touching=state.contact; world.Reversed=Remaining>0;
    }
}
