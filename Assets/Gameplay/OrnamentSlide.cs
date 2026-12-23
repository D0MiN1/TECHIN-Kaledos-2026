using UnityEngine;
using static ChallengeTrail;

// The summit road climbs five metres in twelve. Integrate along its surface in
// short steps so a slow frame can't tunnel through a rock or the traveller.
public sealed class OrnamentSlide : TrailStop
{
    public override int Number=>17;
    protected override Vector3 Location=>new(0,8.5f,150);
    const float Radius=.76f;
    static readonly Vector2[] Rocks={new(-1.72f,152),new(1.72f,148)};
    readonly Transform[] balls=new Transform[3],flurry=new Transform[12],chips=new Transform[9];
    readonly Vector2[] velocity=new Vector2[3];
    readonly float[] wait=new float[3];
    readonly Transform[] glints=new Transform[3];
    bool running;
    float burst=-1;
    Vector3 impact;
    public int Deflections {get; private set;}
    public bool Shattered=>burst>=0;
    static float Height(float z)=>6+Mathf.Clamp01((z-144)/12)*5;
    protected override void Build()
    {
        foreach(var p in Rocks)
        {
            var rock=world.Box("Avalanche bollard",new Vector3(p.x,Height(p.y),p.y),
                new Vector3(1.36f,2.1f,1.36f),Slate,true,PrimitiveType.Sphere);
            world.Detail(rock,"Snow cap",new Vector3(0,.32f,0),new Vector3(.84f,.43f,.84f),Snow);
        }
        for(int i=0;i<balls.Length;i++)
        {
            glints[i]=Part("Sliding glint",0,0,0,.32f,.048f,1.3f,Gold,false,PrimitiveType.Sphere);
            glints[i].gameObject.SetActive(false);
            var ball=balls[i]=world.Group("Solstice bauble",center);
            world.Detail(ball,"Lacquer",Vector3.zero,Vector3.one*Radius*2,i==1?new Color(.02f,.56f,.59f):Red);
            world.Detail(ball,"Gilt equator",Vector3.zero,new Vector3(1.56f,.18f,1.56f),Gold);
            for(int j=0;j<8;j++)
            {
                var rotation=Quaternion.Euler(0,45*j,0);
                var gem=world.Detail(ball,"Porcelain",rotation*Vector3.forward*.756f,
                    new Vector3(.22f,.22f,.044f),Snow,PrimitiveType.Cube);
                gem.localRotation=rotation*Quaternion.Euler(0,0,45);
            }
            world.Detail(ball,"Cap",Vector3.up*.773f,new Vector3(.34f,.09f,.34f),Gold,PrimitiveType.Cylinder);
            ball.gameObject.SetActive(false);
        }
        for(int i=0;i<flurry.Length;i++)
        {
            flurry[i]=Part("Powder",0,0,0,.62f,.47f,.67f,Snow,false,PrimitiveType.Sphere);
            flurry[i].gameObject.SetActive(false);
        }
        for(int i=0;i<chips.Length;i++)
        {
            chips[i]=Part("Broken ornament",0,0,0,.17f,.22f,.09f,i%2==0?Red:Gold);
            chips[i].gameObject.SetActive(false);
        }
    }

    void Clear()
    {
        running=false;
        foreach(var b in balls) b.gameObject.SetActive(false);
        foreach(var puff in flurry) puff.gameObject.SetActive(false);
        foreach(var light in glints) light.gameObject.SetActive(false);
    }

    System.Collections.IEnumerator Shatter()
    {
        while(burst<.68f)
        {
            float dt=Time.unscaledDeltaTime;
            burst+=dt;
            for(int j=0;j<chips.Length;j++)
            {
                var piece=chips[j];
                piece.gameObject.SetActive(burst<.68f);
                piece.position=impact+new Vector3(Mathf.Cos(2.4f*j)*3,2+j%3-7*burst,Mathf.Sin(2.4f*j)*3)*burst;
                piece.Rotate(270*dt,110*dt,0);
            }
            yield return null;
        }
        burst=-1;
    }

    public override void Tick(float dt)
    {
        if(burst>=0 || Player.BlocksMovement) return;
        if(Story.HasEvent("challenge-17.completed")) return;
        if(running && Local.z>=6 && Mathf.Abs(Local.x)<6)
        {
            Clear(); Complete(); return;
        }
        if(Mathf.Abs(Local.x)>6 || Local.z< -9 || Local.z>=6)
        {
            if(running) Clear();
            return;
        }
        if(!running)
        {
            running=true;
            Enter();
            Hint("Lavina! Saugokis atšokančių žaisliukų.","Avalanche! Dodge the bouncing ornaments.");
            for(int i=0;i<3;i++) wait[i]=i*.94f;
        }
        while(dt>0 && running)
        {
            float step=Mathf.Min(dt,.025f);
            for(int i=0;i<3 && running;i++) Roll(i,step);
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
        var p=new Vector2(b.position.x,b.position.z)+v*dt;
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
        b.Rotate(new Vector3(v.y,0,-v.x).normalized,v.magnitude*dt* Mathf.Rad2Deg/Radius,Space.World);
        for(int j=0;j<4;j++)
        {
            var puff=flurry[4*i+j];
            puff.gameObject.SetActive(p.y>141);
            puff.position=b.position+new Vector3((j-1.5f)*.38f,-.57f+.13f*Mathf.Sin(5*p.y+j),.27f+j*.14f);
        }
        if(p.y<141) { b.gameObject.SetActive(false); glints[i].gameObject.SetActive(false); wait[i]=.6f; return; }
        var ahead=p+v*.29f;
        glints[i].gameObject.SetActive(ahead.y>144 && Mathf.Abs(ahead.x)<4.2f);
        glints[i].position=new Vector3(ahead.x,Height(ahead.y)+.08f,ahead.y);
        glints[i].rotation=Quaternion.Euler(-22.62f,0,0)*Quaternion.Euler(0,Mathf.Atan2(v.x,v.y)*Mathf.Rad2Deg,0);
        var delta=Player.transform.position-b.position;
        delta.y=Mathf.Clamp(-delta.y,.33f,1.45f)+delta.y;
        if(delta.sqrMagnitude>1.08f*1.08f) return;
        impact=b.position; burst=0;
        Clear();
        world.StartCoroutine(Shatter());
        // One life is the current run. Health reaching zero uses the normal death flow.
        Player.Supplies.Winter.Vitals.TakeDamage(1);
        Story.CheckEnd();
    }
}
