using UnityEngine;
using static ChallengeTrail;

// The summit road climbs five metres in twelve. Integrate along its surface in
// short steps so a slow frame can't tunnel through a rock or the traveller.
public sealed class OrnamentSlide : TrailStop
{
    public override int Number=>17;
    protected override Vector3 Location=>new(0,8.5f,150);
    const float Radius=.76f,Runout=141,BurstTime=.6f;
    static readonly Vector2[] Rocks={new(-1.72f,152),new(1.72f,148)};
    readonly Transform[] balls=new Transform[3],flurry=new Transform[12];
    readonly Transform[,] chips=new Transform[3,9];
    readonly Vector2[] velocity=new Vector2[3];
    readonly float[] wait=new float[3],burst=new float[3];
    readonly Transform[] glints=new Transform[3];
    bool spawning,moving;
    public int Deflections {get; private set;}
    public bool Shattered {get; private set;}
    static float Height(float z)=>6+Mathf.Clamp01((z-144)/12)*5;
    protected override void Build()
    {
        foreach(var p in Rocks)
        {
            var rock=world.Figure(null,"Avalanche outcrop",new Vector3(p.x,Height(p.y),p.y));
            rock.name="Avalanche bollard";
            rock.localScale=new Vector3(1.36f,2.1f,1.36f);
            var solid=rock.gameObject.AddComponent<SphereCollider>();
            solid.center=Vector3.zero;
            solid.radius=.5f;
        }
        for(int i=0;i<balls.Length;i++)
        {
            glints[i]=world.Figure(null,"Slide chevron",center);
            glints[i].gameObject.SetActive(false);
            var ball=balls[i]=world.Group("Solstice bauble",center);
            world.Figure(ball,i==1?"Juniper":"Carmine");
            var lace=world.Figure(ball,"Solstice filigree");
            lace.localRotation=Quaternion.Euler(0,i*17,0);
            ball.gameObject.SetActive(false);
            for(int j=0;j<chips.GetLength(1);j++)
            {
                var piece=chips[i,j]=world.Figure(null,"Enamel chip",center);
                Tint(piece,j%2==1?Gold:i==1?new Color(.06f,.54f,.52f):Red);
                piece.gameObject.SetActive(false);
            }
        }
        for(int i=0;i<flurry.Length;i++)
        {
            flurry[i]=world.Figure(null,"Snow plume",center);
            flurry[i].gameObject.SetActive(false);
        }
    }

    // Keep each burst at its own impact point, even when two ornaments arrive together.
    void Scatter(int i,float dt)
    {
        burst[i]=Mathf.Max(0,burst[i]-dt);
        float t=BurstTime-burst[i];
        var impact=balls[i].position;
        for(int j=0;j<chips.GetLength(1);j++)
        {
            var piece=chips[i,j];
            piece.gameObject.SetActive(burst[i]>0);
            piece.position=impact+new Vector3(Mathf.Cos(2.4f*j)*3,2+j%3-8*t,Mathf.Sin(2.4f*j)*3)*t;
            piece.localScale=Vector3.one*(.77f+.31f*Mathf.Sin(j*3.2f))*Mathf.SmoothStep(0,1,burst[i]/.22f);
            piece.Rotate(270*dt,110*dt,0);
        }
    }

    System.Collections.IEnumerator ShatterOnHit(int i)
    {
        // The defeat screen stops gameplay time. Only the lethal impact keeps animating.
        while(burst[i]>0)
        {
            Scatter(i,Time.unscaledDeltaTime);
            yield return null;
        }
        Shattered=false;
    }

    public override void Tick(float dt)
    {
        if(Shattered || Player.BlocksMovement) return;
        var local=Local;
        if(spawning && local.z>=6 && Mathf.Abs(local.x)<6) Complete();
        bool inside=Mathf.Abs(local.x)<=6 && Player.transform.position.z>=Runout && local.z<6 &&
            !Story.HasEvent("challenge-17.completed");
        if(inside && !spawning)
        {
            Enter();
            if(!moving) Hint("Lavina! Saugokis atšokančių žaisliukų.","Avalanche! Dodge the bouncing ornaments.");
            for(int i=0;i<balls.Length;i++)
                if(!balls[i].gameObject.activeSelf) wait[i]=i*.94f;
        }
        // Leaving the road shuts off the source, not the ornaments already on the slope.
        spawning=inside;
        while(dt>0 && (spawning || moving) && !Shattered)
        {
            float step=Mathf.Min(dt,.025f);
            moving=false;
            for(int i=0;i<balls.Length && !Shattered;i++)
            {
                if(burst[i]>0) Scatter(i,step);
                else if(spawning || balls[i].gameObject.activeSelf) Roll(i,step);
                moving|=balls[i].gameObject.activeSelf || burst[i]>0;
            }
            dt-=step;
        }
    }

