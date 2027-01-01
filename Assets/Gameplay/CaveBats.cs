using UnityEngine;
using static ChallengeTrail;

public sealed class CaveBats : TrailStop
{
    public override int Number => 10;
    Transform swarm,lantern;
    Vector3 lampRest;
    Light lightSource;
    public float Charge { get; private set; }
    public bool Guarding => swarm.gameObject.activeSelf;
    float clock, scatter;
    public Transform Lantern=>lantern;
    const float EscapeTime=1.48f;
    public static readonly Vector3 Wrist=new(.233f,.134f,-.044f);
    static readonly Vector3[] Roost={
        new(-1.16f,1.04f,.22f), new(-.76f,2.11f,.56f), new(0,1.51f,-.54f),
        new(.72f,2.16f,.48f), new(1.19f,.99f,.12f)
    };
    readonly Transform[] bats=new Transform[Roost.Length];
    protected override void Build()
    {
        foreach(int side in new[]{-1,1})
            Part("Basalt",side*3.5f,1.8f,0,3,3.6f,7,Slate,true);
        Part("Cave arch",0,3.45f,0,4,.6f,1.25f,Slate);
        swarm=world.Group("Swarm",center+Vector3.up*1.3f);
        swarm.gameObject.AddComponent<BoxCollider>().size=new Vector3(4,2.6f,.15f);
        // Keep the eye glints and ear folds legible under the unlit arch.
        var bounce=new MaterialPropertyBlock();
        bounce.SetFloat("_Glow",.29f);
        for(int i=0;i<bats.Length;i++)
        {
            var bat=bats[i]=world.Figure(null,"Pipistrelle",center+Roost[i]);
            bat.GetComponent<Renderer>().SetPropertyBlock(bounce);
            for(int side=-1;side<=1;side+=2)
            {
                var wing=world.Figure(bat,"Scalloped wing",new Vector3(side*.095f,.015f,.011f));
                wing.localScale=new Vector3(side,1,1);
                world.Figure(wing,"Night pinion",Wrist);
            }
        }
        Fly();
        lantern=Part("Cave lantern",0,.66f,-4,.56f,.92f,.56f,Gold);
        // Cage, cap and loop move with the oil lamp, including during a restored run.
        lantern.GetComponent<Renderer>().enabled=false;
        var lamp=world.Figure(lantern,"Storm lamp").GetComponent<Renderer>();
        // Sit the foot on the ice trail, even if the lantern mesh or its pivot changes.
        float surface=center.y+(world.Route ? .019f : 0);
        lampRest=lantern.position+Vector3.up*(surface-lamp.bounds.min.y);
        lantern.position=lampRest;
        lightSource=lantern.gameObject.AddComponent<Light>();
        lightSource.enabled=false; lightSource.color=Gold; lightSource.range=5; lightSource.intensity=4;
        TrailAction.Attach(lantern,"Paimti žibintą · 8 s","Take lantern · 8 s",()=>{
            Enter(); Charge=8; SetLamp();
            if(world.Route) Hint("Žibintas rodo kelią pro rūką. Sek aukso kibirkštimis.",
                "The lamp lights a way through the mist. Follow the gold sparks.");
        });
    }
    void SetLamp()
    {
        bool lit=Charge>0;
        lightSource.enabled=lit;
        lightSource.intensity=2.9f+Mathf.Min(1,Charge)*1.3f;
        lantern.GetComponent<TrailAction>().enabled=!lit;
        var actor=Player.transform;
        lantern.position=lit ? actor.position+actor.right*.47f+actor.forward*.19f+Vector3.up*.91f
            :lampRest;
    }
    public override void Tick(float dt)
    {
        if(Charge>0)
        {
            Charge=Mathf.Max(0,Charge-dt);
            SetLamp();
        }
        if(!Guarding && scatter<=0) return;
        var p=Local;
        if(scatter<=0 && (Mathf.Abs(p.z)>18 || Mathf.Abs(p.x)>12)) return;
        clock+=dt;
        if(Guarding && Charge>0 && Mathf.Abs(p.x)<2.65f && Mathf.Abs(p.z)<2.4f)
        {
            // Keep the flock on unit transforms. Only the invisible gate is solid.
            swarm.gameObject.SetActive(false);
            scatter=EscapeTime;
            Complete();
        }
        scatter=Mathf.Max(0,scatter-dt);
        Fly();
    }

    void Fly()
    {
        for(int i=0;i<bats.Length;i++)
        {
            var bat=bats[i];
            int side=i<2?-1:1;
            float t=Guarding?0:Mathf.Clamp01((EscapeTime-scatter-(i%3)*.07f)/(EscapeTime-.14f));
            if(t>=1) { bat.gameObject.SetActive(false); continue; }
            float swoop=clock*(2.15f+.13f*i)+2.39f*i;
            float beat=clock*(22f+1.6f*i)+i*3.86f;
            float flap=Mathf.Sin(beat);
            float turn=Mathf.SmoothStep(0,1,t*3.5f);
            float retreat=t*t;
            float spread=Mathf.Sin(t*Mathf.PI);
            var offset=Roost[i]+new Vector3(.21f*Mathf.Sin(swoop),.238f*Mathf.Sin(1.7f*swoop)-.047f*flap,
                .32f*Mathf.Cos(swoop));
            // Turn inside the throat of the arch, then bank into the wider cavern.
            // Keep the outside pair low until the last wingtip clears the jamb.
            offset.z+=10*retreat-.44f*spread;
            float clear=Mathf.SmoothStep(0,1,(offset.z-3.85f)/5.5f);
            float lane=i==2?0:i is 0 or 4?1.07f:.79f;
            offset.x=Mathf.Lerp(offset.x,side*lane+.095f*Mathf.Sin(swoop),turn)+side*clear*2.35f;
            float lift=i==2?2.22f:i is 0 or 4?1.31f:2.16f;
            offset.y=Mathf.Lerp(offset.y,lift+.116f*Mathf.Sin(swoop),turn)+clear*.65f;
            bat.position=center+offset;
            bat.rotation=Quaternion.Euler(7*Mathf.Cos(1.7f*swoop)-18*spread,
                Mathf.Lerp(14*Mathf.Sin(swoop)-side*11,-side*166,turn),
                14*Mathf.Cos(swoop)+side*32*Mathf.Sin(turn*Mathf.PI));
            bat.localScale=Vector3.one*(i==2?1.06f:.84f+.04f*(i%3))*(1-Mathf.SmoothStep(0,1,(t-.82f)/.18f));
            for(int j=0;j<2;j++)
            {
                float sign=j*2-1;
                var wing=bat.GetChild(j);
                wing.localRotation=Quaternion.Euler(0,sign*(6+9*Mathf.Cos(beat)),sign*(42*flap-8));
                wing.GetChild(0).localRotation=Quaternion.Euler(0,-14+14*flap,18*Mathf.Sin(beat-.86f)-4);
            }
        }
    }

    public override void Draw()
    {
        if(Charge>0) WinterUI.Badge(new Rect(16,world.Route?150:54,170,28),Player.T("Žibintas · ","Lantern · ")+Mathf.CeilToInt(Charge)+" s");
    }
    public override string Capture() => Charge.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
    public override void Restore(string json)
    {
        Charge=float.Parse(json,System.Globalization.CultureInfo.InvariantCulture);
        scatter=0;
        swarm.gameObject.SetActive(!Story.HasEvent("challenge-10.completed"));
        foreach(var bat in bats) bat.gameObject.SetActive(Guarding);
        if(Guarding) Fly();
        SetLamp();
    }
}
