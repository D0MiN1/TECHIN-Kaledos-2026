using UnityEngine;
using static ChallengeTrail;

public sealed class TwistedSign : TrailStop
{
    public override int Number => 4;
    bool touching;
    public float Remaining { get; private set; }
    protected override void Build()
    {
        var post=Part("Post",0,.85f,0,.2f,1.7f,.2f,Slate,true);
        post.GetComponent<Collider>().isTrigger=true;
        post.gameObject.AddComponent<CameraObstacle>();
        Part("Wrong way",0,1.55f,0,1.6f,.28f,.18f,Red);
        foreach(int side in new[]{-1,1})
            Part("Arrowhead",-.7f,1.55f+side*.17f,0,.59f,.18f,.22f,Gold).localRotation=Quaternion.Euler(0,0,side*40);
    }
    public override void Tick(float dt)
    {
        bool contact=Local.sqrMagnitude<.48f*.48f;
        if(contact && !touching)
        {
            Enter(); Remaining=4;
            Hint("Kairė ↔ dešinė · 4 s","Left ↔ right · 4 s");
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
