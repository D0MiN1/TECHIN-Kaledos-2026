using UnityEngine;
using static ChallengeTrail;

public sealed class CaveBats : TrailStop
{
    public override int Number => 10;
    Transform swarm,lantern;
    Light lightSource;
    public float Charge { get; private set; }
    public bool Guarding => swarm.gameObject.activeSelf;
    float clock;
    protected override void Build()
    {
        foreach(int side in new[]{-1,1})
            Part("Basalt",side*3.5f,1.8f,0,3,3.6f,7,Slate,true);
        Part("Cave arch",0,3.45f,0,4,.6f,1.25f,Slate);
        swarm=Part("Swarm",0,1.3f,0,4,2.6f,.15f,Dark,true);
        swarm.GetComponent<Renderer>().enabled=false;
        for(int i=0;i<5;i++)
        {
            var bat=Part("Bat",i*.72f-1.44f,1,0,.24f,.45f,.25f,Dark,false,PrimitiveType.Sphere);
            bat.SetParent(swarm,true);
            foreach(int side in new[]{-1,1})
                Part("Wing",bat.position.x-center.x+side*.22f,1,0,.36f,.15f,.12f,Dark).SetParent(bat,true);
        }
        lantern=Part("Cave lantern",0,.66f,-4,.56f,.92f,.56f,Gold);
        lightSource=lantern.gameObject.AddComponent<Light>();
        lightSource.enabled=false; lightSource.color=Gold; lightSource.range=5; lightSource.intensity=4;
        TrailAction.Attach(lantern,"Paimti žibintą · 8 s","Take lantern · 8 s",()=>{
            Enter(); Charge=8; lightSource.enabled=true; lantern.GetComponent<TrailAction>().enabled=false;
        });
    }
    public override void Tick(float dt)
    {
        if(Charge>0)
        {
            Charge=Mathf.Max(0,Charge-dt);
            lightSource.enabled=Charge>0;
            lantern.GetComponent<TrailAction>().enabled=false;
            lantern.position=Player.transform.position+new Vector3(.35f,1,0);
            if(Charge==0)
            {
                lantern.position=center+new Vector3(0,.66f,-4);
                lantern.GetComponent<TrailAction>().enabled=true;
            }
        }
        if(!Near || !Guarding) return;
        clock+=dt;
        for(int i=0;i<swarm.childCount;i++)
        {
            var bat=swarm.GetChild(i);
            bat.position=center+new Vector3(i*.72f-1.44f,1.3f+.55f*Mathf.Sin(clock*5+i),.3f*Mathf.Sin(clock*4+i));
            for(int j=0;j<2;j++) bat.GetChild(j).localRotation=Quaternion.Euler(0,0,(j==0?1:-1)*40*Mathf.Sin(clock*21+i));
        }
        if(Charge>0 && Mathf.Abs(Local.z)<2.4f) { swarm.gameObject.SetActive(false); Complete(); }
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
    }
}
