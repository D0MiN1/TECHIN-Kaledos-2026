using UnityEngine;

[System.Serializable]
public sealed class WinterVitals
{
    public float Health, Warmth, Hunger, Thirst, Fatigue, Wetness, MinutesLeft, FeelsLike;
    public event System.Action Midnight;
    public bool Ended => Health <= 0 || MinutesLeft <= 0;
    public WinterVitals(WinterBalance b)
    {
        Health = b.health; Warmth = b.warmth; Hunger = b.hunger; Thirst = b.thirst;
        Fatigue = b.fatigue; MinutesLeft = b.minutesToMidnight;
    }

    public void Advance(WinterBalance b, WinterRules rules, WinterForecast weather, float dt,
        bool inside, bool dressed, float heat, bool running, bool resting)
    {
        if (Ended || dt <= 0) return;
        Wetness = Mathf.Clamp01(Wetness + dt * ((inside ? 0 : weather.moisture) - b.drying - heat*b.heatDrying));
        FeelsLike = (inside ? b.indoorDegrees : weather.celsius - weather.wind*b.windChill)
            + (dressed ? b.coatBonus : 0) + heat*b.hearthBonus - Wetness*b.wetPenalty;
        float difference = FeelsLike - b.comfort;
        Warmth = Mathf.Clamp01(Warmth + dt*difference*(difference < 0 ? b.cooling*rules.cold : b.warming));
        float activity = running ? b.exertionFactor : 1;
        Hunger = Mathf.Clamp01(Hunger + dt*b.hungerRate*rules.needs*activity);
        Thirst = Mathf.Clamp01(Thirst + dt*b.thirstRate*rules.needs*activity);
        Fatigue = Mathf.Clamp01(Fatigue + (resting ? -b.restRecovery/b.restSeconds : b.fatigueRate*rules.needs*activity)*dt);
        float damage = Warmth <= b.criticalWarmth ? b.coldDamage*rules.cold : 0;
        if (Hunger >= 1 || Thirst >= 1) damage += b.deprivationDamage*rules.needs;
        float healing = damage == 0 && Warmth >= b.healingWarmth ? b.warmHealing * heat : 0;
        Health = Mathf.Clamp01(Health + (healing-damage)*dt);
        MinutesLeft = Mathf.Max(0, MinutesLeft - dt*b.gameMinutesPerSecond*rules.clock);
        if (MinutesLeft == 0) Midnight?.Invoke();
    }

    public bool CanUse(ItemAction action) => action switch {
        ItemAction.Eat => Hunger > 0, ItemAction.Drink => Thirst > 0, ItemAction.Heal => Health < 1, _ => false };
    public void Consume(ItemAction action, WinterBalance b)
    {
        if (action == ItemAction.Eat) Hunger = Mathf.Max(0,Hunger-b.meal);
        if (action == ItemAction.Drink) Thirst = Mathf.Max(0,Thirst-b.drink);
        if (action == ItemAction.Heal) Health = Mathf.Min(1,Health+b.medicine);
    }
}
