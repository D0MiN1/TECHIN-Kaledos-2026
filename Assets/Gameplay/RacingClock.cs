using UnityEngine;
using static ChallengeTrail;

public sealed class RacingClock : TrailStop
{
    public static readonly Vector3 Site=new(23.85f,0,73.2f);
    public override int Number=>19;
    protected override Vector3 Location=>Site;
    public bool HasPhoto=>Story.HasEvent("challenge-19.completed") && !Story.HasEvent("challenge-21.completed");
    public TrailAction Window {get;private set;}
    Transform door,hand,print;
    float angle, beat;
    AudioSource escapement;
    AudioClip tick;
    bool alternate;
    protected override void Build()
    {
        var body=world.Group("Winter regulator",center+Vector3.up*1.29f);
        var solid=body.gameObject.AddComponent<BoxCollider>();
        solid.center=Vector3.zero;
        solid.size=new Vector3(1.13f,2.52f,.56f);
        world.Figure(body,"Regulator case",Vector3.down*1.29f);
        hand=world.Figure(null,"Regulator hands",center+new Vector3(0,2.034f,-.46f));
        door=world.Figure(null,"Pendulum hatch",center+new Vector3(-.44f,.851f,-.366f));
        print=world.Figure(null,"Sepia mount",center+new Vector3(0,.846f,-.309f));
        Window=TrailAction.Attach(body,"Atverti laikrodžio langelį","Open clock window",Open);
        Window.focusOffset=new Vector3(0,-.15f,-.45f);
        escapement=hand.gameObject.AddComponent<AudioSource>();
        escapement.playOnAwake=false;
        escapement.spatialBlend=1;
        escapement.rolloffMode=AudioRolloffMode.Linear;
        escapement.minDistance=2;
        escapement.maxDistance=16;
        var data=new float[1764];
        for(int i=0;i<data.Length;i++)
        {
            float t=i/22050f;
            data[i]=Mathf.Exp(-72*t)*(.44f*Mathf.Sin(7100*t)+.18f*Mathf.Sin(18500*t));
        }
        tick=AudioClip.Create("Escapement",data.Length,1,22050,false);
        tick.SetData(data,0);
    }

    public void StartCurse()
    {
        bool cursed=!Story.HasEvent("challenge-19.completed");
        Player.Supplies.Winter.SetClockCurse(cursed);
        print.gameObject.SetActive(cursed);
        door.localRotation=Quaternion.Euler(0,cursed?0:112,0);
        Window.enabled=cursed;
        if(!cursed) return;
        Enter();
        Hint("Laikas ×2 · rask laikrodį senose dirbtuvėse [M].","Time ×2 · find the clock in the Old Workshop [M].");
    }

    void Open()
    {
        if(Story.HasEvent("challenge-19.completed")) return;
        Player.Supplies.Winter.SetClockCurse(false);
        if(Player.Supplies.Winter.Vitals.Ended) return;
        Complete();
        Window.enabled=false;
        print.gameObject.SetActive(false);
        door.localRotation=Quaternion.Euler(0,112,0);
        ShowPhoto();
    }

    public void ShowPhoto()
    {
        if(HasPhoto) Player.OpenKeepsake(true);
    }

    public override void Tick(float dt)
    {
        if(Local.sqrMagnitude>16*16 || Player.BlocksMovement) return;
        if((beat-=dt)<=0)
        {
            beat=Window.enabled?.5f:1f;
            alternate=!alternate;
            escapement.pitch=alternate?1:.78f;
            escapement.PlayOneShot(tick,GameOptions.Current.effects*.55f);
        }
        angle=Mathf.Repeat(angle+dt*(Window.enabled?284:6),360);
        hand.localRotation=Quaternion.Euler(0,0,-angle);
    }

    public override void Dispose() { if(tick) Object.Destroy(tick); }

}
