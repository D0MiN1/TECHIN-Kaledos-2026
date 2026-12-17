using System.Collections.Generic;
using UnityEngine;

public sealed class WinterSession
{
    public readonly WinterBalance Balance;
    public readonly WinterVitals Vitals;
    public WinterMode Mode { get; set; }
    WinterSky outside;
    WinterSky? localSky;
    public WinterSky Sky => localSky ?? outside;
    public void SetLocalSky(WinterSky? sky)
    {
        if(localSky==sky) return;
        localSky=sky;
        RefreshWeather();
    }
    public WinterRules Rules => Balance.Rules(Mode);
    public bool Inside { get; private set; }
    public float InteractionRange => Mathf.Min(4.3f, Balance.Forecast(Sky).sight * Balance.interactionSightFactor);
    public float RecoveryFactor => Mathf.Lerp(1, Balance.recoveryFloor, Mathf.Max(Vitals.Fatigue,
        Mathf.Max(Vitals.Hunger, Vitals.Thirst)) * (1 - Vitals.Warmth * .5f));
    private readonly PlayerSupplies supplies;
    private readonly WinterShelter[] shelters;
    private readonly WinterHeat[] heaters;
    private readonly List<SupplyTarget> fires = new();
    private readonly WinterWeatherView view;
    private float elapsed, weatherLeft;
    private bool visualInside;
    private WinterSky visualSky = (WinterSky)(-1);

    public WinterSession(PlayerSupplies supplies, WinterBalance balance)
    {
        this.supplies = supplies; Balance = balance; Vitals = new WinterVitals(balance);
        Mode = balance.initialMode;
        shelters = Object.FindObjectsByType<WinterShelter>(FindObjectsInactive.Exclude);
        heaters = Object.FindObjectsByType<WinterHeat>(FindObjectsInactive.Exclude);
        foreach (var target in Object.FindObjectsByType<SupplyTarget>(FindObjectsInactive.Exclude))
            if (target.kind == SupplyKind.Fire) fires.Add(target);
        view = new WinterWeatherView(supplies.transform);
        outside = balance.initialWeather;
        weatherLeft = balance.Forecast(Sky).seconds;
    }

    [System.Serializable] public struct WeatherState
    {
        public WinterSky sky;
        public float secondsLeft, partialTick;
    }
    public WeatherState CaptureWeather() => new WeatherState { sky=outside, secondsLeft=weatherLeft, partialTick=elapsed };
    public void RestoreWeather(WeatherState state)
    {
        outside=state.sky;
        weatherLeft=Mathf.Max(.1f,state.secondsLeft);
        elapsed=Mathf.Clamp(state.partialTick,0,Balance.tickSeconds);
        visualSky=(WinterSky)(-1);
    }

    public void RefreshWeather() => view.Apply(Balance.Forecast(Sky),Inside);

    public void Tick(float dt, bool running)
    {
        elapsed += dt;
        if (elapsed < Balance.tickSeconds) return;
        Simulate(elapsed, running, false);
        elapsed = 0;
    }

    public void Simulate(float seconds, bool running, bool rest)
    {
        var point = supplies.transform.position + Vector3.up;
        Inside = false;
        foreach (var shelter in shelters)
            if (shelter && shelter.isActiveAndEnabled && shelter.Contains(point)) { Inside = true; break; }
        while (seconds > .0001f && !Vitals.Ended)
        {
            var forecast = Balance.Forecast(Sky);
            float dt = Mathf.Min(seconds, Mathf.Min(Mathf.Max(.1f,Balance.tickSeconds), weatherLeft));
            float heat = 0;
            foreach (var source in heaters)
                if (source && source.isActiveAndEnabled)
                    heat = Mathf.Max(heat, Influence(source.transform, point, source.radius) * source.strength);
            foreach (var fire in fires)
            {
                if (!fire || !fire.Activated) continue;
                float fraction = Mathf.Min(1, fire.FuelLeft/dt);
                heat = Mathf.Max(heat, Influence(fire.transform,point,Balance.heatRadius) * fraction);
                fire.Burn(dt);
            }
            Vitals.Advance(Balance, Rules, forecast, dt, Inside, supplies.Clothing == "coat", heat, running, rest);
            seconds -= dt;
            weatherLeft -= dt;
            if (weatherLeft <= .0001f)
            {
                outside = (WinterSky)(((int)outside + 1) % 5);
                weatherLeft = Mathf.Max(.1f,Balance.Forecast(outside).seconds);
            }
        }
        if (visualSky != Sky || visualInside != Inside)
        {
            view.Apply(Balance.Forecast(Sky), Inside);
            visualSky = Sky; visualInside = Inside;
        }
    }

    private static float Influence(Transform source, Vector3 point, float radius)
    {
        Vector3 offset = source.position + Vector3.up*.4f - point;
        float distance = offset.magnitude;
        if (distance >= radius) return 0;
        if (Physics.Raycast(point,offset.normalized,out var hit,distance,~0,QueryTriggerInteraction.Ignore)
            && !hit.transform.IsChildOf(source)) return 0;
        return 1-distance/radius;
    }

    public void Dispose() => view.Dispose();
}
