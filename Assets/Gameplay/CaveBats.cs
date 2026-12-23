using UnityEngine;
using static ChallengeTrail;

public sealed class CaveBats : TrailStop
{
    public override int Number => 10;
    Transform swarm,lantern;
    Light lightSource;
    public float Charge { get; private set; }
    public bool Guarding => swarm.gameObject.activeSelf;
    float clock, scatter;
    public Transform Lantern=>lantern;
    readonly Transform[] bats=new Transform[5];
    protected override void Build()
    {
        foreach(int side in new[]{-1,1})
            Part("Basalt",side*3.5f,1.8f,0,3,3.6f,7,Slate,true);
        Part("Cave arch",0,3.45f,0,4,.6f,1.25f,Slate);
        swarm=Part("Swarm",0,1.3f,0,4,2.6f,.15f,Dark,true);
        swarm.GetComponent<Renderer>().enabled=false;
        for(int i=0;i<5;i++)
        {
            var bat=bats[i]=Part("Bat",i*.72f-1.44f,1,0,.24f,.45f,.25f,Dark,false,PrimitiveType.Sphere);
            bat.SetParent(swarm,true);
            foreach(int side in new[]{-1,1})
                Part("Wing",bat.position.x-center.x+side*.22f,1,0,.36f,.15f,.12f,Dark).SetParent(bat,true);
        }
        lantern=Part("Cave lantern",0,.66f,-4,.56f,.92f,.56f,Gold);
        // Cage, cap and loop move with the oil lamp, including during a restored run.
        lantern.GetComponent<Renderer>().enabled=false;
        world.Detail(lantern,"Honey glass",Vector3.zero,new Vector3(.6f,.49f,.6f),new Color(1,.83f,.34f),PrimitiveType.Cylinder);
        for(int i=-1;i<=1;i+=2)
        {
            world.Detail(lantern,"Lantern cap",Vector3.up*i*.265f,new Vector3(.77f,.04f,.77f),Slate,PrimitiveType.Cylinder);
            world.Detail(lantern,"Rib",Vector3.right*i*.304f,new Vector3(.074f,.56f,.071f),Slate,PrimitiveType.Cube);
        }
        world.Detail(lantern,"Handle",Vector3.up*.394f,new Vector3(.28f,.22f,.13f),Gold);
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
            :center+new Vector3(0,.66f,-4);
    }
    public override void Tick(float dt)
    {
        if(Charge>0)
        {
            Charge=Mathf.Max(0,Charge-dt);
            SetLamp();
        }
        if(!Near && scatter<=0) return;
        if(!Guarding && scatter<=0) return;
        clock+=dt;
        if(Guarding && Charge>0 && Mathf.Abs(Local.x)<2.65f && Mathf.Abs(Local.z)<2.4f)
        {
            // Release the passage immediately. The visible flock peels out to both sides.
            foreach(var bat in bats) bat.SetParent(swarm.parent,true);
            swarm.gameObject.SetActive(false);
            scatter=.82f;
            Complete();
        }
        scatter=Mathf.Max(0,scatter-dt);
        float flight=Guarding?0:1-scatter/.82f;
        for(int i=0;i<bats.Length;i++)
        {
            var bat=bats[i];
            if(flight>=1) { bat.gameObject.SetActive(false); continue; }
            bat.position=center+new Vector3(i*.72f-1.44f+(i<2?-1:1)*flight*3,
                1.3f+.55f*Mathf.Sin(clock*5+i)+flight*flight*3,.3f*Mathf.Sin(clock*4+i)+flight*2);
            for(int j=0;j<2;j++) bat.GetChild(j).localRotation=Quaternion.Euler(0,0,(j==0?1:-1)*40*Mathf.Sin(clock*21+i));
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
        swarm.gameObject.SetActive(!Story.HasEvent("challenge-10.completed"));
        SetLamp();
    }
}
