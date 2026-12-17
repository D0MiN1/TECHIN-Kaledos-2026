using UnityEngine;
using static ChallengeTrail;

public sealed class LostPenguins : TrailStop
{
    public override int Number => 13;
    readonly Transform[] birds=new Transform[3];
    float clock,cooldown;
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
        if(Paid || Points<2 || !Near) return;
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
        if(!Near || Paid) return;
        if(Points==0)
        {
            Enter();
            Points=Story.Count;
            for(int i=3;i<13;i++) if(Story.HasEvent($"challenge-{i:00}.completed")) Points++;
            Hint("Pingvinai liko be dovanų! Pasidalink taškais.","The penguins got no gifts! Share your points.");
        }
        clock+=dt; cooldown-=dt;
        for(int i=0;i<3;i++)
        {
            var delta=Local;
            delta.y=.55f+.1f*Mathf.Sin(clock*9+i);
            var bird=birds[i];
            bird.position=Vector3.MoveTowards(bird.position,center+delta+Vector3.right*(i-1)*.52f,dt*3.8f);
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
