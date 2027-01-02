using UnityEngine;

public enum DamageSource { Unspecified, Icicle, IceNeedle, Penguin, FallingLetter, RollingOrnament, CaveSpike }

[System.Serializable]
public sealed class WinterVitals
{
    public float Health, MinutesLeft;
    public event System.Action Midnight;
    public DamageSource FatalHit { get; private set; }
    public const float LowHealth = .30f;
    public const float FlashSeconds = .48f;
    [System.NonSerialized] private float lastHit = float.NegativeInfinity;
    // Ignore floating point noise at whole percentages, while keeping a living player above 0%.
    public int HealthPercent => Health <= 0 ? 0 : Mathf.Max(1, Mathf.CeilToInt(Health * 100 - .0001f));
    public bool IsHurt => Health > 0 && HealthPercent <= Mathf.RoundToInt(LowHealth * 100);
    public float HitFlash(float now)
    {
        float fade = Mathf.Clamp01(1 - (now - lastHit) / FlashSeconds);
        return fade * fade;
    }
    public bool Ended => Health <= 0 || MinutesLeft <= 0;
    public WinterVitals(WinterBalance balance)
    {
        Health = balance.health;
        MinutesLeft = balance.minutesToMidnight;
    }

    public void Advance(float seconds, float minutesPerSecond)
    {
        if (Ended || seconds <= 0) return;
        MinutesLeft = Mathf.Max(0, MinutesLeft - seconds * minutesPerSecond);
        if (MinutesLeft == 0) Midnight?.Invoke();
    }

    public void TakeDamage(float amount, DamageSource source = DamageSource.Unspecified)
    {
        if (Ended || !(amount > 0)) return;
        Health = Mathf.Max(0, Health - amount);
        if (Health == 0) FatalHit = source;
        lastHit = Time.unscaledTime;
    }

    public void Heal(float amount)
    {
        if (!Ended && amount > 0) Health = Mathf.Min(1, Health + amount);
    }
}
