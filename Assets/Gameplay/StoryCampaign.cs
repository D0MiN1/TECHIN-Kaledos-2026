using System;
using System.Collections.Generic;
using UnityEngine;

public enum JourneyState { NewGame, Playing, Paused, Victory, GameOver }

public sealed class StoryCampaign : MonoBehaviour
{
    public StoryBook book;
    public string saveKey = "TECHIN.StoryTrial.v1";
    public JourneyState State { get; private set; } = JourneyState.NewGame;
    readonly HashSet<string> collected = new();
    readonly HashSet<string> eventsSeen = new();
    MarketAdventure player;
    WinterSession Winter => player.Supplies.Winter;
    public int Count => collected.Count;
    public bool FinaleOpen => Count == 12 && (Trail?.Watch==null || Trail.Watch.Peace);
    public bool HasEvent(string id) => eventsSeen.Contains(id);
    public bool HasShard(string id) => collected.Contains(id);
    public bool CanResume => JourneyFiles.Exists(saveKey);
    public event Action<string> StoryEvent;
    bool autosavePending;
    internal bool AutosaveFailed { get; private set; }
    internal float AutosaveNoticeUntil { get; private set; }

    public ChallengeTrail Trail { get; private set; }
    void Start()
    {
        player = GetComponent<MarketAdventure>();
        Trail = gameObject.AddComponent<ChallengeTrail>();
        Winter.Vitals.Midnight += Midnight;
    }
    void OnDestroy()
    {
        if (player) Winter.Vitals.Midnight -= Midnight;
    }
    void Midnight() { State = JourneyState.GameOver; StoryEvent?.Invoke("midnight"); }
    public void Begin()
    {
        if(State != JourneyState.NewGame) return;
        Winter.Vitals.MinutesLeft = book.trialMinutes;
        State = JourneyState.Playing;
        Trail.Clock?.StartCurse();
    }
    public void Pause(bool pause)
    {
        if(State == JourneyState.Playing && pause) State = JourneyState.Paused;
        else if(State == JourneyState.Paused && !pause) State = JourneyState.Playing;
    }
    public void CheckEnd()
    {
        if ((State == JourneyState.Playing || State == JourneyState.Paused) && Winter.Vitals.Ended)
            State = JourneyState.GameOver;
    }
    public void Record(string id)
    {
        if(State != JourneyState.Playing || string.IsNullOrEmpty(id) || !eventsSeen.Add(id)) return;
        if(id.StartsWith("challenge-",StringComparison.Ordinal) && id.EndsWith(".completed",StringComparison.Ordinal))
            autosavePending=true;
        StoryEvent?.Invoke(id);
    }
    public bool Complete(StoryBook.Quest q) => Count >= q.shards && Array.TrueForAll(q.events, HasEvent);
    public bool Collect(string id)
    {
        var entry = book.Find(id);
        if(State != JourneyState.Playing || entry == null || HasShard(id) || Winter.Vitals.Ended) return false;
        if(!string.IsNullOrEmpty(entry.requiredEvent) && !HasEvent(entry.requiredEvent))
        {
            player.Notify(player.T("Žurnale patikrink šios šukės sąlygą.", "Check this shard's requirement in the journal."));
            return false;
        }
        if(id=="hearth" && Trail.Watch!=null && !Trail.Watch.Peace) return false;
        if(id==StolenShard.Id && Trail.Shadow!=null && Trail.Shadow.Intercept()) return false;
        var bag = player.Supplies.Bag;
        if (!bag.Add("shard",1)) { player.Notify(player.T("Krepšyje netelpa.", "Bag is full.")); return false; }
        Winter.Simulate(book.searchSeconds);
        CheckEnd();
        if(State != JourneyState.Playing) { bag.Remove("shard",1); return false; }
        collected.Add(id);
        autosavePending=true;
        StoryEvent?.Invoke(id);
        if(FinaleOpen)
        {
            Record("finale-open");
            if(Trail.Route) player.Notify(player.T("Įžiebk kelrodį olos gilumoje.","Light the beacon deep in the cave."));
            else player.Notify(player.T("Visos 12 šukių! Grįžk prie auksinio kelrodžio.", "All 12 shards! Return to the golden beacon."));
        }
        return true;
    }
    public bool Finish()
    {
        CheckEnd();
        if(State != JourneyState.Playing || !FinaleOpen) return false;
        if(Trail.Gift!=null && !Trail.Gift.Delivered) return false;
        // The last delivery and victory can share a single interaction.
        FlushAutosave();
        Record("beacon"); State = JourneyState.Victory;
        return true;
    }

