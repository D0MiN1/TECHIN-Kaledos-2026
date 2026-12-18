using UnityEngine;

public enum SupplyKind { Pickup, Resource, Container, Door, Mechanism, Letter, Fire, Bed, Witness, Beacon, Wait }
public sealed class SupplyTarget : WorldTarget
{
    public SupplyKind kind;
    public Vector3 interactionOffset;
    public override Vector3 Point => transform.TransformPoint(interactionOffset);
    public Renderer focusRenderer;
    private MaterialPropertyBlock focus;
    public override void SetHighlighted(bool selected)
    {
        if (!focusRenderer) return;
        if (!selected) { focusRenderer.SetPropertyBlock(null); return; }
        focus ??= new MaterialPropertyBlock();
        focus.SetFloat("_Glow", 1.65f);
        focusRenderer.SetPropertyBlock(focus);
    }
    public string itemId;
    public string storyNode;
    public string unlockEvent, lockedLt, lockedEn;
    public void RestoreStoryNode(int remaining, float fuel, bool active, bool switched)
    {
        quantity = remaining;
        if(kind == SupplyKind.Fire) { FuelLeft = fuel; SetFire(switched); }
        if(kind == SupplyKind.Mechanism) Activated = switched;
        gameObject.SetActive(active);
    }
    public string firstGatherLt, firstGatherEn;
    [Min(1)] public int quantity = 1;
    public ItemStack[] contents;
    public SupplyTarget linkedDoor;
    [TextArea] public string letterLt, letterEn;
    public ItemStore Storage { get; private set; }
    public bool Activated { get; private set; }
    public float FuelLeft { get; private set; }
    public void Burn(float seconds)
    {
        FuelLeft = Mathf.Max(0, FuelLeft - seconds);
        if (FuelLeft == 0) SetFire(false);
    }
    public bool Refuel(PlayerSupplies supplies)
    {
        var b = supplies.Winter.Balance;
        if (kind != SupplyKind.Fire || !Activated || FuelLeft + b.fuelSeconds > b.fuelSeconds * b.maxFuelLogs ||
            !supplies.Bag.Remove("wood", 1)) return false;
        FuelLeft += b.fuelSeconds;
        return true;
    }
    private void SetFire(bool lit)
    {
        Activated = lit;
        if (transform.childCount > 0) transform.GetChild(0).gameObject.SetActive(lit);
    }
    private Quaternion closed;
    private void Awake() => closed = transform.localRotation;

