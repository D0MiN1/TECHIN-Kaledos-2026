using System;
using UnityEngine;

public enum WinterMode { Story, Adventure, Hardcore }
public enum WinterSky { Clear, Snow, Blizzard, Wind, Fog }

[Serializable]
public class WinterRules
{
    [Min(.01f)] public float clock;
    [Min(1)] public int woodCost;
    public WinterRules(float clock, int woodCost) { this.clock = clock; this.woodCost = woodCost; }
}

[Serializable]
public class WinterForecast
{
    [Min(0)] public float wind, flakes;
    [Min(1)] public float sight, seconds;
    public WinterForecast(float wind, float flakes, float sight, float seconds)
    {
        this.wind = wind; this.flakes = flakes; this.sight = sight; this.seconds = seconds;
    }
}

[CreateAssetMenu(menuName = "TECHIN/Winter balance")]
public sealed class WinterBalance : ScriptableObject
{
    public WinterMode initialMode = WinterMode.Story;
    public WinterSky initialWeather = WinterSky.Snow;
    public WinterRules story = new(.65f,1), adventure = new(1,2), hardcore = new(1.5f,3);
    public WinterForecast clear = new(1,0,110,90), snow = new(3,36,65,75),
        blizzard = new(9,150,22,45), wind = new(12,0,70,55), fog = new(1,0,26,60);
    [Range(.01f,1)] public float health = 1, medicine = .45f;
    [Min(1)] public int ignitionWood = 1, ignitionMatches = 1, handGather = 1, axeGather = 2;
    [Min(.01f)] public float gameMinutesPerSecond = .28f;
    [Range(1,1440)] public int minutesToMidnight = 240;
    [Range(.1f,2)] public float tickSeconds = .5f;

    [Min(.01f)] public float interactionSightFactor = .15f;
    public WinterRules Rules(WinterMode mode) => mode switch {
        WinterMode.Hardcore => hardcore, WinterMode.Adventure => adventure, _ => story };
    public WinterForecast Forecast(WinterSky sky) => sky switch {
        WinterSky.Snow => snow, WinterSky.Blizzard => blizzard, WinterSky.Wind => wind, WinterSky.Fog => fog, _ => clear };
}
