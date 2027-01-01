using UnityEngine;
using static UnityEngine.Mathf;

public sealed class BlizzardBanks : TrailStop
{
    public override int Number => 8;
    readonly Drift[] banks=new Drift[2];
    bool occupied,approaching;
    Vector3 previous;
    int cleared;
    public override string Capture()=>cleared.ToString();
    public override void Restore(string json)
    {
        int.TryParse(json,out cleared);
        cleared=Clamp(cleared,0,2);
        occupied=approaching=false;
    }

    // One continuous sculpted surface. Each metre fills at its own rate, with the
    // same local snow depth driving the visible crest and the obstacle beneath it.
    sealed class Drift
    {
        const int Sections=10;
        const float Height=.72f;
        readonly BoxCollider[] boxes=new BoxCollider[Sections];
        readonly float[] depth=new float[Sections];
        readonly float[] delay=new float[Sections];
        readonly Transform bank,curl;
        float breeze;
        readonly Mesh mesh;
        readonly Vector3[] source,vertices;
        float phase,powder;
        bool held;
        int gust;
        public bool Solid { get; private set; }

        public Drift(ChallengeTrail trail,Vector3 feet,int index)
        {
            bank=trail.Figure(null,"Crosswind "+index,feet+Vector3.up*(Height*.5f));
            bank.name="Blizzard bank";
            curl=trail.Figure(bank,"Powder curl");
            curl.gameObject.SetActive(false);
            bank.gameObject.SetActive(false);
            mesh=bank.GetComponent<MeshFilter>().mesh;
            mesh.MarkDynamic();
            source=mesh.vertices;
            vertices=new Vector3[source.Length];
            for(int i=0;i<Sections;i++)
            {
                var box=boxes[i]=bank.gameObject.AddComponent<BoxCollider>();
                box.enabled=false;
                delay[i]=i*.092f+index*.24f+.055f*(1-Cos(i*1.6f+index));
            }
        }

        public void Advance(float dt,bool storm,Vector3 player,WinterSession winter)
        {
            float next=MoveTowards(phase,storm?2.65f:0,dt*(storm?1:1.55f));
            if(phase>0 && (player-bank.position).sqrMagnitude<18*18 && GameOptions.Current.toonAccents &&
                GameOptions.Current.particles>0)
            {
                breeze=Mathf.Repeat(breeze+dt*.72f,1);
                float rise=depth[Mathf.Min(9,(int)(breeze*10))];
                curl.gameObject.SetActive(rise>.025f);
                curl.localPosition=new Vector3(9*breeze-4.5f,Height*(rise-.54f),-.17f);
                float sweep=Sin(PI*breeze);
                curl.localScale=new Vector3(1.52f,.96f,.9f)*sweep;
            }
            else if(curl.gameObject.activeSelf) curl.gameObject.SetActive(false);
            if(next==phase && !held) return;
            held=false;
            phase=next;
            var local=player-bank.position;
            bool changed=false;
            for(int i=0;i<Sections;i++)
            {
                float x=i-4.5f;
                float target=SmoothStep(0,1,(phase-delay[i])/1.45f);
                // Don't lift a stationary traveller or trap them when a save loads on the crest.
                if(target>depth[i] && Abs(local.x-x)<.86f && Abs(local.z)<.73f &&
                    local.y+Height*.5f<target*Height+.08f)
                {
                    held=true;
                    continue;
                }
                float value=MoveTowards(depth[i],target,dt*1.75f);
                if(value!=target) held=true;
                if(value==depth[i]) continue;
                changed=true;
                depth[i]=value;
                var box=boxes[i];
                float h=Height*value;
                box.enabled=h>.035f;
                if(!box.enabled) continue;
                box.size=new Vector3(1,h,Lerp(.48f,.72f,value));
                box.center=new Vector3(x,(h-Height)*.5f,0);
            }
            if(phase<=0)
            {
                Solid=false;
                bank.gameObject.SetActive(false);
                return;
            }
            if(!changed) return;
            Solid=false;
            foreach(var box in boxes) Solid|=box.enabled;
            if(!bank.gameObject.activeSelf) bank.gameObject.SetActive(true);
            for(int i=0;i<source.Length;i++)
            {
                var v=source[i];
                float cell=Clamp(v.x+4.5f,0,Sections-1);
                int left=Min((int)cell,Sections-2);
                float amount=Lerp(depth[left],depth[left+1],cell-left);
                // Keep the foot buried and grow the wind lip out of the trail.
                v.y=Lerp(-.41f,v.y,amount);
                v.z*=Lerp(.62f,1,amount);
                vertices[i]=v;
            }
            mesh.SetVertices(vertices);
            if(local.sqrMagnitude>18*18) return;
            powder+=dt*62*GameOptions.Current.particles;
            while(powder>=1)
            {
                powder--;
                int i=(gust++*7)%Sections;
                if(depth[i]<.02f || depth[i]>.99f) continue;
                float x=i-4.5f+.43f*Sin(gust*2.7f);
                winter.BlowPowder(bank.position+new Vector3(x,Height*(depth[i]-.5f),.24f*Cos(gust)));
            }
        }

        public void Dispose() => Object.Destroy(mesh);
    }

    public bool Blocked => banks[0].Solid || banks[1].Solid;
    protected override void Build()
    {
        for(int i=0;i<banks.Length;i++) banks[i]=new Drift(world,center+Vector3.forward*(i*5-2),i);
    }
    public override void Dispose()
    {
        foreach(var bank in banks) bank?.Dispose();
    }

    public override void Tick(float dt)
    {
        var winter=Player.Supplies.Winter;
        bool done=Story.HasEvent("challenge-08.completed");
        var p=Local;
        bool near=Near;
        // Start the gust on the last stretch of either bridge, ahead of the first jump.
        bool approach=world.Route && Abs(p.x)<10.5f && p.z is >-12 and <7 && p.y> -3;
        if(!done && ((near && !occupied) || (approach && !approaching)) && winter.Sky!=WinterSky.Blizzard)
        {
            winter.RestoreWeather(new WinterSession.WeatherState{sky=WinterSky.Blizzard,secondsLeft=32});
            winter.RefreshWeather();
        }
        approaching=approach;
        bool active=!done && winter.Sky==WinterSky.Blizzard;
        foreach(var bank in banks) bank.Advance(dt,active,Player.transform.position,winter);
        if(done) return;
        if(near && !occupied)
        {
            previous=p;
            Enter();
        }
        occupied=near;
        if(!near || !active) { cleared=0; previous=p; return; }
        if(p.z< -2) cleared=0;
        // Interpolate at the crest so fast movement between frames still registers.
        float crest=cleared*5-2;
        if(cleared<2 && previous.z<crest && p.z>=crest)
        {
            var crossing=Vector3.Lerp(previous,p,Mathf.InverseLerp(previous.z,p.z,crest));
            if(Abs(crossing.x)<5 && crossing.y>=.68f && p.z-previous.z<3)
                cleared++;
        }
        if(cleared==2 && p.z>3.7f) Complete();
        previous=p;
    }
}
