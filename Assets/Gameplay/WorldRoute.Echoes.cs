using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

public sealed partial class WorldRoute
{
    public Transform[] bells;
    internal static readonly string[] BellEvents={"echo.wood","echo.lake","echo.brass"};
    public int Voices { get; private set; }
    public Transform Bearing { get; private set; }
    public Vector4 Pulse { get; private set; }
    public float Cooldown { get; private set; }
    float waveAge=9, nextTrace;
    readonly Vector3[] bends=new Vector3[64];
    NavMeshPath trailPath;
    int bendCount;
    Vector3 origin;
    AudioSource choir;
    AudioClip[] tones;
    SupplyTarget beacon;
    SupplyTarget[] landmarks;
    bool restored;
    void StartEchoes()
    {
        if(bells==null || bells.Length!=3) return;
        landmarks=FindObjectsByType<SupplyTarget>(FindObjectsInactive.Include);
        foreach(var n in landmarks)
            if(n.kind==SupplyKind.Beacon) beacon=n;
        trailPath=new NavMeshPath();
        gameObject.AddComponent<PolarEvening>().Initialize(this);
        choir=gameObject.AddComponent<AudioSource>();
        tones=new AudioClip[3];
        for(int i=0;i<3;i++)
        {
            int k=i;
            var target=TrailAction.Attach(bells[i],"Skambinti varpu","Ring bell",()=>Ring(k));
            target.focusOffset=Vector3.up*1.52f;
            float frequency=i==0?392:i==1?493.88f:587.33f;
            var samples=new float[44100];
            for(int j=0;j<samples.Length;j++)
            {
                float t=j/22050f, a=t*frequency*2*Mathf.PI;
                samples[j]=.235f*Mathf.Min(1,t*120)*Mathf.Exp(-2.6f*t)*
                    (Mathf.Sin(a)+.46f*Mathf.Sin(2.003f*a)+.19f*Mathf.Sin(3.82f*a));
            }
            tones[i]=AudioClip.Create(BellEvents[i],samples.Length,1,22050,false);
            tones[i].SetData(samples,0);
        }
    }
    void OnDestroy()
    {
        if(story) story.StoryEvent-=RevealRewards;
        if(tones!=null) foreach(var clip in tones) if(clip) Destroy(clip);
    }
    void SyncVoices()
    {
        Voices=0;
        for(int i=0;i<3;i++)
        {
            bool lit=story.HasEvent(BellEvents[i]);
            Light lamp=bells[i].GetComponentInChildren<Light>();
            lamp.intensity=lit?5:1.75f;
            lamp.color=lit?new Color(1,.52f,.18f):new Color(.25f,.76f,1);
            if(lit) Voices++;
        }
    }
    void Ring(int i)
    {
        if(!story.HasEvent(BellEvents[i]))
        {
            story.Record(BellEvents[i]);
            story.Trail.Gate.BellRang();
            SyncVoices();
            player.Supplies.Winter.Vitals.Heal(.24f);
        }
        choir.PlayOneShot(tones[i],GameOptions.Current.effects);
        string text=i switch
        {
            0=>player.T("Už varpo keturios eglės saugo taką prie ežero. Pakartok jų melodiją. Rytuose, tarp uolų, nušvito šukė.","Four firs beyond the bell guard a path to the lake. Echo their song. A shard glows in the split rock to the east."),
            1=>player.T("Žvejo žurnale trūksta tos pačios žiemos puslapio. Šerkšno šukė sužibo vakaruose. Padovanok taškų pingvinams, jie parodys kelią.","The fishing log is missing that winter’s page. The Hoarfrost shard glows to the west. Give the penguins points to show you the way."),
            _=>player.T("Ant varpo – pusmėnulio antspaudas. Šukė nušvito į vakarus nuo čia, prie dirbtuvių arkos.","A crescent is stamped into the bronze. A shard shines west of here, by the workshop arch.")
        };
        var gate=story.Trail.Gate;
        if(gate.Locked) text=player.T($"Rakto dalys {gate.Count}/3 · "+(gate.Count==3?"Grįžk į pietus prie miestelio vartų.":"Kitų varpų ieškok žemėlapyje (M)."),
            $"Key pieces {gate.Count}/3 · "+(gate.Count==3?"Head south to unlock the village gate.":"Find the other bells on the map (M)."))+"\n\n"+text;
        player.ReadLetter(text+"\n\n"+player.T("Varpų sutartinė","The winter chord")+"   "+Voices+"/3\n"+
            player.T("Kiekvienas balsas trumpina Q laukimą. Pirmą kartą paskambinus varpu, atgausi 24 % sveikatos.",
            "Each voice shortens the Q cooldown. Ring each bell for the first time to recover 24% health."));
    }
    public bool SoundCompass()
    {
        if(!restored || player.BlocksMovement || Cooldown>0) return false;
        origin=transform.position;
        Bearing=null;
        float best=float.MaxValue;
        foreach(var n in shards)
        {
            if(!n.isActiveAndEnabled || Region(n.transform.position)!=Region(origin)) continue;
            float d=(origin-n.transform.position).sqrMagnitude;
            if(d<best){best=d;Bearing=n.transform;}
        }
        if(Region(origin)==1 && story.HasEvent("echo.wood") && !story.HasEvent("challenge-15.completed") &&
           (origin-stations[15].position).sqrMagnitude<Mathf.Min(best,16*16))
        {
            Bearing=stations[15];
            player.Notify(player.T("Keturios eglės saugo taką prie ežero.","Four firs guard the path to the lake."));
        }
        if(story.Trail.Shadow.Chasing && Region(origin)==3)
        {
            Bearing=story.Trail.Shadow.Runner;
            player.Notify(player.T("Šešėlis bėga nuo dirbtuvių arkos į šiaurę.","Follow the shadow north from the workshop arch."));
        }
        if(!Bearing && Region(origin)==3 && story.Trail.Clock.Window.enabled)
        {
            Bearing=story.Trail.Clock.Window.transform;
            player.Notify(player.T("Klausykis tiksėjimo į rytus nuo archyvo.","Listen for ticking east of the archive."));
        }
        if(!Bearing && story.Trail.Gate.Locked)
        {
            for(int i=0;i<bells.Length;i++)
            {
                if(story.Trail.Gate.HasPiece(i)) continue;
                float d=(origin-bells[i].position).sqrMagnitude;
                if(d<best){best=d;Bearing=bells[i];}
            }
            if(!Bearing) Bearing=stations[5];
            player.Notify(story.Trail.Gate.Count==3 ? player.T("Atrakink vartus.","Unlock the gate.") :
                player.T("Skambink varpu ir paimk rakto dalį.","Ring the bell to take a key piece."));
        }
        if(!Bearing && !story.Trail.Gate.Locked) FindNextLead();
        if(!Bearing && story.Trail.Watch.Ready && !story.Trail.Watch.Peace)
        {
            bool photo=story.Trail.Clock.HasPhoto;
            Bearing=photo?story.Trail.Watch.Guard.transform:story.Trail.Clock.Window.transform;
            player.Notify(photo?player.T("Nunešk nuotrauką į vakarinę olos nišą.","Take the photo to the western cave alcove."):
                player.T("Rask laikrodį rytinėje archyvo pusėje.","Find the clock east of the archive."));
        }
        if(!Bearing && story.FinaleOpen && beacon) Bearing=beacon.transform;
        if(Bearing && story.HasEvent("lift") && !story.Trail.Gate.Locked && origin.z<31 && Bearing.position.z>=128)
        {
            Bearing=crossings[0];
            player.Notify(player.T("Keltuvas miestelio šiaurės rytuose grąžins į perėją.",
                "Ride the lift in the northeast of the village back to the pass."));
        }
        if(!Bearing)
        {
            player.Notify(player.T("Šukės dar nepasirodė. Tikrink J ir M.","No revealed shards here. Check J and M."));
            return false;
        }
        Cooldown=18-Voices*3-Keepsakes; waveAge=0;
        TraceEcho();
        var target=Bearing.GetComponent<SupplyTarget>();
        if(target && target.itemId=="shard")
        {
            var shard=story.book.Find(target.storyNode);
            if(shard!=null) player.Notify(player.T(shard.lt,shard.en));
        }
        for(int i=0;i<3;i++)
            if(i==0 || story.HasEvent(BellEvents[i])) choir.PlayOneShot(tones[i],GameOptions.Current.effects*.62f);
        return true;
    }
    // After the gate opens, point at the closest unfinished lead in the valley
    // before inviting the player to climb with a missing shard or photograph.
    void FindNextLead()
    {
        float nearest=float.MaxValue;
        string tip=null;
        void Consider(Transform t,string lt,string en)
        {
            if(!t || !t.gameObject.activeInHierarchy) return;
            float d=(origin-t.position).sqrMagnitude;
            if(d>=nearest) return;
            nearest=d;
            Bearing=t;
            tip=player.T(lt,en);
        }
        void Find(string node,string lt,string en)
        {
            foreach(var n in landmarks)
                if(n && n.storyNode==node) Consider(n.transform,lt,en);
        }
        foreach(var n in shards)
            if(n && n.isActiveAndEnabled && Region(n.transform.position)<4)
                Consider(n.transform,"","");
        if(story.Trail.Shadow.Chasing)
            Consider(story.Trail.Shadow.Runner,"Sek šešėlio kibirkštimis.","Follow the shadow’s sparks.");
        if(story.Trail.Clock.Window.enabled)
            Consider(story.Trail.Clock.Window.transform,"Sustabdyk skubantį laikrodį.","Repair the racing clock.");
        if(!story.HasEvent("challenge-15.completed"))
            Consider(stations[15],"Klausykis eglių melodijos.","Listen for the singing firs.");
        if(!story.HasEvent("challenge-06.completed"))
            Consider(stations[6],"Žali pėdsakai veda į salą nuo šiaurinio ir pietinio krantų.","Green tracks lead to the island from the north and south shores.");
        if(!story.HasEvent("letter"))
            Find("letter","Pietuose ieškok raudonos laiškų dėžutės.","Find the red postbox to the south.");
        else if(!story.HasEvent("dial"))
            Find("dial","Antspaudas ir diskas turi sutapti.","Match the dial to the seal.");
        if(!story.HasEvent("stove"))
        {
            var bag=player.Supplies.Bag;
            var rules=player.Supplies.Winter.Balance;
            string item=bag.Count("wood")<rules.ignitionWood?"wood":
                bag.Count("matches")<rules.ignitionMatches?"matches":null;
            if(item==null) Find("stove","Įkurk krosnelę.","Light the stove.");
            else foreach(var n in WorldTarget.Active)
                if(n is SupplyTarget supply && supply.itemId==item && supply.quantity>0)
                    Consider(supply.transform,item=="wood"?"Surink malkų krosnelei.":"Rask degtukų krosnelei.",
                        item=="wood"?"Gather wood for the stove.":"Find matches for the stove.");
        }
        if(!story.Trail.Gate.Locked && !story.Trail.Bats.Packed)
            Consider(story.Trail.Bats.Lantern,"Žibintas prie aikštės šiaurinio tako.","Lantern on the north path in the village square.");
        if(!story.HasEvent("archive")) Find("archive","Perskaityk archyvo įrašą.","Read the workshop ledger.");
        if(!Bearing)
        {
            foreach(var n in shards)
                if(n && n.isActiveAndEnabled) Consider(n.transform,"","");
            if(!Bearing && !story.HasEvent("challenge-12.completed"))
                Consider(stations[12],"Sargas laukia viršukalnėje.","Meet the keeper on the summit.");
            if(!Bearing && !story.HasEvent("challenge-10.completed"))
            {
                bool lit=story.Trail.Bats.Packed;
                Consider(lit?stations[10]:story.Trail.Bats.Lantern,
                    lit?"Nešk šviesą prie šikšnosparnių.":"Pasiimk žibintą miestelio aikštėje.",
                    lit?"Carry the light to the bats.":"Take the lantern in the village square.");
            }
        }
        if(!string.IsNullOrEmpty(tip)) player.Notify(tip);
    }

