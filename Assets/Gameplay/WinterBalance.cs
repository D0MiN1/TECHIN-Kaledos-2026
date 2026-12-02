using System;
using UnityEngine;

public enum WinterMode { Story, Survival, Hardcore }
public enum WinterSky { Clear, Snow, Blizzard, Wind, Fog }

[Serializable]
public class WinterRules
{
    [Min(.01f)] public float cold, needs, clock;
    [Min(1)] public int woodCost;
    public WinterRules(float cold, float needs, float clock, int woodCost)
    { this.cold = cold; this.needs = needs; this.clock = clock; this.woodCost = woodCost; }
}

[Serializable]
public class WinterForecast
{
    public float celsius;
    [Min(0)] public float wind, moisture, flakes;
    [Min(1)] public float sight, seconds;
    public WinterForecast(float celsius, float wind, float moisture, float flakes, float sight, float seconds)
    {
        this.celsius = celsius; this.wind = wind; this.moisture = moisture;
        this.flakes = flakes; this.sight = sight; this.seconds = seconds;
    }
}

[CreateAssetMenu(menuName = "TECHIN/Winter balance")]
public sealed class WinterBalance : ScriptableObject
{
    public WinterMode initialMode = WinterMode.Story;
    public WinterSky initialWeather = WinterSky.Snow;
    public WinterRules story = new(.65f,.7f,.65f,1), survival = new(1,1,1,2), hardcore = new(1.6f,1.4f,1.5f,3);
    public WinterForecast clear = new(-5,1,0,0,110,90), snow = new(-9,3,.004f,36,65,75),
        blizzard = new(-17,9,.012f,150,22,45), wind = new(-8,12,0,0,70,55), fog = new(-4,1,.002f,0,26,60);
    [Header("Starting reserves (0 to 1)")]
    [Range(0,1)] public float health = 1, warmth = .52f, hunger = .18f, thirst = .22f, fatigue = .12f;
    [Header("Exposure (equivalent degrees)")]
    public float comfort = 4, indoorDegrees = 6, coatBonus = 11, windChill = 1, wetPenalty = 9, hearthBonus = 38;
    [Min(.1f)] public float heatRadius = 4;
    [Min(0)] public float drying = .001f, heatDrying = .035f, cooling = .00022f, warming = .0011f;
    [Header("Survival rates per active second")]
    [Range(0,1)] public float criticalWarmth = .17f;
    [Min(0)] public float coldDamage = .006f, deprivationDamage = .002f, hungerRate = .0008f,
        thirstRate = .0012f, fatigueRate = .0007f, exertionFactor = 2, recoveryFloor = .35f;
    [Min(0)] public float warmHealing = .0015f;
    [Range(0,1)] public float healingWarmth = .6f;
    [Header("Stamina")]
    [Min(0)] public float sprintDrain = .13f, staminaRecovery = .085f;
    [Range(.01f,1)] public float resumeSprint = .22f;
    [Header("Resources and clock")]
    [Min(1)] public int maxFuelLogs = 3, ignitionWood = 1, ignitionMatches = 1, handGather = 1, axeGather = 2;
    [Range(0,1)] public float meal = .42f, drink = .52f, medicine = .45f, restRecovery = .45f;
    [Min(1)] public float fuelSeconds = 85, restSeconds = 45;
    [Min(.01f)] public float gameMinutesPerSecond = .28f;
    [Range(1,1440)] public int minutesToMidnight = 240;
    [Range(.1f,2)] public float tickSeconds = .5f;

    [Min(.01f)] public float interactionSightFactor = .15f;
    public WinterRules Rules(WinterMode mode) => mode switch {
        WinterMode.Hardcore => hardcore, WinterMode.Survival => survival, _ => story };
    public WinterForecast Forecast(WinterSky sky) => sky switch {
        WinterSky.Snow => snow, WinterSky.Blizzard => blizzard, WinterSky.Wind => wind, WinterSky.Fog => fog, _ => clear };
}
