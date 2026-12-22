using System.Collections.Generic;
using UnityEngine;
using static ChallengeTrail;

public sealed class BootHound : TrailStop
{
    public override int Number=>18;
    protected override Vector3 Location=>new(0,0,47);
    readonly Queue<Vector3> tracks=new(48);
    readonly Transform[] legs=new Transform[4];
    Transform dog,tail,boot,sock,stolen;
    TrailAction recover;
    Vector3 last,escape;
    float gait,summoned;
    bool running;
    public bool Missing {get;private set;}
    public float SpeedFactor=>Missing?.63f:1;
    public Transform Dog=>dog;

    protected override void Build()
    {
        dog=world.Group("Bramble",center);
        var fur=new Color(.65f,.29f,.126f);
        var cream=new Color(1,.79f,.51f);
        Transform Fur(string name,float x,float y,float z,float w,float h,float d,Color col)=>
            world.Detail(dog,name,new Vector3(x,y,z),new Vector3(w,h,d),col);
        Fur("Coat",0,.496f,0,.47f,.49f,.95f,fur);
        Fur("Chest",0,.48f,.265f,.43f,.53f,.43f,cream);
        Fur("Scarf",0,.716f,.324f,.55f,.152f,.475f,Red);
        Fur("Bell",0,.67f,.569f,.11f,.115f,.11f,Gold);
        Fur("Head",0,.899f,.408f,.56f,.501f,.542f,fur);
        Fur("Muzzle",0,.831f,.64f,.335f,.235f,.35f,cream);
        Fur("Nose",0,.884f,.793f,.147f,.091f,.091f,Dark);
        tail=Fur("Brush",0,.715f,-.5f,.152f,.494f,.164f,cream);
        for(int s=-1;s<=1;s+=2)
        {
            Fur("Ear",s*.223f,1.022f,.349f,.156f,.351f,.201f,Dark).localRotation=Quaternion.Euler(0,0,-s*28);
            Fur("Eye",s*.121f,.96f,.647f,.057f,.079f,.058f,Dark);
            Fur("Brow",s*.121f,1.024f,.613f,.091f,.043f,.061f,cream);
        }
        for(int i=0;i<4;i++) legs[i]=Fur("Paw",i%2==0?-.134f:.134f,.233f,i<2?.279f:-.274f,.139f,.461f,.158f,fur);
        boot=Player.GetComponent<ExplorerController>().animator.transform.Find("Waist/Hip L/Knee L/Foot L");
        sock=world.Detail(boot.parent,"Wool sock",boot.localPosition+new Vector3(0,-.045f,-.043f),new Vector3(.162f,.163f,.267f),cream);
        stolen=Object.Instantiate(boot,dog,false);
        stolen.localPosition=new Vector3(0,.71f,.846f);
        stolen.localRotation=Quaternion.Euler(0,90,35);
        recover=TrailAction.Attach(dog,"Atsiimti batą","Recover your boot",Recover);
        recover.focusOffset=Vector3.up*.83f;
        SetBoot(false);
        dog.gameObject.SetActive(false);
    }

    void SetBoot(bool missing)
    {
        Missing=missing;
        boot.GetComponent<Renderer>().enabled=!missing;
        boot.Find("Ink edge").gameObject.SetActive(!missing);
        sock.gameObject.SetActive(missing);
        stolen.gameObject.SetActive(missing);
        recover.enabled=missing;
    }

    public void Summon(float seconds) => summoned=seconds;

    public void StandDown()
    {
        running=false;
        if(Missing) Recover();
        summoned=0;
        dog.gameObject.SetActive(false);
    }

    void Recover()
    {
        if(!Missing || running) return;
        SetBoot(false);
        Complete();
        summoned=0;
        dog.gameObject.SetActive(false);
        Hint("Batas atgautas · vėl gali bėgti visu greičiu.","Boot recovered · full speed restored.");
    }

