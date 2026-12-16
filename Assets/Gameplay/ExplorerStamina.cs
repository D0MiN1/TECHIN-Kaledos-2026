using UnityEngine;

public sealed class ExplorerStamina : MonoBehaviour
{
    private WinterBalance Balance => balance ? balance : balance = Resources.Load<WinterBalance>("WinterBalance");
    private WinterBalance balance;
    public float Fraction { get; private set; } = 1;
    public bool CanSprint { get; private set; } = true;

    public void Load(float fraction, bool canSprint)
    {
        Fraction = Mathf.Clamp01(fraction);
        CanSprint = canSprint && Fraction > 0;
    }

    public void Restore(float fraction)
    {
        Fraction = Mathf.Clamp01(Fraction + Mathf.Max(0, fraction));
        if (Fraction >= Balance.resumeSprint) CanSprint = true;
    }

    public void Advance(bool running, float seconds, float recoveryFactor = 1)
    {
        Fraction = Mathf.Clamp01(Fraction + (running ? -Balance.sprintDrain : Balance.staminaRecovery * recoveryFactor) * seconds);
        if (Fraction <= 0) CanSprint = false;
        else if (Fraction >= Balance.resumeSprint) CanSprint = true;
    }
}
