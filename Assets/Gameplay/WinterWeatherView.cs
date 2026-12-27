using UnityEngine;

public sealed class WinterWeatherView
{
    private readonly ParticleSystem snow;
    private readonly bool originalFog;
    private readonly float originalStart, originalEnd;
    private readonly FogMode originalMode;
    private readonly Color originalColor;
    private readonly Material material;

    public WinterWeatherView(Transform player)
    {
        originalFog = RenderSettings.fog;
        originalMode = RenderSettings.fogMode;
        originalStart = RenderSettings.fogStartDistance;
        originalEnd = RenderSettings.fogEndDistance;
        originalColor = RenderSettings.fogColor;
        var emitter = new GameObject("Local snowfall");
        emitter.transform.SetParent(player, false);
        emitter.transform.localPosition = Vector3.up * 5;
        snow = emitter.AddComponent<ParticleSystem>();
        snow.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = snow.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startSize = new ParticleSystem.MinMaxCurve(.027f,.094f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0,Mathf.PI);
        var spin=snow.rotationOverLifetime;
        spin.enabled=true;
        spin.z=new ParticleSystem.MinMaxCurve(-1.3f,1.3f);
        main.startLifetime = 2.8f;
        main.startSpeed = 0;
        main.maxParticles = 500;
        var shape = snow.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(15,1,15);
        var velocity = snow.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.y = new ParticleSystem.MinMaxCurve(-3.3f,-2.14f);
        velocity.z = new ParticleSystem.MinMaxCurve(-.41f,.36f);
        velocity.x = new ParticleSystem.MinMaxCurve(-.29f,.31f);
        material = new Material(Resources.Load<Shader>("WinterFlake"));
        emitter.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
        snow.Play();
    }

    public void Apply(WinterForecast weather, bool inside)
    {
        RenderSettings.fog = GameOptions.Current.fog;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = Color.Lerp(originalColor, new Color(.69f,.77f,.82f), .55f);
        RenderSettings.fogStartDistance = 12;
        RenderSettings.fogEndDistance = 22 + weather.sight;
        var emission = snow.emission;
        emission.rateOverTime = inside ? 0 : weather.flakes * GameOptions.Current.particles;
        var velocity = snow.velocityOverLifetime;
        float wind=weather.wind*.38f;
        velocity.x = new ParticleSystem.MinMaxCurve(wind-.38f,wind+.3f);
        if (inside) snow.Clear();
    }

    public void Dispose()
    {
        RenderSettings.fog = originalFog;
        RenderSettings.fogMode = originalMode;
        RenderSettings.fogColor = originalColor;
        RenderSettings.fogStartDistance = originalStart;
        RenderSettings.fogEndDistance = originalEnd;
        Object.Destroy(material);
    }
}
