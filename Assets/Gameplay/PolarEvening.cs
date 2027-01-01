using UnityEngine;
using UnityEngine.Rendering;

// Batches halos and airborne sparks without creating a light or object per particle.
public sealed class PolarEvening : MonoBehaviour
{
    const int Max=256;
    readonly Vector3[] vertices=new Vector3[Max*4];
    readonly Vector2[] corners=new Vector2[Max*4], data=new Vector2[Max*4];
    readonly Color[] tints=new Color[Max*4];
    readonly int[] indices=new int[Max*6];
    Mesh mesh,sole;
    Material additive,track;
    Light[] lights;
    readonly System.Collections.Generic.List<(Transform flame, Light light, float power)> fires=new();
    readonly (Vector3 point,float time,float speed)[] powder=new (Vector3,float,float)[4];
    int puff;
    float rewardAge=2;
    Vector3 rewardOrigin;
    StoryCampaign campaign;
    WorldRoute route;
    MarketAdventure player;
    CharacterController body;
    WinterSound sound;
    ExplorerController actor;
    static readonly int run=Animator.StringToHash("Locomotion"), crouch=Animator.StringToHash("Crouched");
    int lastContact=-1;
    int count,footprintIndex;
    readonly Matrix4x4[] prints=new Matrix4x4[36];
    readonly float[] ages=new float[36];
    Vector3 previous;
    static readonly int Paws=Shader.PropertyToID("_HoundFoot");
    static readonly int Foot=Shader.PropertyToID("_TravellerFoot");
    static readonly int Ink=Shader.PropertyToID("_NightInk"), Wave=Shader.PropertyToID("_ChimeWave");
    public void Initialize(WorldRoute owner)
    {
        route=owner;
        player=GetComponent<MarketAdventure>();
        body=GetComponent<CharacterController>();
        lights=FindObjectsByType<Light>(FindObjectsInactive.Include);
        foreach(var light in lights)
            if(light.name=="Firelight" && light.transform.parent && light.transform.parent.name=="Embers")
                fires.Add((light.transform.parent,light,light.intensity));
        campaign=GetComponent<StoryCampaign>();
        campaign.StoryEvent+=Celebrate;
        additive=new Material(Resources.Load<Shader>("EchoLight"));
        mesh=new Mesh{name="Polar lights"};
        mesh.MarkDynamic();
        for(int i=0;i<Max;i++)
        {
            int v=i*4,t=i*6;
            corners[v]=new(-1,-1); corners[v+1]=new(1,-1); corners[v+2]=new(1,1); corners[v+3]=new(-1,1);
            indices[t]=v; indices[t+1]=v+1; indices[t+2]=v+2;
            indices[t+3]=v; indices[t+4]=v+2; indices[t+5]=v+3;
        }
        mesh.vertices=vertices; mesh.uv=corners;
        sole=new Mesh{name="Boot sole"};
        // Rounded toe, narrow waist and a separate heel.
        var points=new[]{new Vector3(-.072f,0,-.013f),new Vector3(-.092f,0,.082f),
            new Vector3(-.069f,0,.141f),new Vector3(-.03f,0,.162f),new Vector3(.045f,0,.154f),
            new Vector3(.081f,0,.116f),new Vector3(.084f,0,.034f),new Vector3(.062f,0,-.012f),
            new Vector3(-.064f,0,-.047f),new Vector3(.065f,0,-.046f),new Vector3(.061f,0,-.119f),
            new Vector3(.031f,0,-.14f),new Vector3(-.036f,0,-.14f),new Vector3(-.063f,0,-.122f)};
        int[] triangles={0,1,2,0,2,3,0,3,4,0,4,5,0,5,6,0,6,7,8,9,10,8,10,11,8,11,12,8,12,13};
        sole.vertices=points; sole.triangles=triangles; sole.RecalculateNormals();
        track=new Material(owner.paint); track.SetColor("_BaseColor",new Color(.59f,.69f,.86f));
        previous=transform.position;
        actor=GetComponent<ExplorerController>();
        sound=GetComponent<WinterSound>();
    }
    void Spark(Vector3 p,float radius,Color tint,float star=0)
    {
        if(count>=Max) return;
        for(int j=0;j<4;j++)
        {
            int index=count*4+j;
            vertices[index]=p; data[index]=new Vector2(radius,p.x+p.z);
            tint.a=star; tints[index]=tint;
        }
        count++;
    }
    void Celebrate(string id)
    {
        if(!campaign.HasShard(id)) return;
        rewardOrigin=transform.position+Vector3.up*.96f;
        rewardAge=0;
    }

