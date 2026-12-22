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
            var bird=birds[i]=world.Group("Penguin",center+new Vector3(i-1,.55f,1));
            void Shape(string name,Vector3 at,Vector3 size,Color color) =>world.Detail(bird,name,at,size,color);
            Shape("Coat",Vector3.down*.043f,new Vector3(.69f,.916f,.63f),Dark);
            Shape("Bib",new Vector3(0,-.076f,-.154f),new Vector3(.568f,.75f,.427f),Snow);
            Shape("Head",Vector3.up*.326f,new Vector3(.624f,.614f,.61f),Dark);
            Shape("Collar",Vector3.up*.136f,new Vector3(.645f,.118f,.612f),i==1?Red:new Color(.15f,.52f,.49f));
            Shape("Beak",new Vector3(0,.271f,-.318f),new Vector3(.194f,.106f,.233f),Gold);
            foreach(int side in new[]{-1,1})
            {
                Shape("Cheek",new Vector3(.111f*side,.354f,-.223f),new Vector3(.232f,.268f,.136f),Snow);
                Shape("Eye",new Vector3(.114f*side,.378f,-.281f),new Vector3(.082f,.11f,.058f),Dark);
                Shape("Foot",new Vector3(.151f*side,-.462f,-.08f),new Vector3(.251f,.14f,.33f),Gold);
                world.Detail(bird,"Flipper",new Vector3(.346f*side,-.033f,0),new Vector3(.147f,.55f,.267f),Dark)
                    .localRotation=Quaternion.Euler(0,0,side*27);
            }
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
            delta.y=.54f+.064f*Mathf.Abs(Mathf.Sin(clock*9+i));
            var bird=birds[i];
            var away=Vector3.ProjectOnPlane(bird.position-Player.transform.position,Vector3.up);
            if(away.sqrMagnitude>.04f)
                bird.rotation=Quaternion.RotateTowards(bird.rotation,Quaternion.LookRotation(away),dt*405);
            var fan=Quaternion.Euler(0,(i-1)*61,0)*Vector3.forward*.94f;
            bird.position=Vector3.MoveTowards(bird.position,center+delta+fan,dt*4.6f);
            if(cooldown<=0 && (bird.position-Player.transform.position).sqrMagnitude<1.4f)
            {
                var v=Player.Supplies.Winter.Vitals;
                v.TakeDamage(.035f); cooldown=1.6f;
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
