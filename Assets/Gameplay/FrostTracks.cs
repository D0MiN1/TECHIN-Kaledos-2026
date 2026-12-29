using UnityEngine;
using static ChallengeTrail;

public sealed class FrostTracks : TrailStop
{
    public override int Number => 6;
    readonly Vector3[] steps=new Vector3[11];
    Transform hole;
    float thaw;
    // Positive counts start at the southern end (including legacy saves).
    int nextStep;
    readonly Transform[] soles=new Transform[11];
    protected override void Build()
    {
        Part("Frozen ford",0,.01f,0,10,.02f,10,new Color(.23f,.58f,.81f));
        for(int i=0;i<steps.Length;i++)
        {
            float x=1.35f*Mathf.Sin(i*.55f);
            steps[i]=new Vector3(x,0,i-5);
            // The dark edge keeps each alternating boot print distinct on bright ice.
            // The MainWorld ford sits at 43 mm with etched cracks at 46 mm.
            var foot=world.Group("Frost print",center+steps[i]+Vector3.up*(world.Route ? .048f : .022f));
            float turn=Mathf.Atan(.74f*Mathf.Cos(i*.55f))*Mathf.Rad2Deg;
            foot.localRotation=Quaternion.Euler(0,turn+(i%2==0?-9:9),0);
            void Stamp(string name,float z,float width,float depth)
            {
                var border=world.Figure(foot,"Print border",new Vector3(0,0,z));
                border.localScale=new Vector3(width+.065f,1,depth+.065f);
                var tread=world.Figure(foot,name+" tread",new Vector3(0,.002f,z));
                tread.name=name;
                tread.localScale=new Vector3(width,.023f,depth);
                Tint(tread,new Color(.23f,1,.54f));
            }
            Stamp("Heel",-.244f,.38f,.206f);
            Stamp("Sole",.145f,.514f,.45f);
            soles[i]=foot.Find("Sole");
        }
        hole=world.Figure(null,"Ice break",center);
        hole.gameObject.SetActive(false);
    }
    public override string Capture()=>nextStep.ToString();
    public override void Restore(string json)
    {
        int.TryParse(json,out nextStep);
        nextStep=Mathf.Clamp(nextStep,-steps.Length,steps.Length);
        LightTrail();
    }
    void LightTrail()
    {
        for(int i=0;i<steps.Length;i++)
        {
            int order=nextStep<0?steps.Length-1-i:i;
            Tint(soles[i],order<Mathf.Abs(nextStep)?new Color(.72f,1,.8f):new Color(.23f,1,.54f));
        }
    }
    void ResetTrail()
    {
        if(nextStep==0) return;
        nextStep=0;
        LightTrail();
    }
    public bool Safe(Vector3 point)
    {
        point.y=0;
        foreach(var step in steps) if((point-step).sqrMagnitude<.81f) return true;
        return false;
    }
    public override void Tick(float dt)
    {
        if(thaw>0)
        {
            thaw-=dt;
            if(thaw<=0) hole.gameObject.SetActive(false);
        }
        var p=Local;
        if(!Near) { ResetTrail(); return; }
        if(Mathf.Abs(p.z)>5)
        {
            if(Mathf.Abs(nextStep)==steps.Length && p.z*nextStep>0 && p.y<=.25f)
            {
                if(!Story.HasEvent("challenge-06.completed"))
                    Hint("Ledas atlaikė. Šukė sužibo šiauriniame krante.","The ice held. A shard shines on the north bank.");
                Complete();
            }
            ResetTrail();
            return;
        }
        if(p.y>.25f) return;
        if(Safe(p))
        {
            p.y=0;
            int direction=nextStep==0?(p.z>0?-1:1):System.Math.Sign(nextStep);
            int i=direction>0?nextStep:steps.Length-1+nextStep;
            if(i>=0 && i<steps.Length && (steps[i]-p).sqrMagnitude<.81f)
            {
                if(nextStep==0) Enter();
                nextStep+=direction;
                LightTrail();
            }
            return;
        }
        Enter();
        hole.position=center+new Vector3(Local.x,.08f,Local.z);
        hole.gameObject.SetActive(true); thaw=1.6f;
        Hint("Ledas lūžo! Sek žaliais pėdsakais.","The ice broke! Follow the green tracks.");
        bool north=nextStep<0 || (nextStep==0 && p.z>0);
        world.Move(center+Vector3.forward*(north?5.8f:-5.8f));
        ResetTrail();
    }
}