    // Reuse the halo batch for short-lived accents, without spawning emitters per step or pickup.
    void Flourishes(Vector3 pos,float t)
    {
        var settings=GameOptions.Current;
        float density=settings.toonAccents?settings.particles:0;
        foreach(var fire in fires)
        {
            if(!fire.light || !fire.light.isActiveAndEnabled) continue;
            var basePoint=fire.flame.position;
            if((pos-basePoint).sqrMagnitude>900) continue;
            float phase=t*6.4f+basePoint.x;
            float wave=.12f*Mathf.Sin(phase)+.084f*Mathf.Sin(phase*1.73f);
            fire.flame.localScale=new Vector3(1-wave*.36f,1+wave,1-wave*.36f);
            fire.flame.localRotation=Quaternion.Euler(0,phase*5,Mathf.Sin(phase*.79f)*5);
            fire.light.intensity=fire.power*(1+wave*.52f);
            for(int j=0;j<Mathf.Min(10,density*8);j++)
            {
                float u=Mathf.Repeat(t*(.53f+.02f*j)+j*.391f,1);
                var p=basePoint+new Vector3(.144f*Mathf.Sin(phase*.41f+j)+u*u*.284f,.3f+1.53f*u,.18f*Mathf.Cos(j*4+u*5));
                Spark(p,.058f+.066f*(1-u),new Color(1,.372f,.046f)*(1-u),.14f);
            }
        }
        if(rewardAge<1)
        {
            rewardAge=Mathf.Min(1,rewardAge+Time.deltaTime*1.19f);
            float r=Mathf.Sin(Mathf.PI*rewardAge);
            for(int j=0;j<Mathf.Min(21,density*16);j++)
            {
                float angle=j*2.4f+rewardAge*1.7f;
                var dir=new Vector3(Mathf.Sin(angle),0,Mathf.Cos(angle));
                var p=rewardOrigin+dir*(r*(.57f+.31f*Mathf.Sin(j*7)))+Vector3.up*(rewardAge*(1.9f+.39f*Mathf.Cos(j)));
                Spark(p,.12f+.145f*r,(j%2==0?new Color(.98f,.54f,.1f):new Color(.31f,.89f,1))*r,.78f);
            }
        }
        foreach(var step in powder)
        {
            if(step.speed<=0) continue;
            float age=(t-step.time)*2.93f;
            if(age>=1) continue;
            for(int j=0;j<Mathf.Min(6,density*4);j++)
            {
                var dir=new Vector3(Mathf.Cos(2.4f*j),0,Mathf.Sin(2.4f*j));
                var p=step.point+dir*((.081f+.249f*age)*step.speed)
                    +Vector3.up*(.026f+age*(1-age)*(.49f+.052f*j)*step.speed);
                Spark(p,.074f+.05f*age,new Color(.48f,.69f,.94f)*((1-age)*step.speed));
            }
        }
    }