    public bool IsDrop { get; private set; }
    public static SupplyTarget CreateDrop(Vector3 position, string id)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Dropped " + id;
        go.GetComponent<Collider>().isTrigger = true;
        go.transform.position = position;
        go.transform.localScale = Vector3.one * .32f;
        var target = go.AddComponent<SupplyTarget>();
        target.IsDrop = true;
        target.itemId = id;
        return target;
    }

    public override string Prompt(MarketAdventure p)
    {
        switch (kind)
        {
            case SupplyKind.Pickup:
            case SupplyKind.Resource:
                if(itemId == "shard" && p.Story && p.Story.book.Find(storyNode) is StoryBook.Shard entry)
                    return p.T(entry.lt,entry.en);
                var item = p.Supplies.Bag.Catalog.Find(itemId);
                return (kind == SupplyKind.Pickup ? p.T("Paimti", "Pick up") : p.T("Rinkti", "Gather")) +
                    " · " + (p.English ? item.en : item.lt);
            case SupplyKind.Witness: return p.T("Kalbėtis su laiškanešiu", "Speak to the courier");
            case SupplyKind.Wait: return p.T("Laukti iki vidurnakčio", "Wait until midnight");
            case SupplyKind.Beacon:
                if(p.Story && p.Story.Trail.Gift is HeavyGift gift && gift.Carrying)
                    return p.T("Pristatyti dovaną","Deliver the gift");
                return p.T("Įstatyti šukes į kelrodį", "Place shards in the beacon");
            case SupplyKind.Container: return p.T("Atverti skrynią", "Open chest");
            case SupplyKind.Door: return Activated ? p.T("Uždaryti duris", "Close door") : p.T("Atidaryti duris", "Open door");
            case SupplyKind.Mechanism when p.Story && storyNode == "dial": return p.T("Pasukti mėnulio diską", "Turn the moon dial");
            case SupplyKind.Mechanism when p.Story && storyNode == "sun-dial": return p.T("Pasukti saulės diską", "Turn the sun dial");
            case SupplyKind.Mechanism: return p.T("Perjungti vartų svirtį", "Toggle gate lever");
            case SupplyKind.Bed: return p.T("Pailsėti trobelėje", "Rest in the cabin");
            case SupplyKind.Letter: return p.T("Skaityti laišką", "Read letter");
            default: return Activated ? p.T("Gesinti · Shift+E malkos", "Extinguish · Shift+E fuel") : p.T("Užkurti laužą", "Light campfire");
        }
    }

    public override void Interact(MarketAdventure p)
    {
        if (p.Story && p.Story.State != JourneyState.Playing) return;
        if (!ProximityTarget.Reachable(p.transform, this, Range)) return;
        if(p.Story && !string.IsNullOrEmpty(unlockEvent) && !p.Story.HasEvent(unlockEvent))
        {
            p.Notify(p.T(lockedLt,lockedEn));
            return;
        }
        var supplies = p.Supplies;
        var bag = supplies.Bag;
        var balance = supplies.Winter.Balance;
        switch (kind)
        {
            case SupplyKind.Pickup:
            case SupplyKind.Resource:
                if(itemId == "shard" && p.Story)
                {
                    if(p.Story.Collect(storyNode)) { quantity=0; gameObject.SetActive(false); }
                    return;
                }
                int take = kind == SupplyKind.Pickup ? quantity : Mathf.Min(Mathf.CeilToInt(quantity / (float)supplies.Winter.Rules.woodCost), supplies.Tool == "axe" ? balance.axeGather : balance.handGather);
                if (quantity <= 0) return;
                if (!bag.Add(itemId, take)) { p.Notify(p.T("Krepšyje netelpa.", "Bag is full.")); return; }
                int cost = kind == SupplyKind.Resource ? supplies.Winter.Rules.woodCost : 1;
                quantity = Mathf.Max(0, quantity - take * cost);
                if (kind == SupplyKind.Resource && itemId == "wood" && bag.Count("wood") == take)
                    p.Notify(p.T(string.IsNullOrEmpty(firstGatherLt) ? "Su degtuku užkurk židinį trobelėje už turgaus įėjimo." : firstGatherLt, string.IsNullOrEmpty(firstGatherEn) ? "Take a match to the cabin beyond the market entrance." : firstGatherEn));
                if (quantity == 0) gameObject.SetActive(false);
                break;
            case SupplyKind.Door: ToggleDoor(); break;
            case SupplyKind.Wait:
                if(p.Story)
                {
                    float rate = balance.gameMinutesPerSecond * supplies.Winter.Rules.clock;
                    if(rate > 0) supplies.Winter.Simulate(supplies.Winter.Vitals.MinutesLeft/rate+.1f,false,true);
                    p.Story.CheckEnd();
                }
                break;
            case SupplyKind.Beacon:
                if(p.Story && p.Story.Trail.Gift is HeavyGift gift && !gift.Delivered)
                {
                    if(!gift.Deliver(this))
                    {
                        p.Notify(p.T("Gauk dovaną iš kalno sargo.","Get the gift from the mountain keeper."));
                        break;
                    }
                    if(!p.Story.FinaleOpen)
                    {
                        p.Notify(p.T("Dovana pristatyta! Surink likusias šukes.","Gift delivered! Find the remaining shards."));
                        break;
                    }
                }
                if(p.Story && !p.Story.Finish()) p.Notify(p.T("Reikia visų 12 šukių.", "Gather all 12 shards."));
                break;
            case SupplyKind.Mechanism:
                if(p.Story && storyNode == "sun-dial")
                {
                    supplies.Winter.Simulate(p.Story.book.searchSeconds,false,false);
                    p.Notify(p.T("Saulės ženklas užgeso.", "The sun rune went dark."));
                    break;
                }
                if(p.Story && storyNode == "dial" && !p.Story.HasEvent("letter"))
                { p.Notify(p.T("Ant disko trūksta užrašo. Surask laišką.", "The dial inscription is missing. Find the letter.")); break; }
                if(p.Story) p.Story.Record(storyNode);
                if (linkedDoor) linkedDoor.ToggleDoor();
                Activated = !Activated;
                transform.localRotation = closed * Quaternion.Euler(0, 0, Activated ? 40 : 0);
                break;
            case SupplyKind.Container:
                if (Storage == null)
                {
                    Storage = new ItemStore(bag.Catalog, 32, 80000);
                    if (contents != null) foreach (var stack in contents) Storage.Add(stack.id, stack.count);
                }
                p.OpenChest(this);
                break;
            case SupplyKind.Witness:
            case SupplyKind.Letter:
                if(p.Story) p.Story.Record(storyNode);
                p.ReadLetter(p.T(letterLt, letterEn), kind == SupplyKind.Witness); break;
            case SupplyKind.Bed:
                if (supplies.Winter.Vitals.Fatigue <= 0) { p.Notify(p.T("Jau pailsėjai.", "Already rested.")); return; }
                supplies.Winter.Simulate(supplies.Winter.Balance.restSeconds, false, true);
                p.Notify(p.T("Poilsis baigtas.", "Rest completed."));
                break;
            case SupplyKind.Fire:
                if (!Activated)
                {
                    if (bag.Count("wood") < balance.ignitionWood || bag.Count("matches") < balance.ignitionMatches)
                    { p.Notify(p.T("Reikia malkų ir degtuko.", "Requires firewood and a match.")); return; }
                    bag.Remove("wood", balance.ignitionWood);
                    bag.Remove("matches", balance.ignitionMatches);
                }
                FuelLeft = Activated ? 0 : supplies.Winter.Balance.fuelSeconds;
                SetFire(!Activated);
                if(Activated && p.Story) p.Story.Record(storyNode);
                break;
        }
    }

    private void ToggleDoor()
    {
        Activated = !Activated;
        transform.localRotation = closed * Quaternion.Euler(0, Activated ? 90 : 0, 0);
    }
}