    void Roll(int i,float dt)
    {
        var b=balls[i];
        if(!b.gameObject.activeSelf)
        {
            wait[i]-=dt;
            // Give a climber who has already passed the last outcrop room to crest the ridge.
            if(wait[i]>0 || Player.transform.position.z>153.6f) return;
            b.position=new Vector3(i==0?-.63f:i==1?.69f:0,11+Radius,156);
            b.gameObject.SetActive(true);
            velocity[i]=new Vector2(0,-5.7f);
        }
        var v=velocity[i];
        // Loose powder slows both travel and rotation on the flat below the slope.
        float travel=dt*Mathf.Lerp(.48f,1,Mathf.InverseLerp(Runout,144,b.position.z));
        var p=new Vector2(b.position.x,b.position.z)+v*travel;
        foreach(var r in Rocks)
        {
            Vector2 n=p-r;
            if(n.sqrMagnitude>=1.44f*1.44f || Vector2.Dot(n,v)>=0) continue;
            v=Vector2.Reflect(v,n.normalized);
            v.y=Mathf.Min(-2.2f,v.y);
            Deflections++;
        }
        if(Mathf.Abs(p.x)>4 && p.x*v.x>0) v.x*=-.8f;
        v.y=Mathf.MoveTowards(v.y,-6.8f,2*dt);
        velocity[i]=v;
        b.position=new Vector3(p.x,Height(p.y)+Radius,p.y);
        b.Rotate(new Vector3(v.y,0,-v.x).normalized,v.magnitude*travel*Mathf.Rad2Deg/Radius,Space.World);
        for(int j=0;j<4;j++)
        {
            var puff=flurry[4*i+j];
            puff.gameObject.SetActive(p.y>Runout);
            float u=Mathf.Repeat(p.y*.77f+j*.251f,1);
            float lift=Mathf.Sin(Mathf.PI*u);
            float side=(j%2==0?1:-1)*(.26f+.31f*u);
            puff.position=b.position+new Vector3(side-v.x*.091f*u,-.59f+.24f*lift,.27f+.64f*u);
            puff.localScale=new Vector3(.82f,.62f,.98f)*(.23f+.86f*lift);
            puff.rotation=Quaternion.Euler(18+u*90,j*73,12*side);
        }
        if(p.y<=Runout)
        {
            b.gameObject.SetActive(false);
            glints[i].gameObject.SetActive(false);
            wait[i]=0;
            burst[i]=BurstTime;
            Scatter(i,0);
            return;
        }
        var ahead=p+v*.29f;
        glints[i].gameObject.SetActive(ahead.y>144 && Mathf.Abs(ahead.x)<4.2f);
        glints[i].position=new Vector3(ahead.x,Height(ahead.y)+.08f,ahead.y);
        glints[i].rotation=Quaternion.Euler(-22.62f,0,0)*Quaternion.Euler(0,Mathf.Atan2(v.x,v.y)*Mathf.Rad2Deg,0);
        if(!spawning) return;
        var delta=Player.transform.position-b.position;
        delta.y=Mathf.Clamp(-delta.y,.33f,1.45f)+delta.y;
        if(delta.sqrMagnitude>1.08f*1.08f) return;
        Shattered=true;
        spawning=moving=false;
        foreach(var ball in balls) ball.gameObject.SetActive(false);
        foreach(var puff in flurry) puff.gameObject.SetActive(false);
        foreach(var light in glints) light.gameObject.SetActive(false);
        foreach(var chip in chips) chip.gameObject.SetActive(false);
        burst[i]=BurstTime;
        world.StartCoroutine(ShatterOnHit(i));
        // One life is the current run. Health reaching zero uses the normal death flow.
        Player.Supplies.Winter.Vitals.TakeDamage(1, DamageSource.RollingOrnament);
        Story.CheckEnd();
    }
}
