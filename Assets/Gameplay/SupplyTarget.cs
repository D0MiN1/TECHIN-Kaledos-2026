using UnityEngine;

public enum SupplyKind { Pickup, Resource, Container, Door, Mechanism, Letter, Fire }
public sealed class SupplyTarget : WorldTarget
{
    public SupplyKind kind;
    public string itemId;
    [Min(1)] public int quantity = 1;
    public ItemStack[] contents;
    public SupplyTarget linkedDoor;
    [TextArea] public string letterLt, letterEn;
    public ItemStore Storage { get; private set; }
    public bool Activated { get; private set; }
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
            case SupplyKind.Letter: return p.T("Skaityti laišką", "Read letter");
            default: return Activated ? p.T("Užgesinti laužą", "Put out fire") : p.T("Užkurti laužą", "Light campfire");
        }
    }

    public override void Interact(MarketAdventure p)
    {
        if (!ProximityTarget.Reachable(p.transform, this, Range)) return;
        var supplies = p.Supplies;
        var bag = supplies.Bag;
        switch (kind)
        {
            case SupplyKind.Pickup:
            case SupplyKind.Resource:
                int take = kind == SupplyKind.Pickup ? quantity : Mathf.Min(quantity, supplies.Tool == "axe" ? 2 : 1);
                if (quantity <= 0) return;
                if (!bag.Add(itemId, take)) { p.Notify(p.T("Krepšyje netelpa.", "Bag is full.")); return; }
                quantity -= take;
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
            case SupplyKind.Fire:
                if (!Activated)
                {
                    if (bag.Count("wood") < 1 || bag.Count("matches") < 1)
                    { p.Notify(p.T("Reikia malkų ir degtuko.", "Requires firewood and a match.")); return; }
                    bag.Remove("wood", 1);
                    bag.Remove("matches", 1);
                }
                Activated = !Activated;
                if (transform.childCount > 0) transform.GetChild(0).gameObject.SetActive(Activated);
                break;
        }
    }

    private void ToggleDoor()
    {
        Activated = !Activated;
        transform.localRotation = closed * Quaternion.Euler(0, Activated ? 90 : 0, 0);
    }
}
