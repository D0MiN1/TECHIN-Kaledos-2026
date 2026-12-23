using System.Collections.Generic;
using UnityEngine;
using static ChallengeTrail;

public sealed class BootHound : TrailStop
{
    public override int Number=>18;
    protected override Vector3 Location=>world.StartPoint+new Vector3(-2.2f,0,-2.8f);
    readonly Queue<Vector3> tracks=new(48);
    readonly Transform[] legs=new Transform[4];
    Transform dog,tail,boot,sock,stolen;
    TrailAction recover;
    Vector3 last,escape;
    float gait,summoned,searchTime;
    public bool Searching=>searchTime>0 && !Missing && !pacified && summoned<=0;
    bool running,pursuing,pacified;
    float delay=5,elapsed,rest,fleeLeft,stalled;
    HoundCourse course;
    public bool Pacified=>pacified;
    public bool Closing=>pursuing && !pacified && rest<=0 && !Missing;
    public override bool InArea=>Missing;
    public float Speed {get; private set;}
    float ChaseSpeed=>summoned>0 ? 8.4f : Mathf.Lerp(2.45f,6.35f,Mathf.Clamp01(elapsed/28));
    public bool Missing {get;private set;}
    public float SpeedFactor=>Missing?.63f:1;
    public Transform Dog=>dog;

