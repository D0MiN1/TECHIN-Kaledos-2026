using UnityEngine;
using static ChallengeTrail;

public sealed class FrostTracks : TrailStop
{
    public override int Number => 6;
    public const float FordWidth=5.7f, FordLength=7.65f;
    public const float IslandWidth=3.25f, IslandLength=2.3f;
    const int Approach=6;
    static readonly Color Sage=new(.51f,.82f,.66f), Frost=new(.8f,.93f,.89f);
    Vector3[] steps;
    Transform[] soles,heels;
    Transform hole,ripple,spray;
    float pulse;
    float thaw;
    // Signed progress keeps the original save format. The south trail counts up.
    int nextStep;
    int Required=>world.Route?Approach:steps.Length;
    static bool Inside(Vector3 p,float x,float z)=>p.x*p.x/(x*x)+p.z*p.z/(z*z)<=1;
    public override bool InArea=>world.Route?Inside(Local,FordWidth,FordLength):Near;

    protected override void Build()
    {
        if(!world.Route) Part("Frozen ford",0,.01f,0,10,.02f,10,new Color(.23f,.58f,.81f));
        steps=new Vector3[world.Route?Approach*2:11];
        soles=new Transform[steps.Length];
        heels=new Transform[steps.Length];
        for(int i=0;i<steps.Length;i++)
        {
            float turn;
            if(world.Route)
            {
                // Both trails curve into the landing, with the toes pointing towards the island.
                int side=i<Approach?1:-1;
                float u=(side>0?i:steps.Length-1-i)/(Approach-1f);
                float span=FordLength-.3f-(IslandLength+.3f);
                steps[i]=side*new Vector3(1.02f*Mathf.Sin(u*Mathf.PI),0,.3f-FordLength+span*u);
                turn=Mathf.Atan(1.02f*Mathf.PI*Mathf.Cos(u*Mathf.PI)/span)*Mathf.Rad2Deg+(side<0?180:0);
            }
            else
            {
                steps[i]=new Vector3(1.35f*Mathf.Sin(i*.55f),0,i-5);
                turn=Mathf.Atan(.74f*Mathf.Cos(i*.55f))*Mathf.Rad2Deg;
            }
            // The dark edge preserves contrast on bright ice, above the 46 mm etched cracks.
            var foot=world.Group("Frost print",center+steps[i]+Vector3.up*(world.Route ? .048f : .022f));
            foot.localRotation=Quaternion.Euler(0,turn+(i%2==0?-9:9),0);
            Transform Stamp(string name,float z,float width,float depth)
            {
                var border=world.Figure(foot,"Print border",new Vector3(0,0,z));
                border.localScale=new Vector3(width+.065f,1,depth+.065f);
                var tread=world.Figure(foot,name+" tread",new Vector3(0,.002f,z));
                tread.name=name;
                tread.localScale=new Vector3(width,.023f,depth);
                return tread;
            }
            heels[i]=Stamp("Heel",-.244f,.38f,.206f);
            soles[i]=Stamp("Sole",.145f,.514f,.45f);
        }
        LightTrail();
        ripple=world.Figure(null,"Skating ripple",center);
        ripple.gameObject.SetActive(false);
        spray=world.Figure(null,"Ice spray",center);
        spray.gameObject.SetActive(false);
        hole=world.Figure(null,"Ice break",center);
        hole.gameObject.SetActive(false);
    }
    public override string Capture()=>nextStep.ToString();
    public override void Restore(string json)
    {
        int.TryParse(json,out nextStep);
        nextStep=Mathf.Clamp(nextStep,-Required,Required);
        LightTrail();
    }
    void LightTrail()
    {
        for(int i=0;i<steps.Length;i++)
        {
            int order=nextStep<0?steps.Length-1-i:i;
            Color color=order<Mathf.Abs(nextStep)?Frost:Sage;
            Tint(soles[i],color);
            Tint(heels[i],color);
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
        if(world.Route && Inside(point,IslandWidth,IslandLength)) return true;
        point.y=0;
        foreach(var step in steps) if((point-step).sqrMagnitude<.81f) return true;
        return false;
    }
    public override void Tick(float dt)
    {
        if(pulse>0)
        {
            pulse=Mathf.Max(0,pulse-dt);
            float wave=1-pulse/.46f;
            ripple.localScale=new Vector3(.26f+.41f*wave,1,.37f+.5f*wave);
            ripple.rotation=Quaternion.Euler(0,23*wave,0);
            ripple.gameObject.SetActive(pulse>0);
        }
        if(thaw>0)
        {
            thaw-=dt;
            float time=Mathf.Clamp01((1.6f-thaw)/.67f);
            spray.position=hole.position+Vector3.up*(time*(1-time)*1.44f);
            float radius=.3f+time;
            spray.localScale=new Vector3(radius,1-time*time,radius);
            spray.gameObject.SetActive(time<1);
            if(thaw<=0) hole.gameObject.SetActive(false);
        }
        var p=Local;
        if(!InArea) { ResetTrail(); return; }
        if(world.Route && Inside(p,IslandWidth,IslandLength))
        {
            if(p.y>.65f) return;
            if(Mathf.Abs(nextStep)==Approach && !Story.HasEvent("challenge-06.completed"))
            {
                Complete();
                Hint("Salos viduryje sužibo Mėlyno ledo šukė.","The Blue Ice shard shines at the heart of the island.");
            }
            ResetTrail();
            return;
        }
        if(!world.Route && Mathf.Abs(p.z)>5)
        {
            if(Mathf.Abs(nextStep)==steps.Length && p.z*nextStep>0 && p.y<=.25f)
                Complete();
            ResetTrail();
            return;
        }
        if(p.y>.25f) return;
        if(Safe(p))
        {
            if(Mathf.Abs(nextStep)==Required) return;
            p.y=0;
            int direction=nextStep==0?(p.z>0?-1:1):System.Math.Sign(nextStep);
            int i=direction>0?nextStep:steps.Length-1+nextStep;
            if((steps[i]-p).sqrMagnitude<.81f)
            {
                if(nextStep==0) Enter();
                if(GameOptions.Current.toonAccents)
                {
                    pulse=.46f;
                    ripple.position=center+steps[i]+Vector3.up*.067f;
                    ripple.localScale=new Vector3(.26f,1,.37f);
                    ripple.gameObject.SetActive(true);
                }
                nextStep+=direction;
                LightTrail();
            }
            return;
        }
        Enter();
        hole.position=center+new Vector3(p.x,.08f,p.z);
        hole.gameObject.SetActive(true); thaw=1.6f;
        Hint("Ledas lūžo! Sek žaliais pėdsakais.","The ice broke! Follow the green tracks.");
        bool north=nextStep<0 || (nextStep==0 && p.z>0);
        world.Move(center+Vector3.forward*((north?1:-1)*(world.Route?FordLength+.7f:5.8f)));
        ResetTrail();
    }
}
