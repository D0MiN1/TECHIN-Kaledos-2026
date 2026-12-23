using System;
using UnityEngine;

public sealed class FallingIcicle : MonoBehaviour
{
    public enum Phase { Waiting, Shaking, Falling, Spent }
    [Serializable] public struct Snapshot { public string id; public Phase phase; public float elapsed; public bool hit; }

    public IcicleChallenge challenge;
    // The root marks the impact point. The authored spike is one metre long.
    public Transform spike;
    Transform warning;
    void ShowStrike()
    {
        if(!player || !player.Story || !player.Story.Trail || !player.Story.Trail.Route) return;
        if(!warning)
        {
            var trail=player.Story.Trail;
            warning=trail.Group("Fracture",transform.position+Vector3.up*.067f);
            for(int i=0;i<6;i++)
            {
                var turn=Quaternion.Euler(0,60*i,0);
                var crack=trail.Detail(warning,"Fissure",turn*Vector3.forward*.36f,
                    new Vector3(.052f,.025f,.24f),new Color(.14f,.31f,.57f),PrimitiveType.Cube);
                crack.localRotation=turn*Quaternion.Euler(0,18,0);
            }
        }
        warning.localScale=Vector3.one*(State==Phase.Shaking?Mathf.Lerp(1.85f,1,elapsed):1);
    }
    public string rockId;
    public Phase State { get; private set; }
    float elapsed;
    bool hit;
    Vector3 anchor;
    MarketAdventure player;
    CharacterController body;
    Func<string,bool> hasEvent;
    void Awake() => anchor = spike.localPosition;
    void Start()
    {
        player = FindAnyObjectByType<MarketAdventure>();
        body = player.GetComponent<CharacterController>();
        if (player.Story) hasEvent = player.Story.HasEvent;
    }
    void Update() => Advance(Time.deltaTime);

    public void Advance(float dt)
    {
        if (dt <= 0 || State == Phase.Spent || player.BlocksMovement) return;
        var feet = player.transform.position - transform.position;
        if (State == Phase.Waiting)
        {
            if (Mathf.Abs(feet.y) > 1.8f || feet.x*feet.x + feet.z*feet.z > challenge.triggerRadius*challenge.triggerRadius ||
                !challenge.Available(hasEvent)) return;
            State = Phase.Shaking;
            ShowStrike();
            player.Notify(player.T("Traška ledas virš tako!", "Ice is cracking overhead!"));
            if (player.Story) challenge.Encounter(hasEvent,player.Story.Record);
            return; // Give a full second from the frame of detection.
        }
        float previousTip = spike.position.y - 1f;
        elapsed += dt;
        if (State == Phase.Shaking && elapsed >= 1f)
        {
            State = Phase.Falling;
            elapsed -= 1f;
        }
        Pose();
        if (State != Phase.Falling) return;
        float tip = spike.position.y - 1f;
        float radius = body.radius + .16f;
        if (!hit && feet.x*feet.x + feet.z*feet.z <= radius*radius &&
            tip <= body.bounds.max.y && previousTip >= body.bounds.min.y)
        {
            hit = true;
            var vitals = player.Supplies.Winter.Vitals;
            vitals.TakeDamage(challenge.damage);
        }
        if (spike.localPosition.y <= 1f)
        {
            State = Phase.Spent;
            Pose();
            if (player.Story) challenge.Complete(hasEvent,player.Story.Record);
            enabled = false;
        }
    }

    void Pose()
    {
        if(State is Phase.Shaking or Phase.Falling) ShowStrike();
        else if(warning) warning.gameObject.SetActive(false);
        spike.gameObject.SetActive(State != Phase.Spent);
        float tilt = State == Phase.Shaking ? Mathf.Sin(elapsed*53f)*9f : 0;
        spike.localRotation = Quaternion.Euler(0,0,tilt);
        var position = anchor;
        if (State == Phase.Falling) position.y = Mathf.Max(1f,anchor.y - .5f*challenge.acceleration*elapsed*elapsed);
        spike.localPosition = position;
    }
    public Snapshot Capture() => new Snapshot { id=rockId, phase=State, elapsed=elapsed, hit=hit };
    public void Restore(Snapshot data)
    {
        State=data.phase; elapsed=data.elapsed; hit=data.hit;
        Pose();
        enabled=State != Phase.Spent;
    }
}
