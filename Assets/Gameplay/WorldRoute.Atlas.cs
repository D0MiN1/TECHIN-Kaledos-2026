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
    static void GroveMark(Vector2 p,bool open)
    {
        var c=open?Mint:Rose;
        Gem(p,15,Ink);
        Chain(c,2,p+new Vector2(-6,6),p+new Vector2(-6,-1),p+Vector2.down*7,
            p+new Vector2(6,-1),p+new Vector2(6,6));
        if(!open) Line(p+new Vector2(-5,3),p+new Vector2(5,3),2,c);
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
        Chain(Gold,3,Pin(0,-10),Pin(1,20),Pin(-2,36),Pin(0,53),Pin(-26,60),Pin(-28,72),Pin(-28,88),Pin(-17,102),Pin(0,107));
        Chain(Gold,2,Pin(1,20),Pin(-15,23),Pin(-16,34),Pin(-2,36));
        bool grove=story.HasEvent("challenge-15.completed");
        Chain(grove?Mint:Muted,2,Pin(-16,34),Pin(-13,46),Pin(-19,48),Pin(-32,45),Pin(-34,57),Pin(-37,63));
        GroveMark(Pin(-13,46),grove);
        Chain(Gold,3,Pin(0,53),Pin(26,60),Pin(29,78),Pin(17,102),Pin(0,107));
        Chain(Gold,2,Pin(-28,72),Pin(1,72),Pin(21,72),Pin(28,78));
        Chain(Muted,1,Pin(-26,60),Pin(-37,63),Pin(-44,73),Pin(-44,87),Pin(-33,94),Pin(-17,102));
        Chain(Muted,1,Pin(29,78),Pin(38,86),Pin(25,96));
        Chain(Muted,1,Pin(1,30),Pin(17,39),Pin(17,41),Pin(10,55));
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
        var isle=Pin(stations[6].position);
        Gem(isle,14,Ink);
        Gem(isle,11,Snow);
        if(story.HasEvent("challenge-06.completed") && !story.HasShard("blue-ice")) Star(isle,8,Gold);
        for(int i=0;i<bells.Length;i++) Star(Pin(bells[i].position),10,story.HasEvent(BellEvents[i])?Gold:Muted);
        if(!story.HasEvent("challenge-19.completed"))
        {
            var clock=Pin(RacingClock.Site);
            Gem(clock,15,Ink); Gem(clock,10,Gold);
            Line(clock,clock+Vector2.up*5,2,Ink);
            Line(clock,clock+Vector2.right*4,2,Ink);
        }
        if(!story.Trail.Bats.Packed)
        {
            var lamp=Pin(CaveBats.VillageStand);
            Gem(lamp,14,Ink);
            Star(lamp,10,Gold);
        }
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
        Text(552,373,306,76,Voices==3?player.T("Q veda prie užuominų. Dėžutės valtinėje, pašte ir viršukalnėje trumpina laukimą.","Q follows clues. Music boxes in the boathouse, post office and summit shorten its wait."):
            player.T("Ieškok trijų varpų ties žvaigždėmis. Kiekvienas sutrumpina aido laukimą trimis sekundėmis.","Seek the three bells marked by stars. Each cuts three seconds off the echo cooldown."),Copy,Snow);
        GroveMark(new Vector2(561,465),grove);
        Text(582,452,305,26,grove?player.T("Lapių giraitė atvira","Hollow trail open"):
            player.T("Giraitę saugo keturios eglės","Four firs guard the hollow"),Copy,Snow);
        Gem(new Vector2(561,495),9,Mint);
        Text(582,482,298,26,player.T("Tavo vieta","Your position"),Copy,Mint);
        Star(new Vector2(561,533),9,Gold);
        Text(582,520,298,26,player.T("Pažadintas varpas","Awakened bell"),Copy,Gold);
        Gem(new Vector2(561,565),10,story.Trail.Gate.Locked?Rose:Gold);
        Text(582,552,298,26,player.T("Miestelio vartai","Village gate"),Copy,Snow);
        Text(552,587,320,64,player.T("J   Žurnalas      Tab   Krepšys\nAtleisk M, kad užvertum atlasą.","J   Journal      Tab   Inventory\nRelease M to close the atlas."),Copy,Muted);
        GUI.matrix=old;
    }
    string Hint()=>region==2 && !story.HasEvent("challenge-06.completed") ?
        player.T("Sek žaliais pėdsakais iki salos. Takai prasideda šiaurėje ir pietuose prie žibintų.",
            "Follow the green tracks to the island. Start at the lanterns to the north or south.") :
        region==2 && !story.HasEvent("echo.brass") ?
        player.T("Į rytus nuo pietinio kranto rogių vėžės veda po kalnagūbriu tiesiai į dirbtuves.",
            "Sled tracks on the south shore lead east, under the ridge to the workshop.") :
        region==3 && !story.HasEvent("echo.lake") ?
        player.T("Už archyvo sek rogių vėžėmis į vakarus. Tunelis veda prie ežero.",
            "Follow the sled tracks west from the archive. The tunnel opens onto the lake.") :
        region==1 && story.HasEvent("echo.wood") && !story.HasShard("fox-track") ?
        (story.HasEvent("challenge-15.completed") ? player.T("Sek lapės pėdomis iki senojo medžio. Pro šiaurinę arką pasieksi ežerą.","Follow paw prints to the old tree. Take the north arch to the lake.") :
        player.T("Už pirmojo varpo mirksi keturios eglės. Paliesk jas ta pačia tvarka ir šakos prasiskirs.","Four firs blink beyond the first bell. Touch them in order to part the branches.")) :
        story.Trail.Gate.Locked ?
        (story.Trail.Gate.Count==3 ? player.T("Grįžk į pietus. Atrakink miestelio vartus.","Return south and unlock the village gate.") :
         player.T("Rakto dalys prie varpų miške, ežero vakaruose ir dirbtuvių rytuose. Skambink varpais.","Ring the bells in the forest, west of the lake and east of the workshop to collect key pieces.")) :
        region switch
    {
        0 or 4 or 5 or 6 when !story.Trail.Bats.Packed=>player.T("Pasiimk žibintą prie miestelio aikštės šiaurinio tako. Jis įsižiebs prie olos.","Pack the lamp by the north path in the village square. It lights at the cave."),
        0 when !story.HasEvent("letter")=>player.T("Perskaityk laišką raudonoje dėžutėje prie vartų. Įsidėmėk disko ženklą.","Read the letter in the red postbox at the gate. Remember the sign on the dial."),
        0 when !story.HasEvent("stove") && !story.HasEvent("courier")=>player.T("Laiškanešys laukia prie varpinės. Užkurk krosnelę, kad pasirodytų Žarijos šukė.","Meet the courier at the bell tower. Light the stove to reveal the ember shard."),
        0 when !story.HasEvent("stove")=>player.T("Krosnelei reikės malkų ir degtuko. Paspausk Q.","Find wood and matches for the stove. Press Q."),
        0 when story.HasEvent("lift")=>player.T("Šiaurės rytuose keltuvas grąžins į perėją.","The northeastern lift returns to the pass."),
        0=>player.T("Laiško antspaudas tinka vienam iš diskų dirbtuvėse.","Match the letter’s seal to a dial at the workshop."),
        1=>player.T("Vakarų eglės gieda. Rytuose ieškok perskilusio akmens. Aplankyk abu slėnius.","The western trees sing. Look for split stone in the east. Visit both valleys."),
        2=>player.T("Pėdsakais gali eiti nuo bet kurio kranto. Vakarinė pakrantė nuves už salos.","Follow tracks from either shore. Take the west shore to explore behind the island."),
        3 when !story.HasEvent("challenge-19.completed")=>player.T("Laikas skuba dvigubai. Atverk auksinio laikrodžio langelį į rytus nuo archyvo.","Time runs twice as fast. Open the gold clock east of the archive."),
        3 when !story.HasEvent("letter")=>player.T("Miestelio laiške rask archyvo ženklą.","Find the archive symbol in the village letter."),
        3 when !story.HasEvent("dial")=>player.T("Vakaruose rask du diskus. Pasuk tą, kurio ženklas pavaizduotas laiške.","Find the two dials to the west. Turn the one matching the letter."),
        3 when story.HasShard("old-dial")=>player.T("Arkos atvertos. Į šiaurę veda takas ledo perėjų link.","The way is open. Follow the north trail to the ice passes."),
        3=>player.T("Už šiaurinės arkos ieškok Senojo disko šukės.","Find the Old Dial shard beyond the northern arch."),
        4 when !story.HasEvent("challenge-19.completed")=>player.T("Vakarinę šukę atskleis dirbtuvių laikrodis.","Repair the workshop clock to reveal the western shard."),
        4 when !story.HasShard("deep-snow")=>player.T("Laikrodžio šukė į vakarus nuo keltuvo.","The Clockwork shard is west of the lift."),
        4 when story.HasEvent("challenge-08.completed")=>player.T("Į kalną kopk atokiau nuo žaisliukų vėžių.","Climb clear of the rolling ornaments."),
        4=>player.T("Keltuvą atrakinsi viršuje. Pusnis peršok tarpo klavišu.","Unlock the lift at the upper station. Press Space to jump the snowbanks."),
        5=>player.T("Atsakyk sargui. Pastogė rytiniuose griuvėsiuose.","Answer the keeper. The eastern ruins offer shelter."),
        6 when story.Trail.Watch.Peace=>player.T("Pasiimk šukę vakarinėje nišoje ir įžiebk kelrodį šiaurėje.","Take the shard in the west alcove and light the northern beacon."),
        6 when !story.Trail.Clock.HasPhoto=>player.T("Rask seną nuotrauką dirbtuvių laikrodyje.","Find the old photograph inside the workshop clock."),
        6 when story.Trail.Watch.Ready=>player.T("Venk smūgių vakarinėje nišoje. Kai jis pašauks šunį, paduok nuotrauką.","Dodge his attacks in the west alcove. Offer the photo when he calls the dog."),
        _=>player.T("Sek aukso kibirkštimis. Šukės ieškok vakarinėje nišoje. Kelrodis laukia šiaurėje.","Follow the gold sparks. Search the western alcove for a shard. The beacon lies to the north.")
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
}
