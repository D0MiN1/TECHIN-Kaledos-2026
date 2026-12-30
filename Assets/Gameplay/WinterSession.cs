using UnityEngine;

public sealed class WinterSession
{
    public readonly WinterBalance Balance;
    public readonly WinterVitals Vitals;
    public float ClockScale {get; private set;}=1;
    public void SetClockCurse(bool cursed)
    {
        if(elapsed>0) Simulate(elapsed);
        elapsed=0;
        ClockScale=cursed?2:1;
    }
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
    private readonly PlayerSupplies supplies;
    private readonly WinterShelter[] shelters;
    private readonly WinterWeatherView view;
    private float elapsed, weatherLeft;
    private bool visualInside;
    private WinterSky visualSky = (WinterSky)(-1);

    public WinterSession(PlayerSupplies supplies, WinterBalance balance)
    {
        this.supplies = supplies; Balance = balance; Vitals = new WinterVitals(balance);
        Mode = balance.initialMode;
        shelters = Object.FindObjectsByType<WinterShelter>(FindObjectsInactive.Exclude);
        view = new WinterWeatherView(supplies.transform);
        outside = balance.initialWeather;
        weatherLeft = Mathf.Max(.1f, balance.Forecast(Sky).seconds);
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

    internal void BlowPowder(Vector3 point) => view.BlowPowder(point);

    public void Tick(float dt)
    {
        elapsed += dt;
        if (elapsed < Balance.tickSeconds) return;
        Simulate(elapsed);
        elapsed = 0;
    }

    public void Simulate(float seconds)
    {
        var point = supplies.transform.position + Vector3.up;
        Inside = false;
        foreach (var shelter in shelters)
            if (shelter && shelter.isActiveAndEnabled && shelter.Contains(point)) { Inside = true; break; }
        while (seconds > .0001f && !Vitals.Ended)
        {
            float dt = Mathf.Min(seconds, weatherLeft);
            Vitals.Advance(dt, Balance.gameMinutesPerSecond * Rules.clock * ClockScale);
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

    public void Dispose() => view.Dispose();
}
