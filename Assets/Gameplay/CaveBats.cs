using UnityEngine;
using static ChallengeTrail;

public sealed class CaveBats : TrailStop
{
    public override int Number => 10;
    Transform swarm,lantern;
    Vector3 lampRest;
    public static readonly Vector3 VillageStand=new(1.38f,.019f,6.6f);
    public bool Packed { get; private set; }
    bool atMouth, warned;
    TrailAction pickup;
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
        var site=world.Route?VillageStand:center-Vector3.forward*4;
        if(world.Route)
        {
            var plinth=world.Figure(null,"Lamp plinth",site);
            var solid=plinth.gameObject.AddComponent<BoxCollider>();
            solid.center=Vector3.up*.235f;
            solid.size=new Vector3(.63f,.47f,.63f);
        }
        lantern=world.Group("Cave lantern",site);
        // Cage, cap and loop move with the oil lamp, including during a restored run.
        var lamp=world.Figure(lantern,"Storm lamp").GetComponent<Renderer>();
        float surface=site.y+(world.Route?.48f:0);
        lampRest=lantern.position+Vector3.up*(surface-lamp.bounds.min.y);
        lantern.position=lampRest;
        lightSource=lantern.gameObject.AddComponent<Light>();
        lightSource.enabled=false; lightSource.color=Gold; lightSource.range=5; lightSource.intensity=4;
        pickup=TrailAction.Attach(lantern,"Pasiimti olos žibintą","Pack cave lantern",()=>{
            if(Packed) return;
            Enter();
            Packed=world.Route;
            if(!world.Route) Charge=8;
            SetLamp();
            if(world.Route) Hint("Žibintas kuprinėje. Prie olos jis įsižiebs 8 sekundėms.",
                "Lantern packed. It will light for 8 seconds at the cave.");
        });
        if(world.Route) Shine(.4f);
    }

    void Shine(float value)
    {
        var glow=new MaterialPropertyBlock();
        glow.SetFloat("_Glow",value);
        lantern.GetChild(0).GetComponent<Renderer>().SetPropertyBlock(glow);
    }
    void SetLamp()
    {
        bool lit=Charge>0;
        if(lightSource.enabled!=lit) Shine(lit?.72f:.4f);
        lightSource.enabled=lit;
        lightSource.intensity=2.9f+Mathf.Min(1,Charge)*1.3f;
        pickup.enabled=!lit && !Packed;
        lantern.gameObject.SetActive(lit || !Packed);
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
        var p=Local;
        if(world.Route)
        {
            // Light once on approach. Crossing back outside primes the next attempt.
            if(Mathf.Abs(p.z)>6 || Mathf.Abs(p.x)>4 || Mathf.Abs(p.y)>3)
                atMouth=warned=false;
            else if(!atMouth && Mathf.Abs(p.z)<=4.8f && Mathf.Abs(p.x)<2.65f)
            {
                atMouth=true;
                if(Packed && Charge<=0)
                {
                    Charge=8;
                    SetLamp();
                    Hint("Žibintas įsižiebė! Už arkos sek aukso kibirkštimis.",
                        "The lamp is lit! Follow the gold sparks beyond the arch.");
                }
                else if(!Packed && Guarding && !warned)
                {
                    warned=true;
                    Hint("Žibinto ieškok miestelio aikštėje prie šiaurinio tako.",
                        "Find the lantern on the north path in the village square.");
                }
            }
            if(Packed && Guarding && atMouth && Charge<=0 && !warned)
            {
                warned=true;
                Hint("Atsitrauk už olos įėjimo ir prieik iš naujo.","Step back outside the cave and approach again.");
            }
        }
        if(!Guarding && scatter<=0) return;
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
        // Older saves already record the pickup in the encounter ledger.
        Packed=world.Route && (Charge>0 || Story.HasEvent("challenge-10.encountered") || Story.HasEvent("challenge-10.completed"));
        atMouth=warned=false;
        scatter=0;
        swarm.gameObject.SetActive(!Story.HasEvent("challenge-10.completed"));
        foreach(var bat in bats) bat.gameObject.SetActive(Guarding);
        if(Guarding) Fly();
        SetLamp();
    }
}
