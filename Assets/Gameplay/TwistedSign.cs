using UnityEngine;
using static ChallengeTrail;

public sealed class TwistedSign : TrailStop
{
    public override int Number => 4;
    bool touching;
    public float Remaining { get; private set; }
    protected override void Build()
    {
        var post=world.Group("Post",center+Vector3.up*1.04f);
        var trigger=post.gameObject.AddComponent<CapsuleCollider>();
        trigger.radius=.095f;
        trigger.height=2.08f;
        trigger.isTrigger=true;
        post.gameObject.AddComponent<CameraObstacle>();
        world.Figure(null,"Turned vane",center);
    }
    public override void Tick(float dt)
    {
        bool contact=Local.sqrMagnitude<.48f*.48f;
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
