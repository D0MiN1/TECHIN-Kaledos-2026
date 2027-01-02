using UnityEngine;
using static ChallengeTrail;

public sealed class LostPenguins : TrailStop
{
    public override int Number => 13;
    readonly Transform[] birds=new Transform[3];
    readonly Transform[] coats=new Transform[3], fins=new Transform[6];
    float clock,cooldown;
    bool met, guiding;
    Transform parcel;
    int leg;
    public int Points { get; private set; }
    int Cost=>Mathf.Max(1,Points/3);
    public bool Paid => Story.HasEvent("challenge-13.completed");
    protected override void Build()
    {
        for(int i=0;i<3;i++)
        {
            var bird=birds[i]=world.Group("Penguin",center+new Vector3(i-1,.633f,1));
            coats[i]=world.Figure(bird,"Skater "+i);
            world.Figure(bird,"Skating blades");
            for(int j=0;j<2;j++)
                fins[2*i+j]=world.Figure(coats[i],"Flipper",new Vector3((2*j-1)*.295f,.087f,0));
            Waddle(i,false);
            TrailAction.Attach(bird,"Pasidalyti dovana","Share a gift",Give);
            if(i!=1) continue;
            parcel=world.Figure(bird,"Ribbon parcel",new Vector3(0,-.076f,-.45f));
            parcel.gameObject.SetActive(false);
        }
    }
    public void Give()
    {
        if(Paid || !Near) return;
        if(Points<2)
        {
            Hint("Pirma suskambink varpu arba surink šukių.","Ring a bell or collect shards to earn points.");
            return;
        }
        int cost=Cost;
        Points-=cost; Complete();
        Hint($"Pingvinai gavo dovaną · −{cost}",$"Penguins received a gift · −{cost}");
        Retire();
    }
    void Retire()
    {
        parcel.gameObject.SetActive(true);
        foreach(var bird in birds) bird.GetComponent<TrailAction>().enabled=false;
    }

    void Waddle(int i,bool moving)
    {
        float phase=clock*(moving?8:2.5f)+i;
        float rock=Mathf.Sin(phase)*(moving?9:2);
        // Keep the steel blades level while the body leans into the glide.
        float lean=moving?Mathf.Sin(phase):0;
        coats[i].localPosition=new Vector3(.062f*lean,.015f*Mathf.Abs(lean),0);
        coats[i].localRotation=Quaternion.Euler(moving?-7:0,0,rock);
        if(i==1 && Paid && parcel)
        {
            parcel.localPosition=new Vector3(lean*.054f,-.076f+.038f*Mathf.Sin(phase),-.45f);
            parcel.localRotation=Quaternion.Euler(0,7*Mathf.Sin(phase*.6f),rock*.7f);
        }
        for(int j=0;j<2;j++)
            fins[2*i+j].localRotation=Quaternion.Euler(-14+rock*(2*j-1)*3,0,
                (2*j-1)*(moving?48+21*Mathf.Cos(phase*2):21+6*Mathf.Cos(phase)));
    }

    void Guide(float dt)
    {
        if(!world.Route || (Player.transform.position-center).sqrMagnitude>24*24) return;
        bool found=Story.HasShard("hoarfrost");
        if(!guiding && Story.HasEvent("echo.lake"))
        {
            guiding=true;
            if(Near && !found) Hint("Žiūrėk, kur suka pingvinai.","See where the penguins are going.");
        }
        // Make room by the bell. Once it rings, wait at each turn for the traveller.
        var bell=world.Route.bells[1].position;
        var turn=center+new Vector3(-1.3f,0,-3.35f);
        if(guiding && (found || (leg==0 && (Player.transform.position-turn).sqrMagnitude<4.7f*4.7f)))
            leg=1;
        var goal=!guiding?bell+new Vector3(-2,0,-1.25f):leg==0?turn:center+new Vector3(-4.15f,0,-7.6f);
        // The return gift is a one-off escort reward, even if the player saves at the island.
        if(found && !Story.HasEvent("flock.thanks") &&
           (birds[1].position-goal).sqrMagnitude<2.25f && (Player.transform.position-goal).sqrMagnitude<16)
        {
            Story.Record("flock.thanks");
            Player.Supplies.Winter.Vitals.Heal(.18f);
            Hint("Pingvinai pasidalijo vaistais · +18 % sveikatos","The flock shared a remedy · +18% health");
        }
        clock+=dt;
        for(int i=0;i<birds.Length;i++)
        {
            var bird=birds[i];
            var dest=goal+new Vector3((i-1)*1.02f,.633f,i==1?-.3f:.16f);
            var toward=dest-bird.position;
            bool waiting=guiding && !found && (bird.position-Player.transform.position).sqrMagnitude>6.5f*6.5f;
            bool moving=!waiting && toward.sqrMagnitude>.018f;
            var gaze=moving?toward:(guiding?Player.transform.position:bell)-bird.position;
            gaze.y=0;
            if(gaze.sqrMagnitude>.001f)
                bird.rotation=Quaternion.RotateTowards(bird.rotation,Quaternion.LookRotation(-gaze),dt*360);
            Waddle(i,moving);
            if(moving) dest.y+=.083f*Mathf.Abs(Mathf.Sin(clock*8+i));
            else dest=new Vector3(bird.position.x,.633f,bird.position.z);
            bird.position=Vector3.MoveTowards(bird.position,dest,dt*2.7f);
        }
    }

    public override void Tick(float dt)
    {
        if(Paid) { Guide(dt); return; }
        if(!Near) return;
        if(!met || Points<2)
        {
            Enter();
            Points=Story.Count+(world.Route?world.Route.Voices*2:0);
            for(int i=3;i<13;i++) if(Story.HasEvent($"challenge-{i:00}.completed")) Points++;
            if(!met) Hint("Pingvinai liko be dovanų! Pasidalink taškais.","The penguins got no gifts! Share your points.");
            met=true;
        }
        clock+=dt; cooldown-=dt;
        for(int i=0;i<3;i++)
        {
            var delta=Local;
            delta.y=.633f+.018f*Mathf.Abs(Mathf.Sin(clock*9+i));
            var bird=birds[i];
            Waddle(i,true);
            if(Mathf.FloorToInt((clock-dt)*3+i*.33f)!=Mathf.FloorToInt(clock*3+i*.33f))
                Player.Supplies.Winter.BlowPowder(bird.position-Vector3.up*.51f);
            var away=Vector3.ProjectOnPlane(bird.position-Player.transform.position,Vector3.up);
            if(away.sqrMagnitude>.04f)
                bird.rotation=Quaternion.RotateTowards(bird.rotation,Quaternion.LookRotation(away),dt*405);
            var fan=Quaternion.Euler(0,(i-1)*61,0)*Vector3.forward*.94f;
            bird.position=Vector3.MoveTowards(bird.position,center+delta+fan,dt*4.6f);
            if(cooldown<=0 && (bird.position-Player.transform.position).sqrMagnitude<1.4f)
            {
                var v=Player.Supplies.Winter.Vitals;
                v.TakeDamage(.035f, DamageSource.Penguin); cooldown=1.6f;
            }
        }
    }
    public override void Draw()
    {
        if(Near && !Paid) WinterUI.Badge(new Rect(16,world.Route?150:54,270,30),Player.T($"Taškai {Points}  ·  Dovana {Cost}",$"Points {Points}  ·  Gift {Cost}"));
    }
    public override string Capture() => Points.ToString();
    public override void Restore(string json) { Points=int.Parse(json); if(Paid) Retire(); }
}
