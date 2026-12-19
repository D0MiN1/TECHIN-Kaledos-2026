using UnityEngine;
using static ChallengeTrail;

public sealed class EmeraldMist : TrailStop
{
    public override int Number => 9;
    readonly Transform[] clouds=new Transform[11];
    float clock;
    // The moving core and visible clouds share the same centre.
    Vector3 Drift=>world.Route ? Vector3.right*(3.25f*Mathf.Sin(clock*1.12f)) : Vector3.zero;
    protected override void Build()
    {
        for(int i=0;i<clouds.Length;i++)
            clouds[i]=Part("Emerald mist",0,0,0,1.8f,1.25f,1.9f,Color.Lerp(Green,Slate,i*.065f),false,PrimitiveType.Sphere);
        foreach(var cloud in clouds) world.Mist(cloud,Green);
        Pose();
    }
    void Pose()
    {
        for(int i=0;i<clouds.Length;i++)
            clouds[i].position=center+Drift+new Vector3(Mathf.Cos(i*2.4f+clock*.4f)*1.3f,
                .45f+Mathf.Sin(clock+i)*.37f,Mathf.Sin(i*2.4f+clock*.4f)*1.3f);
    }
    public override void Tick(float dt)
    {
        if(!Near) return;
        clock+=dt; Pose();
        var offset=Local-Drift;
        if(offset.x*offset.x+offset.z*offset.z>4.6f) return;
        Enter(); world.Move(world.StartPoint); Complete();
        Hint("Rūkas grąžino į pradžią. Palauk, kol praslinks.","Back at the start. Wait for the fog to pass.");
    }
}
