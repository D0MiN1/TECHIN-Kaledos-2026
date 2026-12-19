using UnityEngine;
using UnityEngine.InputSystem;
using static Folio;

public sealed partial class WorldRoute
{
    static readonly string[] weatherLT={"Giedra","Snygis","Pūga","Vėjas","Rūkas"};
    static readonly string[] weatherEN={"Clear","Snow","Blizzard","Wind","Fog"};
    static readonly Color Rose=new(1,.43f,.39f);
    static readonly Vector2[] labels={new(135,620),new(383,506),new(117,355),new(416,355),new(384,291),new(157,185),new(381,81)};
    readonly int[] remaining=new int[7];
    static Vector2 Pin(float x,float z)=>new(269+x*4.86f,610-z*2.39f);
    static Vector2 Pin(Vector3 p)=>Pin(p.x,p.z);
    static void Chain(Color color,float width,params Vector2[] path)
    {
        for(int i=1;i<path.Length;i++) Line(path[i-1],path[i],width,color);
    }
    void DrawMap()
    {
        var old=GUI.matrix;
        WinterUI.Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.01f,.025f,.075f,.65f));
        float scale=Mathf.Min(Screen.width/932f,Screen.height/712f);
        GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.5f-450*scale,Screen.height*.5f-340*scale,0),Quaternion.identity,Vector3.one*scale);
        Card(new Rect(0,0,900,680));
        WinterUI.Fill(new Rect(12,12,514,656),new Color(.075f,.152f,.223f));
        for(int i=0;i<42;i++)
        {
            var p=new Vector2(32+i*11,80+18*Mathf.Sin(i*.86f));
            var h=24+16*Mathf.Sin(i*2.2f);
            Chain(new Color(.25f,.37f,.49f),1,p,new Vector2(p.x+12,p.y-h),new Vector2(p.x+28,p.y));
        }
        for(int i=0;i<50;i++)
        {
            var p=new Vector2(51+(i*137)%431,440+(i*53)%103);
            var col=new Color(.18f,.39f,.42f);
            Line(p,p+Vector2.up*15,1,col);
            for(int j=0;j<2;j++)
            {
                var a=p+Vector2.up*(3+j*5);
                Chain(col,1,a+new Vector2(-5,5),a+Vector2.up*3,a+new Vector2(5,5));
            }
        }
        for(int i=0;i<12;i++)
        {
            float dx=Mathf.Sin((i+.5f)*Mathf.PI/12)*67;
            Line(new Vector2(131-dx,391+i*5),new Vector2(131+dx,391+i*5),4,new Color(.16f,.41f,.59f));
        }
        Chain(Gold,3,Pin(0,-10),Pin(1,20),Pin(-2,36),Pin(0,53),Pin(-26,60),Pin(-28,80),Pin(-17,102),Pin(0,107));
        Chain(Gold,2,Pin(1,20),Pin(-15,23),Pin(-16,34),Pin(-2,36));
        Chain(Gold,3,Pin(0,53),Pin(26,60),Pin(29,78),Pin(17,102),Pin(0,107));
        Chain(Muted,1,Pin(-26,60),Pin(-44,73),Pin(-44,87),Pin(-17,102));
        Chain(Gold,3,Pin(0,107),Pin(-8,112),Pin(-8,128),Pin(0,139),Pin(0,166),Pin(0,217));
        Chain(story.HasEvent("challenge-05.completed")?Gold:Muted,2,Pin(0,107),Pin(8,112),Pin(8,128),Pin(0,139));
        if(story.HasEvent("lift"))
        {
            for(int i=0;i<39;i++)
            {
                float u=i/38f;
                Gem(Vector2.Lerp(Pin(13,9),Pin(-8,140),u)+Vector2.right*184*Mathf.Sin(u*Mathf.PI),3,Mint);
            }
        }
        System.Array.Clear(remaining,0,7);
        foreach(var n in shards) if(!story.HasShard(n.storyNode)) remaining[Region(n.transform.position)]++;
        for(int i=0;i<7;i++)
        {
            var p=labels[i];
            WinterUI.Fill(new Rect(p.x-95,p.y-13,190,26),Ink);
            Text(p.x-95,p.y-13,190,26,player.T(lt[i],en[i])+"   ·   "+remaining[i],Middle,i==region?Gold:Snow);
        }
        for(int i=0;i<bells.Length;i++) Star(Pin(bells[i].position),10,story.HasEvent(BellEvents[i])?Gold:Muted);
        var gate=Pin(stations[5].position);
        Gem(gate,14,Ink);
        Gem(gate,10,story.Trail.Gate.Locked?Rose:Gold);
        Gem(gate,5,Ink);
        var here=Pin(transform.position);
        Gem(here,16,Ink); Gem(here,11,Mint); Gem(here,4,Ink);
        var view=Camera.main.transform.forward;
        Line(here,here+new Vector2(view.x,-view.z).normalized*21,3,Mint);
        Text(30,26,145,22,player.T("ŠIAURĖ   ↑","NORTH   ↑"),Small,Gold);
        Text(552,40,310,24,player.T("KELIONĖS ATLASAS","TRAVELLER’S ATLAS"),Small,Gold);
        Text(552,78,327,46,player.T(lt[region],en[region]),Heading,Snow);
        Text(552,131,310,32,player.T("Čia liko šukių","Shards left here")+"   "+remaining[region],Copy,Mint);
        Text(552,178,306,110,Hint(),Copy,Snow);
        Line(new Vector2(552,305),new Vector2(862,305),1,Gold);
        Text(552,326,308,34,player.T("Varpų sutartinė","The winter chord")+"   "+Voices+"/3",Heading,Gold);
        Text(552,382,306,94,Voices==3?player.T("Akordas atkuria šilumą. Q rodo kryptį į artimiausią šukę.","Your chord now restores warmth. Q points to the nearest shard."):
            player.T("Ieškok trijų varpų ties žvaigždėmis. Kiekvienas sutrumpina aido laukimą trimis sekundėmis.","Seek the three bells marked by stars. Each cuts three seconds off the echo cooldown."),Copy,Snow);
        Gem(new Vector2(561,495),9,Mint);
        Text(582,482,298,26,player.T("Tavo vieta","Your position"),Copy,Mint);
        Star(new Vector2(561,533),9,Gold);
        Text(582,520,298,26,player.T("Pažadintas varpas","Awakened bell"),Copy,Gold);
        Gem(new Vector2(561,565),10,story.Trail.Gate.Locked?Rose:Gold);
        Text(582,552,298,26,player.T("Miestelio vartai","Village gate"),Copy,Snow);
        Text(552,587,320,64,player.T("J   Žurnalas      I   Krepšys\nAtleisk M, kad užvertum atlasą.","J   Journal      I   Inventory\nRelease M to close the atlas."),Copy,Muted);
        GUI.matrix=old;
    }
    string Hint()=>story.Trail.Gate.Locked ?
        (story.Trail.Gate.Count==3 ? player.T("Grįžk į pietinius vartus. Atrakink juos su E.","Return south and press E at the village gate.") :
         player.T("Rakto dalys prie varpų miške, ežero vakaruose ir dirbtuvių rytuose. Skambink su E.","Ring the bells with E in the forest, west of the lake and east of the workshop to collect key pieces.")) :
        region switch
    {
        0 when !story.HasEvent("letter")=>player.T("Perskaityk laišką raudonoje dėžutėje prie vartų. Prieš iškeliaudamas pasiimk paltą.","Read the letter in the red postbox at the gate. Pick up a coat before you leave."),
        0 when !story.HasEvent("courier")=>player.T("Laiškanešys laukia prie varpinės. Žarijos šukei reikia laužo ir 65 % šilumos.","Meet the courier at the bell tower. The ember requires a fire and 65% warmth."),
        0=>player.T("Užkurk laužą prie aikštės. Į mišką keliauk į šiaurę pro žibintus.","Light the square’s fire. Head north through the lanterns to the forest."),
        1=>player.T("Vakarų eglės gieda. Rytuose ieškok perskilusio akmens. Aplankyk abu slėnius.","The western trees sing. Look for split stone in the east. Visit both valleys."),
        2=>player.T("Pėdsakais eik iš pietų į šiaurę. Vakarinė pakrantė nuves už salos.","Follow tracks south to north. Take the west shore to explore behind the island."),
        3=>player.T("Atrakink miestelio vartus. Archyvo ženklą rasi miestelio laiške.","Unlock the village gate. The village letter reveals the archive symbol."),
        4=>player.T("Keltuvą atrakinsi viršuje. Pusnis peršok tarpo klavišu.","Unlock the lift at the upper station. Press Space to jump the snowbanks."),
        5=>player.T("Atsakyk sargui. Pastogė rytiniuose griuvėsiuose.","Answer the keeper. The eastern ruins offer shelter."),
        _=>player.T("Pasiimk žibintą. Šukės ieškok vakarinėje nišoje. Kelrodis laukia šiaurėje.","Take the lantern. Search the western alcove for a shard. The beacon lies to the north.")
    };
    public bool AtlasOpen { get; private set; }
    void Update()
    {
        AtlasOpen=player && !player.BlocksMovement && Keyboard.current?.mKey.isPressed==true;
    }
    void OnGUI()
    {
        if(!player || player.BlocksMovement || region<0) return;
        Prepare();
        if(AtlasOpen && Event.current.type==EventType.Repaint)
        {
            int depth=GUI.depth;
            GUI.depth=-35; DrawMap(); GUI.depth=depth;
        }
    }
    public void JourneyHud(float stamina)
    {
        if(AtlasOpen || Event.current.type!=EventType.Repaint || region<0) return;
        Prepare();
        var old=GUI.matrix;
        float scale=Mathf.Clamp(Mathf.Min(Screen.width/1350f,Screen.height/738f),.61f,1.42f);
        float w=Screen.width/scale,h=Screen.height/scale;
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        var winter=player.Supplies.Winter;
        var v=winter.Vitals;
        int time=1440-Mathf.CeilToInt(v.MinutesLeft);
        Card(new Rect(24,22,296,77));
        var compass=new Vector2(62,60);
        Star(compass,23,Gold);
        Gem(compass+new Vector2(-16,-16),7,Mint);
        Text(103,29,212,34,player.T(lt[region],en[region]),Heading,Snow);
        string sky=winter.Inside?player.T("Pastogė","Shelter"):(player.English?weatherEN:weatherLT)[(int)winter.Sky];
        Text(105,65,215,22,sky+"   "+Mathf.RoundToInt(v.FeelsLike)+"°C      M  ·  "+player.T("Atlasas","Atlas"),Small,Muted);
        Card(new Rect(w-300,22,276,77));
        Text(w-279,28,119,38,$"{time/60:00}  ·  {time%60:00}",Heading,v.MinutesLeft<30?Rose:Snow);
        Text(w-159,35,131,26,player.T("ŠUKĖS","SHARDS")+$"   {story.Count} / 12",Small,Gold);
        for(int i=0;i<12;i++)
        {
            var p=new Vector2(w-272+i*20,79);
            Gem(p,10,i<story.Count?Gold:Muted);
            if(i>=story.Count) Gem(p,7,Ink);
        }
        Card(new Rect(24,h-141,327,119));
        void Row(int index,string name,float value,Color tint)
        {
            float y=h-123+index*25;
            Gem(new Vector2(42,y+9),7,tint);
            Text(55,y-2,91,22,name,Small,Snow);
            WinterUI.Fill(new Rect(139,y+6,150,6),new Color(.18f,.27f,.36f));
            WinterUI.Fill(new Rect(139,y+6,150*value,6),tint);
            Text(301,y-2,50,21,Mathf.RoundToInt(value*100)+"%",Small,tint);
        }
        Row(0,player.T("Sveikata","Health"),v.Health,Rose);
        Row(1,player.T("Šiluma","Warmth"),v.Warmth,v.Warmth<.2f?Rose:Gold);
        Row(2,player.T("Ištvermė","Stamina"),stamina,Mint);
        Text(41,h-48,310,22,player.T("Alkis","Hunger")+$" {v.Hunger:0%}    "+player.T("Troškulys","Thirst")+$" {v.Thirst:0%}    "+player.T("Nuovargis","Fatigue")+$" {v.Fatigue:0%}",Small,Muted);
        if(v.Warmth<=winter.Balance.criticalWarmth) Text(25,h-180,350,28,player.T("Šąli! Rask šilumos.","Freezing! Find heat."),Copy,Rose);
        Card(new Rect(w-232,h-85,208,63));
        Star(new Vector2(w-201,h-53),17,Cooldown>0?Muted:Mint);
        Text(w-174,h-80,154,26,"Q    "+player.T("Aidas","Echo")+(Cooldown>0?$"   {Mathf.CeilToInt(Cooldown)} s":""),Copy,Snow);
        Text(w-173,h-53,144,23,(story.Trail.Gate.Locked ? player.T("RAKTAS","KEY")+$"   {story.Trail.Gate.Count} / 3" : player.T("VARPAI","BELLS")+$"   {Voices} / 3"),Small,Gold);
        GUI.matrix=old;
    }
}
