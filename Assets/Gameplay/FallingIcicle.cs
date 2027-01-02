using System;
using UnityEngine;

public sealed class FallingIcicle : MonoBehaviour
{
    public enum Phase { Waiting, Shaking, Falling, Spent }
    [Serializable] public struct Snapshot { public string id; public Phase phase; public float elapsed; public bool hit; }

    public IcicleChallenge challenge;
    // The root marks the impact point. The authored spike is one metre long.
    public Transform spike;
    public string rockId;
    public Phase State { get; private set; }

    const float ShakeTime=1f, Length=1f, IceRadius=.26f;
    readonly Transform[] cluster=new Transform[3];
    readonly Transform[] marks=new Transform[3];
    float elapsed;
    bool hit,hasPrevious;
    Vector3 anchor, previousFeet;
    MarketAdventure player;
    CharacterController body;
    Func<string,bool> hasEvent;

    void Awake()
    {
        anchor=spike.localPosition;
        cluster[1]=spike;
        for(int i=0;i<cluster.Length;i+=2)
        {
            var shard=cluster[i]=Instantiate(spike,transform);
            shard.name="Split crystal";
            shard.localScale=new Vector3(.8f,1,.77f);
        }
        Pose();
    }

    void Start()
    {
        player=FindAnyObjectByType<MarketAdventure>();
        body=player.GetComponent<CharacterController>();
        if(player.Story) hasEvent=player.Story.HasEvent;
    }

    void Update()=>Advance(Time.deltaTime);

    // Time the release for an approaching traveller. The ledge never follows
    // them once it rattles, so braking, sidestepping and accelerating all work.
    bool Approaching(Vector3 feet,Vector3 velocity,float height,float radius)
    {
        if(Mathf.Abs(feet.y)>1.8f) return false;
        feet.y=velocity.y=0;
        if(feet.sqrMagnitude<=challenge.triggerRadius*challenge.triggerRadius) return true;
        float speed2=velocity.sqrMagnitude;
        if(speed2<.01f) return false;
        float nearest=-Vector3.Dot(feet,velocity)/speed2;
        float drop=Mathf.Max(0,anchor.y-Length-height*.75f);
        if(nearest<0 || nearest>ShakeTime+Mathf.Sqrt(2*drop/challenge.acceleration)) return false;
        return InStrike(feet+velocity*nearest,Vector3.zero,radius);
    }

    bool InStrike(Vector3 start,Vector3 travel,float radius)
    {
        float reach=IceRadius+radius;
        float length2=travel.sqrMagnitude;
        for(int i=0;i<cluster.Length;i++)
        {
            var delta=start-transform.right*((i-1)*challenge.spread);
            float t=length2>0?Mathf.Clamp01(-Vector3.Dot(delta,travel)/length2):0;
            if((delta+t*travel).sqrMagnitude<=reach*reach) return true;
        }
        return false;
    }

    public void Advance(float dt)
    {
        if(dt<=0 || State==Phase.Spent || player.BlocksMovement) return;
        var feet=player.transform.position-transform.position;
        feet.y=body.bounds.min.y-transform.position.y;
        var from=hasPrevious?previousFeet:feet;
        hasPrevious=true;
        previousFeet=feet;
        if(State==Phase.Waiting)
        {
            if(!Approaching(feet,body.velocity,body.height,body.radius) || !challenge.Available(hasEvent)) return;
            State=Phase.Shaking;
            Pose();
            player.Notify(player.T("Traška ledas virš tako!", "Ice is cracking overhead!"));
            if(player.Story) challenge.Encounter(hasEvent,player.Story.Record);
            return;
        }

        elapsed+=dt;
        if(State==Phase.Shaking && elapsed>=ShakeTime)
        {
            State=Phase.Falling;
            elapsed-=ShakeTime;
        }
        if(State==Phase.Falling)
        {
            // Sweep only during the part of this frame when a tip crosses
            // the capsule. A long frame must not hit someone who left early.
            float drop=anchor.y-Length;
            float contact=Mathf.Sqrt(2*Mathf.Max(0,drop-feet.y-body.height)/challenge.acceleration);
            float impact=Mathf.Sqrt(2*drop/challenge.acceleration);
            float end=Mathf.Sqrt(2*Mathf.Clamp(drop-feet.y,0,drop)/challenge.acceleration);
            if(!hit && elapsed>=contact && elapsed-dt<=end && contact<=end)
            {
                var a=Vector3.Lerp(from,feet,1+(contact-elapsed)/dt);
                var b=Vector3.Lerp(from,feet,1+(end-elapsed)/dt);
                a.y=b.y=0;
                if(InStrike(a,b-a,body.radius))
                {
                    hit=true;
                    player.Supplies.Winter.Vitals.TakeDamage(challenge.damage, DamageSource.Icicle);
                }
            }
            if(elapsed>=impact)
            {
                State=Phase.Spent;
                if(player.Story) challenge.Complete(hasEvent,player.Story.Record);
                enabled=false;
            }
        }
        Pose();
    }

    void Pose()
    {
        bool live=State is Phase.Shaking or Phase.Falling;
        float exposed=State==Phase.Shaking?Mathf.SmoothStep(0,1,elapsed/.77f):live?1:0;
        float drop=State==Phase.Falling?.5f*challenge.acceleration*elapsed*elapsed:0;
        var trail=player && player.Story?player.Story.Trail:null;
        for(int i=0;i<cluster.Length;i++)
        {
            int side=i-1;
            var shard=cluster[i];
            shard.gameObject.SetActive(State!=Phase.Spent);
            float x=side*challenge.spread;
            float depth=(1-exposed)*.12f;
            var scale=shard.localScale;
            scale.y=Mathf.Lerp(.38f-.075f*side,1,exposed);
            shard.localScale=scale;
            shard.localPosition=anchor+new Vector3(Mathf.Lerp(.29f*side,x,exposed),depth-drop,0);
            float tilt=State==Phase.Shaking?Mathf.Sin(elapsed*53f+i*2-2)*9:0;
            shard.localRotation=Quaternion.Euler(0,side*33,tilt);
            if(State!=Phase.Spent)
                ChallengeTrail.Tint(shard,Color.Lerp(new Color(.49f,.52f,.68f),new Color(.48f,.91f,1),exposed));
            if(live && trail && trail.Route)
            {
                if(!marks[i])
                {
                    var p=transform.TransformPoint(x,.067f,0);
                    marks[i]=trail.Figure(null,"Fissure",p);
                    marks[i].localRotation=Quaternion.Euler(0,i*41,0);
                }
                marks[i].localScale=Vector3.one*Mathf.Lerp(.46f,1,exposed);
            }
            if(marks[i]) marks[i].gameObject.SetActive(live);
        }
    }

    public Snapshot Capture()=>new Snapshot {id=rockId,phase=State,elapsed=elapsed,hit=hit};
    public void Restore(Snapshot data)
    {
        State=data.phase; elapsed=data.elapsed; hit=data.hit;
        // StoryCampaign restores the player transform after the hazards.
        hasPrevious=false;
        Pose();
        enabled=State!=Phase.Spent;
    }
}
