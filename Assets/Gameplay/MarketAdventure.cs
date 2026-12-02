using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-50)]
public sealed class MarketAdventure : MonoBehaviour
{
    private enum Page { World, Menu, Bag, Skills, Talk, Chest, Letter }
    private const string SaveKey = "TECHIN.WinterMarket.v1";
    private static readonly string[] EnglishSkills = { "Perception", "Dexterity", "Persuasion" };
    private static readonly string[] EnglishShops = { "Bakery", "Woodwork", "Wool Shop", "Tea House", "Candle Studio", "Toy Stall", "Tree Ornaments", "Christmas Post" };
    private static readonly string[] EnglishItems = { "Cinnamon gingerbread", "Wooden horse", "Wool scarf", "Winter tea", "Beeswax candle", "Spinning top", "Tree star", "Holiday postcard" };
    private static readonly string[] EnglishRequests = { "Can you find the cinnamon gingerbread?", "Could you fix this wooden horse’s wheel?", "Will you help me negotiate a scarf order?", "Can you spot the star anise among the spices?", "Can you centre this candle wick?", "Could you persuade a customer to try the spinning top?", "Can you spot the cracked ornament?", "Can you tie this parcel securely for its journey?" };
    public bool English { get; private set; }
    public string T(string lt, string en) => English ? en : lt;
    private string Shop(int id) => T(MarketVendor.Shops[id], EnglishShops[id]);
    private string Item(int id) => T(MarketVendor.Items[id], EnglishItems[id]);
    private string Skill(int id) => T(SkillNames[id], EnglishSkills[id]);
    private const string LanguageKey = "TECHIN.Language";
    private void SetLanguage(bool english)
    {
        English = english;
        PlayerPrefs.SetInt(LanguageKey, english ? 1 : 0);
        PlayerPrefs.Save();
        RefreshSigns();
    }

    private void RefreshSigns()
    {
        foreach (var vendor in vendors)
        {
            var lettering = vendor.transform.parent.Find("Shop lettering");
            if (lettering && lettering.TryGetComponent<TextMesh>(out var sign))
                sign.text = Shop(vendor.stallId);
        }
    }

    private static readonly string[] SkillNames = { "Pastabumas", "Vikrumas", "Įtaiga" };
    [System.Serializable]
    private class Progress
    {
        public int completed;
        public int[] ranks = { 1, 1, 1 };
        public int points;
    }

    private Progress progress;
    private MarketVendor[] vendors;
    private MarketVendor speaker;
    private WorldTarget nearby;
    private SupplyTarget chest;
    private string letter, notice;
    private float noticeUntil;
    public PlayerSupplies Supplies { get; private set; }
    public void Notify(string message) { notice = message; noticeUntil = Time.unscaledTime + 3; }
    public void Talk(MarketVendor vendor) { speaker = vendor; result = ""; Switch(Page.Talk); }
    public void OpenChest(SupplyTarget source) { chest = source; Switch(Page.Chest); }
    public void ReadLetter(string text) { letter = text; Switch(Page.Letter); }
    private Page page;
    private readonly MarketDie rollDie = new MarketDie();
    private void OnDestroy() => rollDie.Dispose();
    private string result;
    private Vector2 scroll;
    private readonly WinterHud winterHud = new();
    private ExplorerStamina stamina;
    private void Start() => stamina = GetComponent<ExplorerStamina>();
    public bool BlocksMovement => page != Page.World || Supplies.Winter.Vitals.Ended;
    private int resumeFrame = -1;
    public bool BlocksInput => BlocksMovement || resumeFrame == Time.frameCount;

    private void Awake()
    {
        Supplies = GetComponent<PlayerSupplies>() ?? gameObject.AddComponent<PlayerSupplies>();
        vendors = FindObjectsByType<MarketVendor>(FindObjectsInactive.Exclude);
        English = PlayerPrefs.GetInt(LanguageKey, 0) == 1;
        RefreshSigns();
        progress = JsonUtility.FromJson<Progress>(PlayerPrefs.GetString(SaveKey, "{}"));
        if (progress == null || progress.ranks == null || progress.ranks.Length != 3)
            progress = new Progress();
    }

    private void Update()
    {
        if (Supplies.Winter.Vitals.Ended) return;
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.escapeKey.wasPressedThisFrame) { Switch(page == Page.World ? Page.Menu : Page.World); return; }
        if (kb.iKey.wasPressedThisFrame) { Switch(page == Page.Bag ? Page.World : Page.Bag); return; }
        if (kb.kKey.wasPressedThisFrame) { Switch(page == Page.Skills ? Page.World : Page.Skills); return; }
        if (page != Page.World) return;