    [Serializable] class Checkpoint
    {
        public int version = 3;
        public string tool;
        public List<Drop> drops = new();
        public string[] shards, eventsSeen;
        public ItemStore.Snapshot bag;
        public string vitals;
        public WinterMode mode;
        public WinterSession.WeatherState weather;
        public Vector3 position;
        public float heading;
        public FallingIcicle.Snapshot[] icicles;
        public ChallengeTrail.Save[] trail;
        public List<Node> nodes = new();
    }
    [Serializable] class Drop { public string item; public Vector3 position; }
    [Serializable] class Node { public string id; public int quantity; public bool active, switched; }
    SupplyTarget[] Nodes() => Array.FindAll(FindObjectsByType<SupplyTarget>(FindObjectsInactive.Include),
        node => node.gameObject.scene == gameObject.scene && !string.IsNullOrEmpty(node.storyNode));
    // Capture once the interaction has updated all related items and trail stops,
    // including the stolen shard and the conversation that pauses play on return.
    internal void FlushAutosave()
    {
        if(!autosavePending) return;
        autosavePending=false;
        if(Winter.Vitals.Ended || State is not (JourneyState.Playing or JourneyState.Paused)) return;
        AutosaveFailed=!WriteCheckpoint(true);
        AutosaveNoticeUntil=Time.unscaledTime+(AutosaveFailed ? 5f : 2.2f);
    }

    public bool SaveCheckpoint() => WriteCheckpoint(false);

    bool WriteCheckpoint(bool automatic)
    {
        if(Winter.Vitals.Ended || State is not (JourneyState.Playing or JourneyState.Paused)) return false;
        var data = new Checkpoint { shards = new List<string>(collected).ToArray(), eventsSeen = new List<string>(eventsSeen).ToArray(),
            vitals = JsonUtility.ToJson(Winter.Vitals), mode = Winter.Mode, weather = Winter.CaptureWeather(), bag = player.Supplies.Bag.Capture(),
            position = transform.position, heading = transform.eulerAngles.y };
        data.tool = player.Supplies.Tool;
        foreach (var target in FindObjectsByType<SupplyTarget>(FindObjectsInactive.Exclude))
            if (target.IsDrop) data.drops.Add(new Drop { item=target.itemId, position=target.transform.position });
        var hazards = FindObjectsByType<FallingIcicle>(FindObjectsInactive.Exclude);
        data.trail = Trail.Capture();
        data.icicles = Array.ConvertAll(hazards, hazard => hazard.Capture());
        foreach(var n in Nodes()) data.nodes.Add(new Node{ id=n.storyNode, quantity=n.quantity,
            active=n.gameObject.activeSelf, switched=n.Activated });
        return JourneyFiles.Write(saveKey,JsonUtility.ToJson(data),automatic);
    }

    public (Vector3 position, int shards, int minutes, DateTime written)? Preview(JourneySlot slot)
    {
        // Use the exact same validation and backup order without changing the live inventory or world.
        var bag = player.Supplies.Bag;
        var scratch = new ItemStore(bag.Catalog, bag.Slots, bag.Capacity);
        Checkpoint data = null;
        int minutes = 0;
        if (!JourneyFiles.Load(saveKey,slot,json => TryReadCheckpoint(json,scratch,out data,out minutes),out var written))
            return null;
        return (data.position, data.shards.Length, minutes, written);
    }

    public bool LoadCheckpoint(JourneySlot? slot = null)
    {
        if (State != JourneyState.NewGame) return false;
        return JourneyFiles.Load(saveKey,slot,RestoreCheckpoint,out _);
    }

