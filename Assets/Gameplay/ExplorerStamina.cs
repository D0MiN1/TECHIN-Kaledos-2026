using UnityEngine;

public sealed class ExplorerStamina : MonoBehaviour
{
    [SerializeField, Min(0)] private float sprintDrain = .13f;
    [SerializeField, Min(0)] private float recovery = .085f;
    [SerializeField, Range(.01f, 1)] private float resumeThreshold = .22f;
    public float Fraction { get; private set; } = 1;
    public bool CanSprint { get; private set; } = true;

    public void Advance(bool running, float seconds)
    {
        Fraction = Mathf.Clamp01(Fraction + (running ? -sprintDrain : recovery) * seconds);
        if (Fraction <= 0) CanSprint = false;
        else if (Fraction >= resumeThreshold) CanSprint = true;
    }
}
