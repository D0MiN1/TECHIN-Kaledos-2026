using System;
using UnityEngine;

[CreateAssetMenu(menuName="TECHIN/Story book")]
public sealed class StoryBook : ScriptableObject
{
    [Serializable] public class Shard
    {
        public string id, lt, en, requiredEvent;
        [Range(0,1)] public float minimumWarmth;
    }
    [Serializable] public class Quest
    {
        public string lt, en;
        public bool optional;
        [Range(0,12)] public int shards;
        public string[] events;
    }
    public Shard[] shards;
    public Quest[] quests;
    [Min(1)] public float trialMinutes = 90;
    [Min(0)] public float searchSeconds = 2;
    public Shard Find(string id) => Array.Find(shards, s => s.id == id);
}