    bool TryReadCheckpoint(string json, ItemStore bag, out Checkpoint d, out int minutes)
    {
        d = null;
        minutes = 0;
        try
        {
            d = JsonUtility.FromJson<Checkpoint>(json);
            if(d == null || (d.version < 1 || d.version > 3) || d.shards == null || d.eventsSeen == null || d.nodes == null ||
                string.IsNullOrEmpty(d.vitals) || Array.Exists(d.shards,id=>book.Find(id)==null) ||
                new HashSet<string>(d.shards).Count != d.shards.Length) return false;
            // Legacy packs can contain items that no longer exist. Leave other stacks in their original cells.
            if (d.version < 3)
            {
                static bool Retired(string id) => id is "food" or "water" or "coat";
                if (d.bag?.stacks != null) d.bag.stacks = Array.FindAll(d.bag.stacks, s => !Retired(s.id));
                d.drops?.RemoveAll(drop => drop != null && Retired(drop.item));
            }
            var restored = new WinterVitals(Winter.Balance);
            JsonUtility.FromJsonOverwrite(d.vitals,restored);
            if (restored.Ended || !float.IsFinite(restored.Health) || restored.Health > 1 || !float.IsFinite(restored.MinutesLeft) || !float.IsFinite(d.position.sqrMagnitude) ||
                d.nodes.Exists(n => n == null || n.quantity < 0) || d.bag?.stacks == null ||
                (d.version >= 2 && (d.drops == null || d.drops.Exists(drop => drop == null ||
                bag.Catalog.Find(drop.item) == null || !float.IsFinite(drop.position.sqrMagnitude))))) return false;
            minutes = Mathf.CeilToInt(restored.MinutesLeft);
            return bag.Restore(d.bag);
        }
        catch(ArgumentException) { return false; }
    }

    bool RestoreCheckpoint(string json)
    {
        if (!TryReadCheckpoint(json,player.Supplies.Bag,out var d,out _)) return false;
        if (d.version >= 2)
        {
            player.Supplies.LoadEquipment(d.tool);
            foreach(var drop in d.drops) SupplyTarget.CreateDrop(drop.position,drop.item);
        }
        JsonUtility.FromJsonOverwrite(d.vitals,Winter.Vitals);
        Winter.Mode=d.mode;
        Winter.RestoreWeather(d.weather);
        collected.UnionWith(d.shards); eventsSeen.UnionWith(d.eventsSeen);
        foreach(var n in Nodes())
        {
            var node=d.nodes.Find(s=>s.id==n.storyNode);
            if(node!=null) n.RestoreStoryNode(node.quantity,node.active,
                n.storyNode=="dial" ? HasEvent("dial") : node.switched);
            // Old saves may place the traveller in what used to be an empty arch.
            if(n.kind==SupplyKind.Door && !n.Activated && n.TryGetComponent<ChaletDoor>(out var entry)
                && entry.Occupied(GetComponent<CharacterController>(),d.position))
                n.RestoreStoryNode(n.quantity,true,true);
            if(n.itemId=="shard" && HasShard(n.storyNode)) n.gameObject.SetActive(false);
        }
        if (d.icicles != null)
            foreach (var hazard in FindObjectsByType<FallingIcicle>(FindObjectsInactive.Exclude))
            {
                int index = Array.FindIndex(d.icicles, saved => saved.id == hazard.rockId);
                if (index >= 0) hazard.Restore(d.icicles[index]);
            }
        Trail.Restore(d.trail);
        // Old saves can predate the enclosed grove. Never strand a player behind both locks.
        if(Trail.Grove)
        {
            if(HasEvent("challenge-15.completed")) Trail.Grove.Unlock(true);
            else if(Trail.Grove.Contains(d.position)) d.position=Trail.Station(15)+Vector3.back*2;
        }
        if(Trail.Route) Trail.Route.RevealRewards();
        GetComponent<ExplorerController>().RestorePosition(d.position,Quaternion.Euler(0,d.heading,0));
        State=JourneyState.Playing;
        Trail.Clock?.StartCurse();
        Trail.Gift?.Handoff();
        return true;
    }
}