        var candidate = ProximityTarget.Nearest(transform, WorldTarget.Active, Supplies.Winter.InteractionRange);
        if (candidate != nearby)
        {
            if (nearby) nearby.SetHighlighted(false);
            nearby = candidate;
            if (nearby) nearby.SetHighlighted(true);
        }
        if (nearby != null && kb.eKey.wasPressedThisFrame)
        {
            if (kb.leftShiftKey.isPressed && nearby is SupplyTarget fire && fire.kind == SupplyKind.Fire && fire.Activated)
            {
                if (!fire.Refuel(Supplies)) Notify(T("Reikia malkų arba laužavietė jau pilna.", "Needs wood or the fire is full."));
            }
            else nearby.Interact(this);
        }
    }

    private readonly InventoryGridView grid = new InventoryGridView();
    private void Switch(Page next)
    {
        grid.Clear();
        page = next;
        scroll = Vector2.zero;
        if (next == Page.World) resumeFrame = Time.frameCount;
    }

    private bool Completed(int id) => (progress.completed & (1 << id)) != 0;
    private void Save()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(progress));
        PlayerPrefs.Save();
    }

    private void Roll()
    {
        int id = speaker.stallId;
        if (Completed(id) || !string.IsNullOrEmpty(result)) return;
        int skill = MarketVendor.Skills[id];
        int die = Random.Range(1, 21);
        rollDie.Start(die);
        int bonus = progress.ranks[skill];
        bool success = die + bonus >= speaker.Difficulty;
        result = T("Metimas", "Roll") + $"   {die} + {bonus} = {die + bonus}    /    DC {speaker.Difficulty}\n";
        if (!success) { result += T("Nepavyko. Pasikalbėk dar kartą ir bandyk iš naujo.", "Missed the target. Speak to me again to retry."); return; }
        progress.completed |= 1 << id;
        progress.points++;
        Save();
        result += T("Pavyko! Gavai: ", "Success! You received: ") + Item(id) + T(". Taip pat pelnei gebėjimo tašką.", ". You also earned a skill point.");
    }

    private void OnGUI()
    {
        WinterUI.Prepare();
        var winter = Supplies.Winter;
        if (winter.Vitals.Ended)
        {
            var cardEnd = new Rect((Screen.width-300)/2f,(Screen.height-110)/2f,300,110);
            WinterUI.Fill(cardEnd, WinterUI.Pine);
            GUILayout.BeginArea(cardEnd);
            Body(winter.Vitals.Health <= 0 ? T("Kelionė baigėsi nuo išsekimo.", "You collapsed from exposure or exhaustion.") :
                Supplies.Bag.Count("shard") >= 12 ? T("Žvaigždė atkurta!", "The star is restored!") :
                T("Išmušė Kūčių vidurnaktis.", "Christmas Eve midnight has arrived."));
            if (Action(T("Pradėti iš naujo", "Start again")))
            {
                var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
#if UNITY_EDITOR
                if (scene.buildIndex < 0)
                    UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path,
                        new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
                else
#endif
                    UnityEngine.SceneManagement.SceneManager.LoadScene(scene.buildIndex);
            }
            GUILayout.EndArea();
            return;
        }
        if (page == Page.World)
        {
            winterHud.Draw(winter, stamina ? stamina.Fraction : 1, English);
            if (nearby != null)
                DrawTargetBadge(nearby, "E   " + nearby.Prompt(this));
            if (Time.unscaledTime < noticeUntil) WinterUI.Badge(new Rect(16, 16, 320, 28), notice);
            return;
        }

        Rect screen = new Rect(0, 0, Screen.width, Screen.height);
        WinterUI.Fill(screen, new Color(.02f,.04f,.05f,.52f));
        if (page == Page.Bag || page == Page.Chest)
        {
            var storage = page == Page.Chest && chest && ProximityTarget.Reachable(transform, chest, chest.Range)
                ? chest.Storage : null;
            if (grid.Draw(this, storage, Time.unscaledTime < noticeUntil ? notice : "", DrawGifts)) Switch(Page.World);
            return;
        }
        var card = new Rect(0,0,Mathf.Min(504,screen.width - 12),Mathf.Min(395,screen.height - 12));
        card.center = screen.center;
        WinterUI.Fill(card, WinterUI.Pine);
        WinterUI.Fill(new Rect(card.x,card.y,card.width,3), WinterUI.Gold);
        var inset = new Rect(card.x+18,card.y+10,card.width-36,card.height-20);
        GUILayout.BeginArea(inset);
        GUILayout.Label(page == Page.Talk ? Shop(speaker.stallId) : "TECHIN  /  2026", WinterUI.Kicker);
        string title = page == Page.Menu ? T("Kalėdų miestelis","Christmas Village") :
            page == Page.Bag ? T("Inventorius","Inventory") :
            page == Page.Chest ? T("Skrynia", "Chest") : page == Page.Letter ? T("Laiškas", "Letter") :
            page == Page.Skills ? T("Gebėjimai","Skills") : MarketVendor.Names[speaker.stallId];
        GUILayout.Label(title, WinterUI.Title);
        scroll = GUILayout.BeginScrollView(scroll);
        if (page == Page.Menu)
        {
            Body(T("Iki Kūčių vidurnakčio surink 12 Grinčo sudaužytos kelrodės žvaigždės šukių.", "Recover the 12 shards of the guiding star the Grinch shattered before Christmas Eve midnight."));
            GUILayout.Label(T("Sudėtingumas", "Difficulty"), WinterUI.Kicker);
            GUILayout.BeginHorizontal();
            for (int i = 0; i < 3; i++)
            {
                var mode = (WinterMode)i;
                string label = i == 0 ? "Story" : i == 1 ? "Survival" : "Hardcore";
                if (GUILayout.Button(label, winter.Mode == mode ? WinterUI.Selected : WinterUI.Button)) winter.Mode = mode;
            }
            GUILayout.EndHorizontal();
            if (Action(T("Inventorius     [I]","Inventory     [I]"))) Switch(Page.Bag);
            if (Action(T("Gebėjimai     [K]","Skills     [K]"))) Switch(Page.Skills);
            GUILayout.Space(8);
            GUILayout.Label(T("KALBA  /  LANGUAGE","LANGUAGE  /  KALBA"), WinterUI.Kicker);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Lietuvių", English ? WinterUI.Button : WinterUI.Selected)) SetLanguage(false);
            if (GUILayout.Button("English", English ? WinterUI.Selected : WinterUI.Button)) SetLanguage(true);
            GUILayout.EndHorizontal();
        }
        else if (page == Page.Letter) Body(letter);
        else if (page == Page.Skills)
        {
            Body(T("Laisvi taškai: ","Available points: ") + progress.points);
            Body(T("Patikra pavyksta, kai d20 ir gebėjimo priedo suma pasiekia sunkumą.","Meet or exceed the difficulty with a d20 roll plus your skill bonus."));
            for(int i=0;i<3;i++)
            {
                GUILayout.BeginHorizontal();
                Body(Skill(i) + "     +" + progress.ranks[i]);
                if(progress.points>0 && Action(T("Kelti +1","Upgrade +1")))
                { progress.ranks[i]++; progress.points--; Save(); }
                GUILayout.EndHorizontal();
            }
        }
        else
        {
            int id = speaker.stallId;
            if (!string.IsNullOrEmpty(result))
            {
                Rect tray = GUILayoutUtility.GetRect(100, 100, GUILayout.ExpandWidth(true));
                rollDie.Draw(new Rect(tray.center.x-50, tray.y, 100, 100));
                Body(rollDie.Rolling ? T("Ridenama…", "Rolling…") : result);
            }
            else if (Completed(id)) Body(T("Ačiū už pagalbą! Mano dovana jau tavo krepšyje.","Thanks for your help! My gift is already in your bag."));
            else
            {
                int skill = MarketVendor.Skills[id];
                Body(T(MarketVendor.Requests[id], EnglishRequests[id]));
                Body(Skill(skill) + "   +" + progress.ranks[skill] + "     /     " + T("Sunkumas ","Difficulty ") + speaker.Difficulty);
                Body(T("Atlygis: ","Reward: ") + Item(id));
                if (Action(T("Ridenti d20","Roll d20"))) Roll();
            }
        }
        GUILayout.EndScrollView();
        if (Action(T("Grįžti į aikštę     [Esc]","Return to the square     [Esc]"))) Switch(Page.World);
        GUILayout.EndArea();
    }

    private void DrawGifts(Rect area)
    {
        if (progress.completed == 0) return;
        GUI.Label(area, T("Turgaus dovanos", "Market gifts"), WinterUI.Kicker);
        area.y += 25;
        for (int i = 0; i < MarketVendor.Items.Length; i++)
            if (Completed(i))
            {
                GUI.Label(area, Item(i), WinterUI.Body);
                area.y += 21;
            }
    }
    private static void DrawTargetBadge(WorldTarget vendor, string text)
    {
        Vector3 p = Camera.main.WorldToScreenPoint(vendor.Point + Vector3.up * .5f);
        if (p.z <= 0) return;
        var badge = new Rect(Mathf.Clamp(p.x-112,0,Mathf.Max(0,Screen.width-224)), Screen.height-p.y-30,224,28);
        WinterUI.Badge(badge,text);
        WinterUI.Fill(new Rect(badge.center.x-10,badge.yMax,20,3),WinterUI.Gold);
    }
    private static void Body(string text) => GUILayout.Label(text, WinterUI.Body);
    private static bool Action(string text) => GUILayout.Button(text, WinterUI.Button);
}




