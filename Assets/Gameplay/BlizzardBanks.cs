using UnityEngine;
using static ChallengeTrail;

public sealed class BlizzardBanks : TrailStop
{
    public override int Number => 8;
    readonly Transform[] banks=new Transform[2];
    bool occupied;
    public bool Blocked => banks[0].gameObject.activeSelf;
    protected override void Build()
    {
        for(int i=0;i<2;i++)
        {
            banks[i]=Part("Blizzard bank",0,.36f,i*5-2,10,.72f,.72f,Snow,true);
            for(int j=-4;j<=4;j++)
                Part("Wind crest",j,.55f,i*5-2,1.65f,.52f,1.05f,Snow,false,PrimitiveType.Sphere).SetParent(banks[i],true);
            banks[i].gameObject.SetActive(false);
        }
    }
    public override void Tick(float dt)
    {
        var winter=Player.Supplies.Winter;
        if(Near && !occupied)
        {
            Enter();
            if(winter.Sky!=WinterSky.Blizzard)
                winter.RestoreWeather(new WinterSession.WeatherState{sky=WinterSky.Blizzard,secondsLeft=32});
            winter.RefreshWeather();
            Hint("Pūga! Peršok pusnis tarpo klavišu.","Blizzard! Jump with Space.");
        }
        occupied=Near;
        bool active=winter.Sky==WinterSky.Blizzard;
        if(active!=Blocked) foreach(var bank in banks) bank.gameObject.SetActive(active);
        if(Near && active && Local.z>3.7f) Complete();
    }
}
