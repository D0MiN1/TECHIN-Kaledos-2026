using UnityEngine;
using static ChallengeTrail;

public sealed class TwistedSign : TrailStop
{
    public override int Number => 4;
    bool touching;
    public float Remaining { get; private set; }
    protected override void Build()
    {
        var wood=new Color(.27f,.135f,.105f);
        var post=Part("Post",0,1.04f,0,.19f,1.04f,.19f,wood,true,PrimitiveType.Cylinder);
        post.GetComponent<Collider>().isTrigger=true;
        post.gameObject.AddComponent<CameraObstacle>();
        foreach(float height in new[]{.16f,1.26f,1.91f})
            Part("Brass band",0,height,0,.236f,.043f,.236f,Gold,false,PrimitiveType.Cylinder);
        Part("Snow cap",0,2.1f,0,.33f,.21f,.33f,Snow,false,PrimitiveType.Sphere);
        Part("Wrong way",0,1.57f,-.12f,1.57f,.333f,.137f,new Color(.64f,.076f,.098f));
        Part("Snow lip",0,1.75f,-.12f,1.65f,.108f,.21f,Snow,false,PrimitiveType.Sphere);
        Part("Stud",.61f,1.57f,-.202f,.088f,.088f,.04f,Gold,false,PrimitiveType.Sphere);
        foreach(int side in new[]{-1,1})
        {
            Part("Arrowhead",-.78f,1.57f+side*.126f,-.12f,.55f,.15f,.168f,Gold).localRotation=Quaternion.Euler(0,0,side*40);
            for(int j=0;j<3;j++)
                Part("Reversed chevron",.26f-j*.318f,1.57f+side*.049f,-.195f,.19f,.043f,.023f,
                    new Color(.94f,.875f,.56f)).localRotation=Quaternion.Euler(0,0,side*35);
        }
    }
    public override void Tick(float dt)
    {
        bool contact=Local.sqrMagnitude<.48f*.48f;
        if(contact && !touching)
        {
            Enter(); Remaining=4;
            if(world.Hound?.LoseScent(6)==true)
                Hint("Kairė ↔ dešinė · 4 s. Ženklas suklaidino ir šunį!",
                    "Left ↔ right · 4 s. The sign fooled the hound too!");
            else Hint("Kairė ↔ dešinė · 4 s","Left ↔ right · 4 s");
        }
        else if(Remaining>0)
        {
            Remaining=Mathf.Max(0,Remaining-dt);
            if(Remaining==0) Complete();
        }
        touching=contact;
        world.Reversed=Remaining>0;
    }
    public override string Capture() => JsonUtility.ToJson(new State{seconds=Remaining,contact=touching});
    [System.Serializable] class State { public float seconds; public bool contact; }
    public override void Restore(string json)
    {
        var state=JsonUtility.FromJson<State>(json);
        Remaining=state.seconds; touching=state.contact; world.Reversed=Remaining>0;
    }
}