    public override void Tick(float dt)
    {
        if(Player.BlocksMovement || dt<=0) return;
        var pos=Player.transform.position;
        if(!Missing)
        {
            bool forest=Near && !Story.HasEvent("challenge-18.completed");
            if(!forest && (summoned<=0 || pos.z<199))
            {
                if(dog.gameObject.activeSelf) dog.gameObject.SetActive(false);
                return;
            }
            summoned=Mathf.Max(0,summoned-dt);
            if(!dog.gameObject.activeSelf || (last-pos).sqrMagnitude>64)
            {
                Enter();
                tracks.Clear();
                last=pos;
                // Start on the approach, following recorded footsteps round the bends.
                dog.position=forest?new Vector3(0,.06f,40):new Vector3(-8.8f,11.06f,204.8f);
                if((dog.position-pos).sqrMagnitude<9)
                    dog.position+=forest?Vector3.forward*5:Vector3.right*3.8f;
                dog.gameObject.SetActive(true);
                Hint("Šuo seka pėdsakais! Nesustok.","A hound is tracking you! Keep moving.");
            }
            bool moving=(pos-last).sqrMagnitude>.09f;
            if(moving)
            {
                last=pos;
                if(tracks.Count>=48) tracks.Dequeue();
                tracks.Enqueue(last);
            }
            while(tracks.Count>0 && (tracks.Peek()-dog.position).sqrMagnitude<.04f) tracks.Dequeue();
            var goal=tracks.Count>0?tracks.Peek():pos;
            var gap=(dog.position-pos).sqrMagnitude;
            if(gap<.91f && (!Physics.Linecast(dog.position+Vector3.up*.6f,pos+Vector3.up*.65f,
                out var obstruction,~0,QueryTriggerInteraction.Ignore) || obstruction.transform.IsChildOf(Player.transform)))
                Steal();
            else Move(goal,dt,3.35f);
        }
        else if(running)
        {
            Move(escape,dt,5.75f);
            if((escape-dog.position).sqrMagnitude<.02f)
            {
                running=false;
                recover.enabled=true;
                dog.LookAt(new Vector3(pos.x,dog.position.y,pos.z));
            }
        }
        tail.localRotation=Quaternion.Euler(-31,0,Mathf.Sin(Time.time*11)*33);
    }

    void Steal()
    {
        SetBoot(true);
        running=true;
        recover.enabled=false;
        escape=dog.position;
        // Pick the longest unobstructed dash with ground under its end.
        float best=0;
        for(int i=0;i<8;i++)
        {
            var dir=Quaternion.Euler(0,45*i,0)*Vector3.forward;
            var start=dog.position+Vector3.up*.64f;
            float length=Physics.SphereCast(start,.25f,dir,out var hit,5.5f,~0,QueryTriggerInteraction.Ignore)
                ? Mathf.Max(0,hit.distance-.2f):5.5f;
            if(length<=best || !Physics.Raycast(start+dir*length,Vector3.down,out var floor,1.29f,~0,QueryTriggerInteraction.Ignore)) continue;
            best=length; escape=floor.point+Vector3.up*.06f;
        }
        Hint("Šuo pagriebė batą! Pasivyk ir atsiimk [E].","The hound stole your boot! Catch it and press E.");
    }

    void Move(Vector3 target,float dt,float speed)
    {
        var dir=Vector3.ProjectOnPlane(target-dog.position,Vector3.up);
        if(dir.sqrMagnitude>.001f) dog.rotation=Quaternion.LookRotation(dir);
        dog.position=Vector3.MoveTowards(dog.position,target,speed*dt);
        gait+=speed*dt*4;
        for(int i=0;i<4;i++) legs[i].localRotation=Quaternion.Euler((i==0 || i==3?1:-1)*Mathf.Sin(gait)*34,0,0);
    }

    [System.Serializable] class Chase {public Vector3 dog,goal; public bool missing,fleeing; public float seconds; public Vector3[] trail;}
    public override string Capture()=>dog.gameObject.activeSelf ? JsonUtility.ToJson(new Chase{
        dog=dog.position,goal=escape,missing=Missing,fleeing=running,seconds=summoned,trail=tracks.ToArray()}) : "";
    public override void Restore(string json)
    {
        if(string.IsNullOrEmpty(json)) return;
        var state=JsonUtility.FromJson<Chase>(json);
        dog.position=state.dog; escape=state.goal; summoned=state.seconds;
        running=state.fleeing;
        tracks.Clear();
        last=dog.position;
        foreach(var p in state.trail) { last=p; tracks.Enqueue(p); }
        SetBoot(state.missing);
        recover.enabled=Missing && !running;
        dog.gameObject.SetActive(true);
    }
}