    protected override void Build()
    {
        course=new HoundCourse();
        last=world.StartPoint;
        if(!HoundCourse.Project(center,out var den)) den=world.StartPoint;
        dog=world.Group("Bramble",den);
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
        recover.PrioritizeWhenVisible=true;
        SetBoot(false);
        Wait(last,1);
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

    // Follow the same physical trail more slowly while trying to pick up the scent.
    // Repeatedly stepping over a boundary must not keep the hound at bay forever.
    public bool LoseScent(float seconds)
    {
        if(!Closing || summoned>0 || searchTime>0 || elapsed<5) return false;
        searchTime=seconds;
        elapsed=0;
        return true;
    }
    public void Summon(float seconds)
    {
        if(pacified) return;
        searchTime=0;
        summoned=seconds;
        rest=0;
        tracks.Clear();
        course.Reset();
    }

    public void StandDown()
    {
        if(Missing) { running=false; Recover(); }
        pacified=true;
        summoned=0;
        Speed=0;
        tracks.Clear();
        course.Reset();
        Pose(0);
    }

    void Recover()
    {
        if(!Missing || running) return;
        SetBoot(false);
        Complete();
        summoned=elapsed=0;
        rest=32;
        tracks.Clear();
        course.Reset();
        Hint("Batas atgautas. Šuo trumpam atsiliks.","Boot recovered. The hound will hang back for a while.");
    }

    public override void Tick(float dt)
    {
        if(Player.BlocksMovement || dt<=0 || pacified) return;
        var pos=Player.transform.position;
        var gap=Vector3.Distance(dog.position,pos);
        if(!pursuing)
        {
            delay-=dt;
            if(delay>0 && summoned<=0) { Pose(0); return; }
            Enter();
            pursuing=true;
            Hint("Šuo seka tavo pėdomis ir greitėja!","The hound is on your trail and gaining speed!");
        }
        rest=Mathf.Max(0,rest-dt);
        searchTime=Mathf.Max(0,searchTime-dt);
        if(Missing)
        {
            // If the player walks away, carry the boot after them instead of stranding it in another region.
            if(running)
            {
                fleeLeft-=dt;
                Move(escape,dt,5.75f);
                if(fleeLeft<=0 || (escape-dog.position).sqrMagnitude<.05f)
                {
                    running=false;
                    recover.enabled=true;
                    course.Reset();
                }
            }
            else if(gap>2.05f || !CanReach(pos)) Move(pos,dt,5.1f);
            else Wait(pos,dt);
        }
        else
        {
            // Retain recent footfalls around bends. Discontinuous tracks (lift, mist) require a new path.
            if((pos-last).sqrMagnitude>16) { tracks.Clear(); course.Reset(); }
            if((pos-last).sqrMagnitude>.36f)
            {
                last=pos;
                if(tracks.Count>=24) tracks.Dequeue();
                tracks.Enqueue(pos);
            }
            while(tracks.Count>0 && (tracks.Peek()-dog.position).sqrMagnitude<.42f) tracks.Dequeue();
            if(rest<=0 && !Searching) elapsed+=dt;
            Speed=Searching?1.45f:ChaseSpeed;
            if(rest>0 && gap<5) Wait(pos,dt);
            else if(rest<=0 && gap<1.04f && CanReach(pos)) Steal();
            else
            {
                var goal=tracks.Count>0 && gap>1.75f && summoned<=0 ? tracks.Peek() : pos;
                Move(goal,dt,Speed);
                // Discard a footprint inside a closed door or above a jump if it cannot be reached.
                if(stalled>.52f && tracks.Count>0) { tracks.Dequeue(); course.Reset(); stalled=0; }
            }
        }
        summoned=Mathf.Max(0,summoned-dt);
        tail.localRotation=Quaternion.Euler(-31,0,Mathf.Sin(Time.time*11)*33);
    }

    bool CanReach(Vector3 pos) =>
        !Physics.Linecast(dog.position+Vector3.up*.6f,pos+Vector3.up*.65f,out var obstruction,
            ~0,QueryTriggerInteraction.Ignore) || obstruction.transform.IsChildOf(Player.transform);

    void Wait(Vector3 pos,float dt)
    {
        var face=Vector3.ProjectOnPlane(pos-dog.position,Vector3.up);
        if(face.sqrMagnitude>.01f)
            dog.rotation=Quaternion.RotateTowards(dog.rotation,Quaternion.LookRotation(face),420*dt);
        Pose(0);
    }

    void Steal()
    {
        SetBoot(true);
        running=true;
        recover.enabled=false;
        tracks.Clear();
        course.Reset();
        fleeLeft=1.35f;
        escape=dog.position;
        float best=0;
        for(int i=0;i<12;i++)
        {
            var dir=Quaternion.Euler(0,30*i,0)*Vector3.forward;
            var start=dog.position+Vector3.up*.62f;
            float length=Physics.SphereCast(start,.25f,dir,out var hit,5.5f,~0,QueryTriggerInteraction.Ignore)
                ? Mathf.Max(0,hit.distance-.22f):5.5f;
            if(length<2 || !HoundCourse.Project(dog.position+dir*length,out var end) ||
                UnityEngine.AI.NavMesh.Raycast(dog.position,end,out _,UnityEngine.AI.NavMesh.AllAreas)) continue;
            float score=Vector3.Distance(end,Player.transform.position);
            if(score>best) { best=score; escape=end; }
        }
        var key=GameOptions.Current.interact;
        Hint($"Šuo pagriebė batą! Pasivyk ir atsiimk [{key}].",$"The hound stole your boot! Catch it and press {key}.");
    }

    void Move(Vector3 target,float dt,float speed)
    {
        Vector3 before=dog.position;
        dog.position=course.Advance(before,target,speed,dt,Player.transform);
        var dir=Vector3.ProjectOnPlane(dog.position-before,Vector3.up);
        var distance=dir.magnitude;
        if(distance>.0001f)
        {
            dog.rotation=Quaternion.RotateTowards(dog.rotation,Quaternion.LookRotation(dir),630*dt);
            stalled=0;
        }
        else stalled+=dt;
        gait+=distance*4.8f;
        Pose(Mathf.Clamp01(distance/(dt*2)));
    }

    void Pose(float stride)
    {
        for(int i=0;i<4;i++) legs[i].localRotation=Quaternion.Euler(
            (i==0 || i==3?1:-1)*Mathf.Sin(gait)*34*stride,0,0);
    }

    [System.Serializable] class Chase
    {
        public Vector3 dog,goal,last;
        public bool missing,fleeing,pursuing,pacified;
        public float seconds,elapsed,rest,delay,fleeLeft,yaw,search;
        public Vector3[] trail;
    }
    public override string Capture()=>JsonUtility.ToJson(new Chase{
        dog=dog.position,goal=escape,missing=Missing,fleeing=running,seconds=summoned,trail=tracks.ToArray(),
        search=searchTime,last=last,pursuing=pursuing,pacified=pacified,delay=delay,elapsed=elapsed,rest=rest,
        yaw=dog.eulerAngles.y,fleeLeft=fleeLeft});
    public override void Restore(string json)
    {
        if(string.IsNullOrEmpty(json))
        {
            if(Story.HasEvent("challenge-21.completed")) StandDown();
            return;
        }
        var state=JsonUtility.FromJson<Chase>(json);
        if(state==null || !float.IsFinite(state.dog.sqrMagnitude)) return;
        dog.SetPositionAndRotation(state.dog,Quaternion.Euler(0,state.yaw,0));
        escape=state.goal; summoned=state.seconds;
        running=state.fleeing; fleeLeft=state.fleeLeft;
        delay=state.delay; pursuing=state.pursuing; pacified=state.pacified;
        elapsed=state.elapsed; rest=state.rest; searchTime=Mathf.Clamp(state.search,0,10);
        Speed=pacified?0:Searching?1.45f:ChaseSpeed;
        tracks.Clear();
        course.Reset();
        last=state.last;
        if(state.trail!=null)
            foreach(var p in state.trail) if(float.IsFinite(p.sqrMagnitude)) tracks.Enqueue(p);
        SetBoot(state.missing);
        recover.enabled=Missing && !running;
        if(Story.HasEvent("challenge-21.completed")) StandDown();
    }

    public override void Dispose()=>course?.Dispose();
}
