using System;
using UnityEngine;

public enum ChallengePhase { Locked, Available, Encountered, Completed }

// Concrete mechanics own their effects and report transitions. The story event
// ledger already handles persistence, notifications and journal objectives.
public abstract class GrinchChallenge : ScriptableObject
{
    [SerializeField] string challengeId;
    [TextArea] public string description;
    public string requiredStoryEvent;

    public string Id => challengeId;
    public string EncounterEvent => Id + ".encountered";
    public string CompletionEvent => Id + ".completed";

    public bool Available(Func<string,bool> hasEvent) =>
        string.IsNullOrEmpty(requiredStoryEvent) || (hasEvent != null && hasEvent(requiredStoryEvent));

    public ChallengePhase Phase(Func<string,bool> hasEvent)
    {
        if (hasEvent(CompletionEvent)) return ChallengePhase.Completed;
        if (hasEvent(EncounterEvent)) return ChallengePhase.Encountered;
        return Available(hasEvent) ? ChallengePhase.Available : ChallengePhase.Locked;
    }

    public void Encounter(Func<string,bool> hasEvent, Action<string> record)
    {
        if (Phase(hasEvent) == ChallengePhase.Available) record(EncounterEvent);
    }

    public void Complete(Func<string,bool> hasEvent, Action<string> record)
    {
        if (Phase(hasEvent) == ChallengePhase.Encountered) record(CompletionEvent);
    }
}
