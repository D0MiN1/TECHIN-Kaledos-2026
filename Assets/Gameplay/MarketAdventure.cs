using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-50)]
public sealed partial class MarketAdventure : MonoBehaviour
{
    private enum Page { World, Menu, Bag, Skills, Talk, Chest, Letter, Journal, Keepsake }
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
    public StoryCampaign Story { get; private set; }
    public PlayerSupplies Supplies { get; private set; }
    public void Notify(string message) { notice = message; noticeUntil = Time.unscaledTime + 3; }
    public void Talk(MarketVendor vendor) { speaker = vendor; result = ""; Switch(Page.Talk); }
    public void OpenChest(SupplyTarget source) { chest = source; Switch(Page.Chest); }
    private bool dialogue;
    public void ReadLetter(string text, bool spoken = false) { dialogue = spoken; letter = text; Switch(Page.Letter); }
    private Page page;
    private readonly MarketDie rollDie = new MarketDie();
    private void OnDestroy()
    {
        if(night) Destroy(night);
        if(guidingStar) Destroy(guidingStar);
        winterHud.Dispose();
        rollDie.Dispose();
    }
    private string result;
    private Vector2 scroll;
    private readonly WinterHud winterHud = new();
    private void Start() => InitializeMenus();
    public bool BlocksMovement => page != Page.World || Supplies.Winter.Vitals.Ended || (Story && Story.State != JourneyState.Playing);
    private int resumeFrame = -1;
    public bool BlocksInput => BlocksMovement || resumeFrame == Time.frameCount;

    private void Awake()
    {
        Story = GetComponent<StoryCampaign>();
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
        if (Supplies.Winter.Vitals.Ended && (!Story || Story.State!=JourneyState.Victory))
        {
            Story?.CheckEnd();
            BeginDefeat();
            return;
        }
        if (ReadingStory) { ReadInput(); return; }
        if (MenuInput()) return;
        if (Story) { Story.CheckEnd(); if(Story.State is JourneyState.NewGame or JourneyState.Victory or JourneyState.GameOver) return; }
        if (Supplies.Winter.Vitals.Ended) return;
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.escapeKey.wasPressedThisFrame) { Switch(page == Page.World ? Page.Menu : Page.World); return; }
        if (kb.iKey.wasPressedThisFrame) { Switch(page == Page.Bag ? Page.World : Page.Bag); return; }
        if (kb.kKey.wasPressedThisFrame) { Switch(page == Page.Skills ? Page.World : Page.Skills); return; }
        if (page != Page.World) return;