    void Steps(Vector3 pos,bool moving)
    {
        var step=pos-previous;
        previous=pos;
        if(moving && body.isGrounded && step.sqrMagnitude<2 && step.sqrMagnitude>.000001f)
        {
            // The authored locomotion loop plants one foot every half-cycle.
            var pose=actor.animator.GetCurrentAnimatorStateInfo(0);
            if(pose.shortNameHash==run || pose.shortNameHash==crouch)
            {
                int contact=Mathf.FloorToInt(pose.normalizedTime*2);
                bool left=(contact&1)!=0;
                bool plant=lastContact!=contact;
                lastContact=contact;
                var point=pos+transform.right*(left?-.113f:.113f);
                if(plant && Physics.Raycast(point+Vector3.up*.27f,Vector3.down,out var hit,.8f,~0,QueryTriggerInteraction.Ignore))
                {
                    var ground=WinterFoley.Underfoot(pos,player.Supplies.Winter.Inside);
                    bool sock=left && player.Story.Trail.Hound.Missing;
                    if(hit.transform.name=="Shelf" && ground==Tread.Snow)
                    {
                        powder[puff]=(hit.point,Time.time,Mathf.Clamp01(actor.Speed/6));
                        puff=(puff+1)%powder.Length;
                        prints[footprintIndex]=Matrix4x4.TRS(hit.point+hit.normal*.042f,
                            Quaternion.FromToRotation(Vector3.up,hit.normal)*transform.rotation*
                                Quaternion.Euler(0,left?-6:6,0),sock?Vector3.one*.81f:Vector3.one);
                        ages[footprintIndex]=9; footprintIndex=(footprintIndex+1)%prints.Length;
                    }
                    sound.Step(ground,left,actor.Speed,actor.IsCrouched,sock);
                }
            }
        }
        for(int i=0;i<ages.Length;i++)
        {
            if(ages[i]<=0) continue;
            if(moving) ages[i]-=Time.deltaTime;
            Graphics.DrawMesh(sole,prints[i],track,0,null,0,null,ShadowCastingMode.Off,false);
        }
    }
    void LateUpdate()
    {
        if(!route || !player || !player.Story) return;
        var pos=transform.position;
        float t=Time.time;
        int area=WorldRoute.Region(pos);
        float night=1-Mathf.Clamp01(player.Supplies.Winter.Vitals.MinutesLeft/240);
        if(player.Story.State==JourneyState.NewGame) night=.92f;
        var ink=Color.Lerp(new Color(.78f,.89f,1.06f),new Color(.26f,.44f,.8f),night);
        if(area==6) ink=new Color(.32f,.74f,.79f);
        Shader.SetGlobalColor(Ink,ink);
        Shader.SetGlobalVector(Foot, new Vector4(pos.x,pos.y,pos.z,
            player.Story.State!=JourneyState.NewGame && body.isGrounded ? 1 : 0));
        var dog=player.Story.Trail.Hound?.Dog;
        if(dog && dog.gameObject.activeInHierarchy)
        {
            var ground=dog.position;
            Shader.SetGlobalVector(Paws,new Vector4(ground.x,ground.y,ground.z,1));
        }
        else Shader.SetGlobalVector(Paws,Vector4.zero);
        Steps(pos,!player.BlocksMovement);
        count=0;
        Flourishes(pos,t);
        foreach(var light in lights)
        {
            if(!light || !light.isActiveAndEnabled || light.type!=LightType.Point ||
                (light.transform.position-pos).sqrMagnitude>900) continue;
            var p=light.transform.position;
            float power=Mathf.Clamp01(light.intensity*.25f);
            Spark(p,1.4f,light.color.linear*(.21f*power));
            Spark(p,.35f,light.color.linear*(.51f*power),.11f);
        }
        foreach(var hut in route.huts)
        {
            if(!hut.GetComponent<Renderer>().enabled || (hut.position-pos).sqrMagnitude>784) continue;
            if(WorldRoute.Region(hut.position) is 2 or 3) continue;
            foreach(int side in Sides)
                Spark(hut.TransformPoint(new Vector3(side*1.2f,1.37f,-1.7f)),1.45f,new Color(.19f,.065f,.012f));
        }
        foreach(var n in route.shards)
        {
            if(!n.isActiveAndEnabled || (n.transform.position-pos).sqrMagnitude>900) continue;
            // The local focus offset is vertical. Rotate around it without moving the pickup.
            var node=n.transform;
            float phase=t*1.52f+node.position.z;
            node.localRotation=Quaternion.Euler(0,GameOptions.Current.toonAccents?34*Mathf.Sin(phase):0,0);
            Vector3 p=node.position+Vector3.up*(.75f+.06f*Mathf.Sin(phase));
            Spark(p,1.8f,new Color(.06f,.53f,.41f),.86f);
            for(int j=0;j<5;j++)
            {
                float a=j*5+t;
                Spark(p+new Vector3(Mathf.Cos(a)*.47f,Mathf.Sin(a*.67f)*.7f,Mathf.Sin(a)*.47f),.14f,Color.cyan,.68f);
            }
        }
        for(int j=0;j<Mathf.Min(76,GameOptions.Current.particles*65);j++)
        {
            var p=new Vector3(Mathf.Floor(pos.x/6)*6,0,Mathf.Floor(pos.z/6)*6);
            float a=j*12.69f;
            p+=new Vector3(Mathf.Sin(a)*15+.26f*Mathf.Cos(t+a),pos.y+.13f+2.5f*Mathf.Repeat(j*.316f+t*.096f,1),Mathf.Cos(j*137.4f)*15);
            Spark(p,.1f+.09f*Mathf.Sin(t*2+a),area==6?Color.green:new Color(1,.72f,.28f),.7f);
        }
        // Keep the crossing legible at every quality level, in the existing halo batch.
        if(area==6 && player.Story.Trail is { Bats: { Charge: > 0 } lamp, MistPass: { } path })
        {
            Spark(lamp.Lantern.position,.61f,new Color(.89f,.42f,.09f));
            for(int i=0;i<path.LightCount;i++)
            {
                var point=path.LightPoint(i);
                float rise=.5f+.5f*Mathf.Cos(5*t-i*.94f);
                Spark(point,.39f+.14f*rise,new Color(1,.54f,.10f),.68f);
                Spark(point+Vector3.up*(.15f+.13f*rise),.11f,new Color(.82f,.62f,.3f),.47f);
            }
        }
        // Keep the fireflies below the gold guide lights in the batch priority.
        if(area==6 && GameOptions.Current.toonAccents && campaign.Trail.MistPass is { } mist)
        {
            var origin=mist.FogBase;
            for(int j=0;j<Mathf.Min(28,GameOptions.Current.particles*22);j++)
            {
                float u=Mathf.Repeat(t*(.37f+.014f*(j%7))+j*.619f,1);
                float angle=j*2.39f+t*.5f+u*1.35f;
                float r=2.04f-u*(.65f+.57f*Mathf.Cos(j*5));
                var p=origin+new Vector3(r*Mathf.Cos(angle),.12f+u*(1.9f+.35f*Mathf.Sin(j)),r*Mathf.Sin(angle));
                float glow=Mathf.Sin(u*Mathf.PI);
                Spark(p,.049f+.115f*glow,new Color(.36f,.91f,.19f)*glow,.19f);
            }
        }
        var pulse=route.Pulse;
        Shader.SetGlobalVector(Wave,pulse);
        if(pulse.w>0 && route.Bearing)
        {
            for(int j=0;j<17;j++)
            {
                float u=Mathf.Repeat(t*.55f+j/17f,1);
                var p=route.EchoPoint(u*5)+Vector3.up*(.56f+.42f*Mathf.Sin(u*Mathf.PI));
                Spark(p,.27f,new Color(.32f,.82f,1)*((1-u)*pulse.w),.9f);
            }
        }
        mesh.vertices=vertices; mesh.uv2=data; mesh.colors=tints;
        mesh.SetTriangles(indices,0,count*6,0,false);
        mesh.bounds=new Bounds(pos,Vector3.one*80);
        Graphics.DrawMesh(mesh,Matrix4x4.identity,additive,0,null,0,null,ShadowCastingMode.Off,false);
    }
    static readonly int[] Sides={-1,1};
    void OnDisable()
    {
        Shader.SetGlobalColor(Ink,Color.clear);
        Shader.SetGlobalVector(Foot,Vector4.zero);
        Shader.SetGlobalVector(Paws,Vector4.zero);
        Shader.SetGlobalVector(Wave,Vector4.zero);
    }
    void OnDestroy()
    {
        if(campaign) campaign.StoryEvent-=Celebrate;
        Destroy(mesh); Destroy(sole); Destroy(additive); Destroy(track);
    }
}
