using UnityEngine;

public sealed class PlayerSupplies : MonoBehaviour
{
    public ItemStore Bag { get; private set; }
    public string Tool { get; private set; }
    public string Clothing { get; private set; }
    private Light lantern;
    public WinterSession Winter { get; private set; }
    private void Awake()
    {
        Bag = new ItemStore(Resources.Load<ItemCatalog>("WinterItems"), 16, 18000);
        Winter = new WinterSession(this, Resources.Load<WinterBalance>("WinterBalance"));
    }
    private void OnDestroy() => Winter?.Dispose();

    public bool Use(string id, int index = -1)
    {
        var item = Bag.Catalog.Find(id);
        if (item == null || Bag.Count(id) == 0 || !Matches(index, id)) return false;
        switch (item.action)
        {
            case ItemAction.Eat:
            case ItemAction.Drink:
            case ItemAction.Heal:
                if (!Winter.Vitals.CanUse(item.action) || !RemoveOne(id, index)) return false;
                Winter.Vitals.Consume(item.action, Winter.Balance);
                return true;
            case ItemAction.Equip:
                if (item.category == ItemCategory.Clothing) Clothing = Clothing == id ? null : id;
                else Tool = Tool == id ? null : id;
                return true;
            case ItemAction.Light:
                if (lantern && lantern.enabled) { lantern.enabled = false; return true; }
                if (!Bag.Remove("battery", 1)) return false;
                if (!lantern)
                {
                    var holder = new GameObject("Hand lantern");
                    holder.transform.SetParent(transform, false);
                    holder.transform.localPosition = new Vector3(.35f, 1.2f, .4f);
                    lantern = holder.AddComponent<Light>();
                    lantern.color = new Color(1,.8f,.45f);
                    lantern.range = 7;
                    lantern.intensity = 3;
                }
                lantern.enabled = true;
                return true;
            default: return false;
        }
    }

    public void LoadEquipment(string tool, string clothing)
    {
        Tool = tool;
        Clothing = clothing;
        ReconcileEquipment();
    }

    public void ReconcileEquipment()
    {
        if (Tool != null && Bag.Count(Tool) == 0) Tool = null;
        if (Clothing != null && Bag.Count(Clothing) == 0) Clothing = null;
        if (lantern && Bag.Count("lantern") == 0) lantern.enabled = false;
    }

    private bool Matches(int index, string id) => index == -1 || (index >= 0 && index < Bag.StackCount && Bag[index].id == id);
    private bool RemoveOne(string id, int index) => index < 0 ? Bag.Remove(id, 1) : Bag.RemoveAt(index, 1);

    public bool Drop(string id, int index = -1)
    {
        if (!Matches(index, id) || Bag.Count(id) == 0 || Bag.Catalog.Find(id).category == ItemCategory.Quest) return false;
        var pickup = SupplyTarget.CreateDrop(transform.position + Vector3.up * .25f, id);
        if (!RemoveOne(id, index)) { Destroy(pickup.gameObject); return false; }
        ReconcileEquipment();
        return true;
    }
}