        var lens=Camera.main;
        var candidate = ProximityTarget.Nearest(transform, WorldTarget.Active, Supplies.Winter.InteractionRange,
            lens && !lens.orthographic ? lens : null);
        if (candidate != nearby)
        {
            if (nearby) nearby.SetHighlighted(false);
            nearby = candidate;
            if (nearby) nearby.SetHighlighted(true);
        }
        if (nearby != null && (kb[GameOptions.Current.interact].wasPressedThisFrame || Gamepad.current?.buttonWest.wasPressedThisFrame==true))
        {
            if(TryGetComponent<ExplorerController>(out var actor))
                actor.Reach(nearby is SupplyTarget {kind:SupplyKind.Resource or SupplyKind.Pickup});
            nearby.Interact(this);
        }
    }

    private readonly InventoryGridView grid = new InventoryGridView();
    public void ReturnToWorld() => Switch(Page.World);
    private void Switch(Page next)
    {
        grid.Clear();
        page = next;
        if(Story) Story.Pause(next != Page.World);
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

    static void RestartScene()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
#if UNITY_EDITOR
        if(scene.buildIndex<0)
        {
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path,
                new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
            return;
        }
#endif
        UnityEngine.SceneManagement.SceneManager.LoadScene(scene.buildIndex);
    }

    private void OnGUI()
    {
        WinterUI.Prepare();
        var winter = Supplies.Winter;
        if(ReadingStory) { StorySpread(); return; }
        if(Story && Story.State==JourneyState.NewGame && Story.Trail && Story.Trail.Route)
        {
            TitleScreen();
            return;
        }
        if(GameOptions.Current.counter && fpsAverage>0)
            WinterUI.Badge(new Rect(Screen.width-115,151,105,24),Mathf.RoundToInt(1/fpsAverage)+" FPS");
        if(draft!=null) { Options(); return; }
        if(Story && Story.State==JourneyState.NewGame)
        {
            Home();
            return;
        }
        if (winter.Vitals.Ended || (Story && Story.State == JourneyState.Victory))
        {
            bool restart;
            if(Story && Story.State==JourneyState.Victory)
            {
                var cardEnd = Frame(430,210);
                WinterUI.Fill(cardEnd, WinterUI.Pine);
                GUILayout.BeginArea(cardEnd);
                GUILayout.Label(T("Pergalė","Victory"),WinterUI.Title);
                Body(T("Kelrodis įžiebtas. Rogės vėl ras kelią.", "The beacon is lit. The sleigh can find its way again."));
                restart=Action(T("Pradėti iš naujo","Start again"));
                GUILayout.EndArea();
            }
            else restart=DefeatScreen();
            if (restart) RestartScene();
            return;
        }
        if (page == Page.World)
        {
            var route=Story && Story.Trail ? Story.Trail.Route : null;
            if(route && route.AtlasOpen) return;
            winterHud.DrawDamage(winter.Vitals);
            if(route) route.JourneyHud(notice,noticeUntil-Time.unscaledTime);
            else if(Story)
            {
                var left = Mathf.CeilToInt(winter.Vitals.MinutesLeft);
                WinterUI.Badge(new Rect(Screen.width-255,10,245,30),
                    T("Šukės ", "Shards ") + Story.Count + "/12 · " + left + T(" min iki vidurnakčio"," min to midnight"));
            }
            if(!route) winterHud.Draw(winter, English);
            if (nearby && nearby.isActiveAndEnabled)
                DrawTargetBadge(nearby, GameOptions.Current.interact + "   " + nearby.Prompt(this));
            if (!route && Time.unscaledTime < noticeUntil) WinterUI.Badge(new Rect(16,16,320,28),notice);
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
        var card = new Rect(0,0,Mathf.Min(536,screen.width - 24),Mathf.Min(page==Page.Letter?395:644,screen.height - 24));
        card.center = screen.center;
        WinterUI.Fill(card, WinterUI.Pine);
        WinterUI.Fill(new Rect(card.x,card.y,card.width,3), WinterUI.Gold);
        var inset = new Rect(card.x+18,card.y+10,card.width-36,card.height-20);
        GUILayout.BeginArea(inset);
        GUILayout.Label(page == Page.Talk ? Shop(speaker.stallId) : "TECHIN  /  2026", WinterUI.Kicker);
        string title = page == Page.Journal ? T("Žygio žurnalas","Journey journal") : page == Page.Menu ? (Story && Story.Trail && Story.Trail.Route ? Story.Trail.Route.AreaName : T("Pauzė","Paused")) :
            page == Page.Bag ? T("Inventorius","Inventory") :
            page == Page.Chest ? T("Skrynia", "Chest") : page == Page.Letter ? (dialogue ? T("Laiškanešys","Courier") : T("Laiškas", "Letter")) :
            page == Page.Skills ? T("Gebėjimai","Skills") : MarketVendor.Names[speaker.stallId];
        GUILayout.Label(title, WinterUI.Title);
        scroll = GUILayout.BeginScrollView(scroll);
        if (page == Page.Menu)
        {
            Body(T("Iki Kūčių vidurnakčio surink 12 Grinčo sudaužytos kelrodės žvaigždės šukių.", "Recover the 12 shards of the guiding star the Grinch shattered before Christmas Eve midnight."));
            if(Story)
            {
                if(Action(T("Išsaugoti žygį","Save journey"))) { Notify(Story.SaveCheckpoint() ? T("Žygis išsaugotas.","Journey saved.") : T("Įrašyti nepavyko.","Save failed.")); }
                if(Time.unscaledTime < noticeUntil) Body(notice);
                if(Action(T("Žygio žurnalas    [J]","Journal    [J]"))) Switch(Page.Journal);
                if(Action(T("Į pagrindinį meniu","Main menu"))) RestartScene();
            }
            if(Action(T("Nustatymai","Settings"))) OpenOptions();
            GUILayout.Label(T("Sudėtingumas", "Difficulty"), WinterUI.Kicker);
            GUILayout.BeginHorizontal();
            for (int i = 0; i < 3; i++)
            {
                var mode = (WinterMode)i;
                string label = i == 0 ? T("Istorija","Story") : i == 1 ? T("Nuotykis","Adventure") : T("Sunkus","Hardcore");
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
        else if(page==Page.Journal)
        {
                GUILayout.Label(T("Šukės · ","Shards · ") + Story.Count + "/12",WinterUI.Kicker);
                if(Story.Trail.Clock?.HasPhoto==true && Action(T("Apžiūrėti seną nuotrauką","View old photograph")))
                    Story.Trail.Clock.ShowPhoto();
                if(Story.HasEvent(WinterStory.LetterEvent) && Action(T("Atsiversti Grinčo laišką","Read the Grinch’s letter")))
                    OpenKeepsake(false);
                foreach(var q in Story.book.quests)
                    Body((Story.Complete(q) ? "✓ " : "○ ") + (q.optional ? T("Papildoma · ","Optional · ") : "") + T(q.lt,q.en));
                foreach(var s in Story.book.shards)
                {
                    string condition = s.requiredEvent switch {
                        "letter"=>T("laiškas","letter"), "dial"=>T("laiškas ir diskas","letter and dial"),
                        "courier"=>T("laiškanešys","courier"), "stove"=>T("užkurta krosnelė","stove lit"),
                        "archive"=>T("skaityk archyvo laišką","read archive letter"),
                        "echo.wood"=>T("miško varpas","forest bell"),
                        "echo.lake"=>T("ežero varpas","lake bell"),
                        "echo.brass"=>T("dirbtuvių varpas","workshop bell"),
                        "challenge-05.completed"=>T("atrakink miestelį","unlock the village"),
                        "challenge-06.completed"=>T("pėdsakais pasiek salą","follow the tracks to the island"),
                        "challenge-19.completed"=>T("pataisyk dirbtuvių laikrodį","repair the workshop clock"),
                        "challenge-10.completed"=>Story.Trail.Route?
                            T("11 šukių, žibintas ir nuotrauka","11 shards, lantern and photograph"):
                            T("nubaidyk šikšnosparnius","drive away the bats"),
                        "challenge-12.completed"=>T("įmink sargo mįslę","solve the keeper's riddle"),
                        "challenge-15.completed"=>T("pakartok eglių seką","repeat the tree pattern"), _=>"" };
                    if(Story.Trail.Route) condition+=" · "+Story.Trail.Route.Clue(s.id);
                    Body((Story.HasShard(s.id) ? "✓ " : "○ ") + T(s.lt,s.en) + "  " + condition);
                }
        }
        else if (page == Page.Letter)
        {
            Body(letter);
        }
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
        if (Action(T("Grįžti į žaidimą     [Esc]","Return to game     [Esc]"))) ReturnToWorld();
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
    private void DrawTargetBadge(WorldTarget vendor, string text)
    {
        var lens=Camera.main;
        Vector3 p=lens.WorldToScreenPoint(vendor.Point + Vector3.up * vendor.promptHeight);
        if (p.z <= 0) return;
        float width=Mathf.Min(Screen.width-24,Mathf.Clamp(54+text.Length*8,214,412));
        float bottom=Screen.height-116;
        float y=Mathf.Clamp(Screen.height-p.y-38,96,Mathf.Max(96,bottom));
        var badge=new Rect(Mathf.Clamp(p.x-width/2,12,Screen.width-width-12),y,width,34);
        // Keep prompts for nearby targets above the traveller's hat, including on narrow screens.
        var hat=lens.WorldToScreenPoint(transform.position+Vector3.up*2.12f);
        float margin=Mathf.Clamp(Screen.height*.09f,36,128);
        if(hat.z>0 && badge.xMin<hat.x+margin && badge.xMax>hat.x-margin)
            badge.y=Mathf.Max(82,Mathf.Min(badge.y,Screen.height-hat.y-badge.height-12));
        WinterUI.Badge(badge,text);
        WinterUI.Fill(new Rect(badge.center.x-10,badge.yMax,20,3),WinterUI.Gold);
    }
    private static void Body(string text) => GUILayout.Label(text, WinterUI.Body);
    private static bool Action(string text) => GUILayout.Button(text, WinterUI.Button);
}
