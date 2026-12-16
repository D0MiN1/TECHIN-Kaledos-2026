using System;
using UnityEngine;

public sealed class InventoryGridView
{
    private const float Cell = 48;
    private static readonly Vector2 BagOrigin = new(25, 117), ChestOrigin = new(252, 117);
    private static readonly Color Slate = new(.105f,.17f,.26f), CellColor = new(.067f,.11f,.195f);
    private static readonly Color[] Tints = {
        new(.32f,.25f,.19f), new(.21f,.30f,.27f), new(.20f,.27f,.32f), new(.25f,.29f,.22f), new(.23f,.27f,.37f)
    };
    private ItemStore selected;
    private int index;
    private bool held, dragging, rotated;
    private Vector2 press;
    private Vector2Int grip;

    public void Clear() { selected = null; held = dragging = false; }

    public bool Draw(MarketAdventure player, ItemStore chest, string notice, Action<Rect> gifts)
    {
        const float width = 664, height = 462;
        var bag = player.Supplies.Bag;
        if (selected != null && ((selected != bag && selected != chest) || index >= selected.StackCount)) Clear();
        float scale = Mathf.Min((Screen.width - 8f) / width, (Screen.height - 8f) / height, 1.35f);
        var previous = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width-width*scale)/2, (Screen.height-height*scale)/2, 0),
            Quaternion.identity, new Vector3(scale,scale,1));
        try
        {
            WinterUI.Fill(new Rect(0,0,width,height), WinterUI.Pine);
            WinterUI.Fill(new Rect(0,0,width,3), WinterUI.Gold);
            GUI.Label(new Rect(24,12,395,42), player.T("Inventorius","Inventory"), WinterUI.Title);
            GUI.Label(new Rect(25,56,385,24), player.T("Žvaigždės šukės","Star shards") + $"   {bag.Count("shard")} / 12", WinterUI.Kicker);
            bool close = GUI.Button(new Rect(width-114,20,90,30),player.T("Uždaryti","Close"),WinterUI.Button);
            Grid(player, bag, BagOrigin, player.T("Krepšys","Bag"));
            if (chest != null) Grid(player, chest, ChestOrigin, player.T("Skrynia","Chest"));
            else gifts(new Rect(ChestOrigin.x, 92, 370, 23));
            Handle(player, bag, chest);
            WinterUI.Fill(new Rect(24,322,width-48,1), Slate);
            if (selected != null) Details(player, bag, chest);
            GUI.Label(new Rect(24,423,width-48,32),string.IsNullOrEmpty(notice)
                ? player.T("Tempk daiktą pele   ·   R pasukti   ·   Esc uždaryti",
                           "Drag to place   ·   R to rotate   ·   Esc to close") : notice, WinterUI.Body);
            if (dragging && selected != null) Ghost(player, bag, chest);
            return close;
        }
        finally { GUI.matrix = previous; }
    }

    private void Grid(MarketAdventure p, ItemStore store, Vector2 origin, string name)
    {
        GUI.Label(new Rect(origin.x,origin.y-31,store.Columns*Cell,27),
            $"{name}   {store.Weight/1000f:0.#} / {store.Capacity/1000f:0.#} kg", WinterUI.Body);
        for (int i = 0; i < store.Slots; i++)
            WinterUI.Fill(new Rect(origin.x + i % store.Columns * Cell, origin.y + i / store.Columns * Cell,
                Cell-1, Cell-1), CellColor);
        for (int i = 0; i < store.StackCount; i++)
        {
            var s = store[i];
            var bounds = store.Bounds(s);
            var area = Tile(origin,bounds);
            var item = store.Catalog.Find(s.id);
            bool active = selected == store && i == index;
            WinterUI.Fill(area,active ? WinterUI.Gold : Slate);
            WinterUI.Fill(new Rect(area.x+1,area.y+1,area.width-2,area.height-2),Tints[(int)item.category]);
            Icon(area,item,s.rotated);
            if (s.count > 1)
            {
                var tag = new Rect(area.xMax-24,area.yMax-18,23,17);
                WinterUI.Fill(tag, WinterUI.Pine);
                GUI.Label(tag, s.count.ToString(), WinterUI.Kicker);
            }
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && area.Contains(Event.current.mousePosition))
            {
                selected = store; index = i; held = true; dragging = false; rotated = s.rotated;
                press = Event.current.mousePosition;
                grip = Vector2Int.FloorToInt((press-area.position)/Cell);
                Event.current.Use();
            }
        }
    }

    private static Rect Tile(Vector2 origin, RectInt b) =>
        new(origin.x+b.x*Cell,origin.y+b.y*Cell,b.width*Cell-1,b.height*Cell-1);

    private static void Icon(Rect area, ItemSpec item, bool turn)
    {
        var matrix = GUI.matrix;
        if (turn)
        {
            GUIUtility.RotateAroundPivot(90, area.center);
            var center = area.center;
            area.size = new Vector2(area.height,area.width);
            area.center = center;
        }
        GUI.DrawTexture(area,item.icon,ScaleMode.StretchToFill,true);
        GUI.matrix = matrix;
    }

    private ItemStore Destination(ItemStore bag, ItemStore chest, out Vector2 origin, out Vector2Int cell)
    {
        var mouse = Event.current.mousePosition;
        bool onChest = chest != null && mouse.x >= ChestOrigin.x;
        origin = onChest ? ChestOrigin : BagOrigin;
        var target = onChest ? chest : bag;
        var pointer = Vector2Int.FloorToInt((mouse-origin)/Cell);
        cell = pointer-grip;
        return pointer.x >= 0 && pointer.y >= 0 && pointer.x < target.Columns && pointer.y < target.Rows ? target : null;
    }

    private void Handle(MarketAdventure player, ItemStore bag, ItemStore chest)
    {
        if (selected == null) return;
        var e = Event.current;
        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.R)
        {
            var s = selected[index];
            if (held)
            {
                var bounds = selected.Bounds(new ItemStack(s.id,s.count) { rotated = rotated });
                grip = new Vector2Int(bounds.height-1-grip.y,grip.x);
                rotated = !rotated;
                dragging = true;
            }
            else if (!selected.Place(index,selected,s.x,s.y,!s.rotated)) player.Notify(player.T("Netelpa.","No room."));
            e.Use();
        }
        if (held && e.type == EventType.MouseDrag)
        {
            dragging |= (e.mousePosition-press).sqrMagnitude > 9;
            e.Use();
        }
        if (!held || e.type != EventType.MouseUp || e.button != 0) return;
        if (dragging)
        {
            var target = Destination(bag,chest,out _,out var cell);
            if (target != null && CanMove(bag,target) && selected.Place(index,target,cell.x,cell.y,rotated))
            {
                player.Supplies.ReconcileEquipment();
                Clear();
            }
            else if (target != null) player.Notify(player.T("Čia netelpa.","Cannot place here."));
        }
        held = dragging = false;
        e.Use();
    }

    private bool CanMove(ItemStore bag, ItemStore to) =>
        selected != bag || to == bag || selected.Catalog.Find(selected[index].id).category != ItemCategory.Quest;

    private void Ghost(MarketAdventure player, ItemStore bag, ItemStore chest)
    {
        var target = Destination(bag,chest,out var origin,out var cell);
        if (target == null) return;
        var s = selected[index];
        s.x = cell.x; s.y = cell.y; s.rotated = rotated;
        var area = Tile(origin,selected.Bounds(s));
        bool fits = CanMove(bag,target) && selected.Place(index,target,s.x,s.y,rotated,true);
        WinterUI.Fill(area,fits ? new Color(.37f,.72f,.52f,.8f) : new Color(.73f,.29f,.23f,.8f));
        Icon(area,selected.Catalog.Find(s.id),rotated);
    }

    private void Details(MarketAdventure p, ItemStore bag, ItemStore chest)
    {
        var s = selected[index];
        var item = selected.Catalog.Find(s.id);
        bool equipped = p.Supplies.Tool == s.id || p.Supplies.Clothing == s.id;
        GUI.Label(new Rect(24,330,620,30), (p.English ? item.en : item.lt) +
            $"   × {s.count}     {s.count*item.grams/1000f:0.###} kg     {item.width} × {item.height}" +
            (equipped ? p.T("   [naudojama]","   [equipped]") : ""), WinterUI.Body);
        float x = 24;
        bool Button(string label)
        {
            var rect = new Rect(x,369,142,36);
            x += 150;
            return GUI.Button(rect,label,WinterUI.Button);
        }
        var dest = selected == bag ? chest : bag;
        if (dest != null && CanMove(bag,dest) && Button(selected == bag ? p.T("Įdėti 1","Store 1") : p.T("Paimti 1","Take 1")))
        {
            if (dest.Add(s.id,1)) { selected.RemoveAt(index,1); p.Supplies.ReconcileEquipment(); Clear(); }
            else p.Notify(p.T("Netelpa.","No room."));
            return;
        }
        if (selected != bag) return;
        if (item.action != ItemAction.None && Button(p.T("Naudoti","Use")))
        {
            if (!p.Supplies.Use(s.id,index)) p.Notify(p.T("Dabar nepavyko panaudoti.","Cannot use this now."));
            Clear();
            return;
        }
        if (item.category != ItemCategory.Quest && Button(p.T("Išmesti 1","Drop 1")))
        { p.Supplies.Drop(s.id,index); Clear(); }
    }
}
