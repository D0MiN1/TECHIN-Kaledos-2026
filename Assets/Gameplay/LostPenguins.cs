using UnityEngine;
using static ChallengeTrail;

public sealed class LostPenguins : TrailStop
{
    public override int Number => 13;
    readonly Transform[] birds=new Transform[3];
    float clock,cooldown;
    bool met, guiding;
    public int Points { get; private set; }
    public bool Paid => Story.HasEvent("challenge-13.completed");
    protected override void Build()
    {
        for(int i=0;i<3;i++)
        {
            var bird=birds[i]=Part("Penguin",i-1,.55f,1,.75f,1.15f,.7f,Dark,false,PrimitiveType.Sphere);
            Part("Bib",i-1,.46f,.74f,.51f,.72f,.28f,Snow,false,PrimitiveType.Sphere).SetParent(bird,true);
            Part("Beak",i-1,.85f,.63f,.19f,.12f,.25f,Gold).SetParent(bird,true);
            TrailAction.Attach(bird,"Padovanoti taškų","Gift points",Give);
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
        int cost=Mathf.Max(1,Points/3);
        Points-=cost; Complete();
        Hint($"Pingvinai gavo dovaną · −{cost}",$"Penguins received a gift · −{cost}");
        Retire();
    }
    void Retire()
    {
        for(int i=0;i<3;i++)
        {
            birds[i].position=center+new Vector3(4,.55f,i-1);
            birds[i].GetComponent<TrailAction>().enabled=false;
        }
    }
    public override void Tick(float dt)
    {
        if(Paid)
        {
            if(world.Route && !guiding && Story.HasEvent("echo.lake"))
            {
                guiding=true;
                if(Near && !Story.HasShard("hoarfrost"))
                    Hint("Pingvinai rodo kelią į salą.","Follow the penguins to the island.");
            }
            if(guiding)
                for(int i=0;i<birds.Length;i++)
                {
                    var aim=center+new Vector3(-1-i,.55f,-2-2.1f*i);
                    birds[i].position=Vector3.MoveTowards(birds[i].position,aim,dt*2.7f);
                }
            return;
        }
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
            delta.y=.55f+.1f*Mathf.Sin(clock*9+i);
            var bird=birds[i];
            bird.position=Vector3.MoveTowards(bird.position,center+delta+Vector3.right*(i-1)*.52f,dt*4.6f);
            if(cooldown<=0 && (bird.position-Player.transform.position).sqrMagnitude<1.4f)
            {
                var v=Player.Supplies.Winter.Vitals;
                v.Health=Mathf.Max(0,v.Health-.035f); cooldown=1.6f;
            }
        }
    }
    public override void Draw()
    {
        if(Near && !Paid) WinterUI.Badge(new Rect(16,world.Route?150:54,270,30),Player.T("Kelionės taškai · ","Journey points · ")+Points);
    }
    public override string Capture() => Points.ToString();
    public override void Restore(string json) { Points=int.Parse(json); if(Paid) Retire(); }
}
