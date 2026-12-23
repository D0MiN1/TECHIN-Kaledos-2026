using UnityEngine;
using static ChallengeTrail;

public sealed class BlizzardBanks : TrailStop
{
    public override int Number => 8;
    readonly Transform[] banks=new Transform[2];
    bool occupied;
    Vector3 previous;
    int cleared;
    public override string Capture()=>cleared.ToString();
    public override void Restore(string json)
    {
        int.TryParse(json,out cleared);
        cleared=Mathf.Clamp(cleared,0,2);
        occupied=false;
    }
    public bool Blocked => banks[0].gameObject.activeSelf;
    protected override void Build()
    {
        for(int i=0;i<2;i++)
        {
            banks[i]=Part("Blizzard bank",0,.36f,i*5-2,10,.72f,.72f,Snow,true);
            banks[i].GetComponent<Renderer>().enabled=false;
            for(int j=-5;j<=5;j++)
            {
                float lift=.055f*Mathf.Sin(j*3.4f+i*2);
                float z=i*5-2+.057f*Mathf.Sin(j*4);
                Part("Packed snow",j*.91f,.19f,z,1.95f,.89f,1.18f,new Color(.56f,.71f,.94f),
                    false,PrimitiveType.Sphere).SetParent(banks[i],true);
                Part("Wind crest",j*.91f,.414f+lift,z,1.75f,.63f,.98f,Snow,
                    false,PrimitiveType.Sphere).SetParent(banks[i],true);
            }
            banks[i].gameObject.SetActive(false);
        }
    }
    public override void Tick(float dt)
    {
        if(Story.HasEvent("challenge-08.completed"))
        {
            if(Blocked) foreach(var bank in banks) bank.gameObject.SetActive(false);
            return;
        }
        var winter=Player.Supplies.Winter;
        if(Near && !occupied)
        {
            previous=Local;
            Enter();
            if(winter.Sky!=WinterSky.Blizzard)
                winter.RestoreWeather(new WinterSession.WeatherState{sky=WinterSky.Blizzard,secondsLeft=32});
            winter.RefreshWeather();
            Hint("Nuo tiltų peršok abi pusnis · tarpas","Jump both banks from the bridge side · Space");
        }
        occupied=Near;
        bool active=winter.Sky==WinterSky.Blizzard;
        if(active!=Blocked) foreach(var bank in banks) bank.gameObject.SetActive(active);
        if(!Near || !active) { cleared=0; return; }
        var p=Local;
        if(p.z< -2) cleared=0;
        // Interpolate at the crest so fast movement between frames still registers.
        float crest=cleared*5-2;
        if(cleared<2 && previous.z<crest && p.z>=crest)
        {
            var crossing=Vector3.Lerp(previous,p,Mathf.InverseLerp(previous.z,p.z,crest));
            if(Mathf.Abs(crossing.x)<5 && crossing.y>=.68f && p.z-previous.z<3)
            {
                cleared++;
                if(cleared==1) Hint("Pusnys 1/2 · Dar vienas šuolis!","Banks 1/2 · One more jump!");
            }
        }
        if(cleared==2 && p.z>3.7f)
        {
            Complete();
            foreach(var bank in banks) bank.gameObject.SetActive(false);
            Hint("Vėjas atidengė taką. Šukė sužibo vakaruose prie keltuvo.",
                "The wind has cleared the path. A shard glows west by the lift.");
        }
        previous=p;
    }
}