    // Share the hound's walkable surface. The pulse follows turns without pointing through the ridge.
    void TraceEcho()
    {
        nextTrace=.16f;
        bendCount=0;
        var destination=Bearing.position;
        // The hound can cross thin ice. For the player route to the nearest trailhead first.
        if(IslandBearing)
        {
            var d=transform.position-stations[6].position;
            float bank=FrostTracks.FordLength+.55f;
            float x=Mathf.Abs(d.z)<FrostTracks.FordLength?Mathf.Sign(d.x)*(FrostTracks.FordWidth+.6f):0;
            destination=stations[6].position+new Vector3(x,0,Mathf.Sign(d.z)*bank);
        }
        if(!HoundCourse.Project(transform.position,out var start) ||
           !HoundCourse.Project(destination,out var end) ||
           !NavMesh.CalculatePath(start,end,NavMesh.AllAreas,trailPath) ||
           trailPath.status!=NavMeshPathStatus.PathComplete) return;
        bendCount=trailPath.GetCornersNonAlloc(bends);
    }

    bool IslandBearing=>Bearing && (Bearing.position-stations[6].position).sqrMagnitude<.5f;

    public Vector3 EchoPoint(float metres)
    {
        var p=transform.position;
        // An echo through the middle of the ford or an active fog bank is unsafe.
        // Leave the actual crossing to the visible tracks and the lantern.
        if(IslandBearing && Mathf.Abs(p.x-stations[6].position.x)<FrostTracks.FordWidth &&
            Mathf.Abs(p.z-stations[6].position.z)<FrostTracks.FordLength)
            return p;
        if(p.z>191 && p.z<200.5f && Bearing.position.z>=201)
        {
            float side=story.Trail.MistPass.LitSide;
            if(side==0) side=p.x<0?-1:p.x>0?1:Mathf.Sign(Bearing.position.x);
            var corner=p.z<193?new Vector3(side,p.y,193):
                new Vector3(EmeraldMist.OuterBend*side,p.y,Mathf.Abs(p.x)<8.45f?196.8f:200.55f);
            return Vector3.MoveTowards(p,corner,metres);
        }
        if(bendCount<2) return Vector3.MoveTowards(p,Bearing.position,metres);
        for(int i=1;i<bendCount;i++)
        {
            float length=Vector3.Distance(p,bends[i]);
            if(metres<=length) return Vector3.MoveTowards(p,bends[i],metres);
            metres-=length;
            p=bends[i];
        }
        return p;
    }

    void UpdateEchoes()
    {
        if(!choir) return;
        if(!restored){SyncVoices();PlaceKeepsakes();restored=true;}
        float dt=Time.deltaTime;
        Cooldown=Mathf.Max(0,Cooldown-dt);
        if(Keyboard.current?.qKey.wasPressedThisFrame==true) SoundCompass();
        waveAge+=dt;
        if(waveAge<4 && Bearing && (nextTrace-=dt)<=0) TraceEcho();
        Pulse=new Vector4(origin.x,origin.z,waveAge*6,Mathf.Clamp01(4-waveAge));
    }
}
