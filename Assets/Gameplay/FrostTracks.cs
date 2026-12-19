using UnityEngine;
using static ChallengeTrail;

public sealed class FrostTracks : TrailStop
{
    public override int Number => 6;
    readonly Vector3[] steps=new Vector3[11];
    Transform hole;
    float thaw;
    int nextStep;
    protected override void Build()
    {
        Part("Frozen ford",0,.01f,0,10,.02f,10,new Color(.23f,.58f,.81f));
        for(int i=0;i<steps.Length;i++)
        {
            float x=1.35f*Mathf.Sin(i*.55f);
            steps[i]=new Vector3(x,0,i-5);
            Part("Sole",x,.055f,i-5,.92f,.075f,1.42f,Green,false,PrimitiveType.Sphere);
            for(int toe=-1;toe<=1;toe++)
                Part("Toe",x+toe*.3f,.074f,i-4.45f,.22f,.07f,.26f,Green,false,PrimitiveType.Sphere);
        }
        hole=Part("Broken ice",0,.08f,0,2,.1f,2,Dark,false,PrimitiveType.Sphere);
        hole.gameObject.SetActive(false);
    }
    public override string Capture()=>nextStep.ToString();
    public override void Restore(string json)
    {
        int.TryParse(json,out nextStep);
        nextStep=Mathf.Clamp(nextStep,0,steps.Length);
    }
    public bool Safe(Vector3 point)
    {
        point.y=0;
        foreach(var step in steps) if((point-step).sqrMagnitude<.81f) return true;
        return false;
    }
    public override void Tick(float dt)
    {
        if(thaw>0)
        {
            thaw-=dt;
            if(thaw<=0) hole.gameObject.SetActive(false);
        }
        var p=Local;
        if(!Near || p.z< -5.5f) { nextStep=0; return; }
        if(p.z>5)
        {
            if(nextStep==steps.Length) Complete();
            nextStep=0;
            return;
        }
        if(p.z< -5 || p.y>.25f) return;
        if(Safe(p))
        {
            p.y=0;
            if(nextStep<steps.Length && (steps[nextStep]-p).sqrMagnitude<.81f)
            {
                if(nextStep==0) Enter();
                nextStep++;
            }
            return;
        }
        Enter();
        hole.position=center+new Vector3(Local.x,.08f,Local.z);
        hole.gameObject.SetActive(true); thaw=1.6f;
        Player.Supplies.Winter.Vitals.Wetness=1;
        Hint("Ledas lūžo! Sek žaliais pėdsakais.","The ice broke! Follow the green tracks.");
        world.Move(center+Vector3.back*5.8f);
        nextStep=0;
    }
}
