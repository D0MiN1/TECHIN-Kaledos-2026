using UnityEngine;

public enum SupplyKind { Pickup, Resource, Container, Door, Mechanism, Letter, Fire, Bed }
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

    public static SupplyTarget CreateDrop(Vector3 position, string id)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Dropped " + id;
        go.GetComponent<Collider>().isTrigger = true;
        go.transform.position = position;
        go.transform.localScale = Vector3.one * .32f;
        var target = go.AddComponent<SupplyTarget>();
        target.itemId = id;
        return target;
    }

    public override string Prompt(MarketAdventure p)
    {
        switch (kind)
        {
            case SupplyKind.Pickup:
            case SupplyKind.Resource:
                var item = p.Supplies.Bag.Catalog.Find(itemId);
                return (kind == SupplyKind.Pickup ? p.T("Paimti", "Pick up") : p.T("Rinkti", "Gather")) +
                    " · " + (p.English ? item.en : item.lt);
            case SupplyKind.Container: return p.T("Atverti skrynią", "Open chest");
            case SupplyKind.Door: return Activated ? p.T("Uždaryti duris", "Close door") : p.T("Atidaryti duris", "Open door");
            case SupplyKind.Mechanism: return p.T("Perjungti vartų svirtį", "Toggle gate lever");
            case SupplyKind.Bed: return p.T("Pailsėti trobelėje", "Rest in the cabin");
            case SupplyKind.Letter: return p.T("Skaityti laišką", "Read letter");
            default: return Activated ? p.T("Gesinti · Shift+E malkos", "Extinguish · Shift+E fuel") : p.T("Užkurti laužą", "Light campfire");
        }
    }

    public override void Interact(MarketAdventure p)
    {
        if (!ProximityTarget.Reachable(p.transform, this, Range)) return;
        var supplies = p.Supplies;
        var bag = supplies.Bag;
        var balance = supplies.Winter.Balance;
        switch (kind)
        {
            case SupplyKind.Pickup:
            case SupplyKind.Resource:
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
            case SupplyKind.Mechanism:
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
            case SupplyKind.Letter: p.ReadLetter(p.T(letterLt, letterEn)); break;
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
                break;
        }
    }

    private void ToggleDoor()
    {
        Activated = !Activated;
        transform.localRotation = closed * Quaternion.Euler(0, Activated ? 90 : 0, 0);
    }
}
