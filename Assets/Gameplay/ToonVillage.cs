using UnityEngine;
using UnityEngine.InputSystem;

// Bound only to the village review scene. No changes to the campaign clock or weather.
public sealed class ToonVillage : MonoBehaviour
{
    public Light key;
    public Renderer[] outlines;
    [Range(-1,1)] public float previewNight=-1;
    public Color duskFog=new(.72f,.68f,.89f), nightFog=new(.19f,.32f,.58f);
    MarketAdventure player;
    bool inkEnabled=true;
    static readonly int Weather=Shader.PropertyToID("_ToonWeather");
    static readonly int Ink=Shader.PropertyToID("_ToonInk");

    void Start() => player=GetComponent<MarketAdventure>();

    void LateUpdate()
    {
        var keyboard=Keyboard.current;
        if(keyboard?.f6Key.wasPressedThisFrame==true) previewNight=0;
        if(keyboard?.f7Key.wasPressedThisFrame==true) previewNight=1;
        if(keyboard?.f8Key.wasPressedThisFrame==true) previewNight=-1;
        var winter=player.Supplies.Winter;
        float time=1-Mathf.Clamp01(winter.Vitals.MinutesLeft/Mathf.Max(1,player.Story.book.trialMinutes));
        float night=previewNight<0 ? Mathf.SmoothStep(.25f,1,time) : previewNight;
        float wind=Mathf.Clamp01(winter.Balance.Forecast(winter.Sky).wind*.1f);
        float cloud=winter.Sky switch { WinterSky.Blizzard=>1,WinterSky.Fog=>.8f,WinterSky.Snow=>.18f,_=>0 };
        var settings=GameOptions.Current;
        Shader.SetGlobalVector(Weather,new Vector4(night,wind,settings.toonAccents?1:0,cloud));
        Shader.SetGlobalFloat(Ink,settings.inkWidth);
        if(inkEnabled!=(settings.inkWidth>0))
        {
            inkEnabled=!inkEnabled;
            foreach(var r in outlines) if(r) r.enabled=inkEnabled;
        }
        key.transform.rotation=Quaternion.Euler(32+night*21,-42-night*34,0);
        key.color=Color.Lerp(new Color(1,.86f,.69f),new Color(.72f,.84f,1),night);
        key.intensity=Mathf.Lerp(1.42f,.78f,night);
        RenderSettings.fogColor=Color.Lerp(Color.Lerp(duskFog,nightFog,night),new Color(.58f,.66f,.84f),cloud*.62f);
    }
    void OnDisable()
    {
        Shader.SetGlobalVector(Weather,Vector4.zero);
        Shader.SetGlobalFloat(Ink,0);
    }
}
