using UnityEngine;
using static ChallengeTrail;

public sealed class FrozenSpruces : TrailStop
{
    public override int Number => 11;
    readonly Transform[] needles=new Transform[6];
    readonly Transform[] fringes=new Transform[6];
    readonly Transform[] branches=new Transform[6];
    public float Age { get; private set; }=-1;
    bool struck;
    bool reverse;
    float Offset(int i)=>(reverse?2-i/2:i/2)*.18f;
    static float Side(int i)=>i%2==0?-1:1;
    static float Width(int i)=>3.42f+.38f*Mathf.Cos(i*4.3f);
    static float Lane(int i)=>i/2*2-2+.21f*Mathf.Sin(i*2);
    protected override void Build()
    {
        for(int i=0;i<6;i++)
        {
            float x=Side(i)*Width(i), z=Lane(i);
            branches[i]=world.Spruce(center+new Vector3(x,0,z),.75f+.16f*Mathf.Sin(i*11));
            var fringe=fringes[i]=world.Figure(branches[i],"Rime fringe",Vector3.up*1.1f);
            fringe.gameObject.SetActive(false);
            needles[i]=world.Group("Ice needle",center+new Vector3(x,1,z));
            world.Figure(needles[i],"Rime dart");
            needles[i].gameObject.SetActive(false);
        }
    }
    public override void Tick(float dt)
    {
        if(Age>=2) return;
        if(Age<0)
        {
            if(!Near || Mathf.Abs(Local.z)>5.5f || Mathf.Abs(Local.x)>4.1f) return;
            reverse=Local.z>0;
            Enter(); Age=0;
            Hint("Šerkšnas bėga nuo šakos ant šakos…","Frost is racing along the boughs…");
        }
        float from=Age;
        Age=Mathf.Min(2,Age+dt);
        Pose(from,true);
        if(Age>=2) Complete();
    }

    void Pose(float from,bool damage)
    {
        for(int i=0;i<branches.Length;i++)
        {
            float t=Age-Offset(i);
            float side=Side(i);
            if(t>=0)
            {
                var ice=Color.Lerp(Color.white,new Color(.43f,.85f,1),Mathf.SmoothStep(0,1,t*2));
                Tint(branches[i],ice);
                var fringe=fringes[i];
                float rise=Mathf.SmoothStep(0,1,t/.49f);
                fringe.gameObject.SetActive(true);
                fringe.localScale=new Vector3(1.05f,rise,1.05f);
                fringe.localPosition=Vector3.up*(1.52f-.36f*rise);
                var bend=Mathf.Sin(Mathf.Clamp01(t/.68f)*Mathf.PI);
                branches[i].rotation=Quaternion.Euler(0,branches[i].position.z*71,-side*bend*6);
            }
            var spike=needles[i];
            spike.gameObject.SetActive(t>=.43f && t<1.63f);
            float x=Width(i)-Mathf.Max(0,t-.65f)*8.2f;
            spike.position=center+new Vector3(side*x,.66f,Lane(i));
            float length=Mathf.Clamp01((t-.43f)/.22f);
            spike.localScale=new Vector3(length,length,length);
            spike.localRotation=Quaternion.Euler(t*610*side,0,0);
            // Sweep only the segment travelled since the previous frame, including a slow frame at launch.
            float last=Width(i)-Mathf.Max(0,from-Offset(i)-.65f)*8.2f;
            if(damage && !struck && t>=.65f && from-Offset(i)<1.63f && Local.y<.8f &&
                Mathf.Abs(Local.z-Lane(i))<.43f && Local.x*side>=Mathf.Max(x,Width(i)-8.2f*.98f)-.5f && Local.x*side<=last+.5f)
            {
                struck=true;
                Player.Supplies.Winter.Vitals.TakeDamage(.09f, DamageSource.IceNeedle);
            }
        }
    }
    public override string Capture() => JsonUtility.ToJson(new State{elapsed=Age,hit=struck,reverse=reverse});
    [System.Serializable] class State { public float elapsed; public bool hit,reverse; }
    public override void Restore(string json)
    {
        var state=JsonUtility.FromJson<State>(json);
        Age=state.elapsed; struck=state.hit; reverse=state.reverse;
        if(Age>=0) Pose(Age,false);
    }
}
