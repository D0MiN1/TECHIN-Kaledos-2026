using UnityEngine;

public enum SupplyKind { Pickup, Resource, Container, Door, Mechanism, Letter, Fire, Witness = 8, Beacon, Wait }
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
    public void RestoreStoryNode(int remaining, bool active, bool switched)
    {
        quantity = remaining;
        if(kind == SupplyKind.Fire) SetFire(switched);
        if(kind == SupplyKind.Door && TryGetComponent<ChaletDoor>(out var door))
        {
            Activated=switched;
            door.Snap(switched);
        }
        if(kind == SupplyKind.Mechanism)
        {
            Activated=switched;
            if(TryGetComponent<CelestialDial>(out var dial)) dial.Restore(Activated);
        }
        gameObject.SetActive(active);
    }
    public string firstGatherLt, firstGatherEn;
    [Min(1)] public int quantity = 1;
    public ItemStack[] contents;
    public SupplyTarget linkedDoor;
    [TextArea] public string letterLt, letterEn;
    public ItemStore Storage { get; private set; }
    public bool Activated { get; private set; }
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
            case SupplyKind.Mechanism when p.Story && (storyNode=="dial" || storyNode=="sun-dial") && p.Story.HasEvent("dial"):
                return p.T("Archyvo vartai atverti","Archive gate open");
            case SupplyKind.Mechanism when p.Story && storyNode == "dial": return p.T("Pasukti mėnulio diską", "Turn the moon dial");
            case SupplyKind.Mechanism when p.Story && storyNode == "sun-dial": return p.T("Pasukti saulės diską", "Turn the sun dial");
            case SupplyKind.Mechanism: return p.T("Perjungti vartų svirtį", "Toggle gate lever");
            case SupplyKind.Letter: return p.T("Skaityti laišką", "Read letter");
            default: return Activated ? p.T("Užgesinti", "Extinguish") : p.T("Užkurti laužą", "Light campfire");
        }
    }

    public override void Interact(MarketAdventure p)
    {
        if (p.Story && p.Story.State != JourneyState.Playing) return;
        if (!ProximityTarget.Reachable(p.transform, this, Range)) return;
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
            case SupplyKind.Door:
                if (TryGetComponent<ChaletDoor>(out var door)) door.Slide(this, p);
                else ToggleDoor();
                break;
            case SupplyKind.Wait:
                if(p.Story)
                {
                    float rate = balance.gameMinutesPerSecond * supplies.Winter.Rules.clock;
                    if(rate > 0) supplies.Winter.Simulate(supplies.Winter.Vitals.MinutesLeft/rate+.1f);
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
                if(p.Story && (storyNode=="sun-dial" || storyNode=="dial"))
                {
                    if(p.Story.HasEvent("dial"))
                    {
                        p.Notify(p.T("Šukės ieškok už šiaurinės arkos.","Look for the shard beyond the northern arch."));
                        break;
                    }
                    TryGetComponent<CelestialDial>(out var dial);
                    if(dial && dial.Turning) break;
                    if(storyNode=="sun-dial")
                    {
                        if(dial) dial.Turn(false);
                        supplies.Winter.Simulate(p.Story.book.searchSeconds);
                        p.Notify(p.T("Saulės ženklas užgeso. Patikrink laiško antspaudą.","The sun faded. Check the seal on the letter."));
                        break;
                    }
                    if(!p.Story.HasEvent("letter"))
                    {
                        p.Notify(p.T("Trūksta antspaudo. Perskaityk laišką miestelyje.","Missing seal. Read the letter in the village."));
                        break;
                    }
                    Activated=true;
                    if(dial) dial.Turn(true);
                    p.Story.Record(storyNode);
                    if(linkedDoor) linkedDoor.ToggleDoor();
                    p.Notify(p.T("Pusmėnulis nušvito. Šukė laukia už šiaurinės arkos.","The crescent shines. Find the shard beyond the northern arch."));
                    break;
                }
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
            case SupplyKind.Fire:
                if (!Activated)
                {
                    if (bag.Count("wood") < balance.ignitionWood || bag.Count("matches") < balance.ignitionMatches)
                    { p.Notify(p.T("Reikia malkų ir degtuko.", "Requires firewood and a match.")); return; }
                    bag.Remove("wood", balance.ignitionWood);
                    bag.Remove("matches", balance.ignitionMatches);
                }
                SetFire(!Activated);
                if(Activated && p.Story) p.Story.Record(storyNode);
                break;
        }
    }

    internal void SetSlidingOpen(bool open) => Activated = open;

    private void ToggleDoor()
    {
        Activated = !Activated;
        transform.localRotation = closed * Quaternion.Euler(0, Activated ? 90 : 0, 0);
    }
}
