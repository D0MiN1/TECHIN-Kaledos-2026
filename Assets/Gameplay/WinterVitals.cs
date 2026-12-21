using UnityEngine;

[System.Serializable]
public sealed class WinterVitals
{
    public float Health, MinutesLeft;
    public event System.Action Midnight;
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

    public void TakeDamage(float amount)
    {
        if (Ended || !(amount > 0)) return;
        Health = Mathf.Max(0, Health - amount);
    }

    public void Heal(float amount)
    {
        if (!Ended && amount > 0) Health = Mathf.Min(1, Health + amount);
    }
}
