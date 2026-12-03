using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class GrinchChallengeTests
{
    private sealed class TestDefinition : GrinchChallenge { }

    [Test]
    public void OfficialDefinitionsHaveUniqueStableIdsAndDescriptions()
    {
        var ids = new HashSet<string>();
        var paths = AssetDatabase.FindAssets("t:GrinchChallenge");
        foreach (var guid in paths)
        {
            var definition = AssetDatabase.LoadAssetAtPath<GrinchChallenge>(AssetDatabase.GUIDToAssetPath(guid));
            Assert.IsFalse(string.IsNullOrWhiteSpace(definition.Id));
            Assert.IsTrue(ids.Add(definition.Id),definition.Id);
            Assert.IsFalse(string.IsNullOrWhiteSpace(definition.description));
        }
    }

    [Test]
    public void ConditionAndTransitionsUseTheExistingWorldEventLedger()
    {
        var definition = ScriptableObject.CreateInstance<TestDefinition>();
        try
        {
            definition.requiredStoryEvent = "letter";
            var ledger = new HashSet<string>();
            int signals = 0;
            void Record(string id) { signals++; ledger.Add(id); }
            void Enter() => definition.Encounter(ledger.Contains,Record);
            void Leave() => definition.Complete(ledger.Contains,Record);
            Assert.AreEqual(ChallengePhase.Locked,definition.Phase(ledger.Contains));
            Enter(); Leave();
            Assert.Zero(signals);
            ledger.Add("letter");
            Leave();
            Assert.AreEqual(ChallengePhase.Available,definition.Phase(ledger.Contains));
            Enter(); Enter();
            Assert.AreEqual(ChallengePhase.Encountered,definition.Phase(ledger.Contains));
            Leave(); Leave(); Enter();
            Assert.AreEqual(ChallengePhase.Completed,definition.Phase(ledger.Contains));
            Assert.AreEqual(2,signals);
        }
        finally { Object.DestroyImmediate(definition); }
    }
}
