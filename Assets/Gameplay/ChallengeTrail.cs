using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class ChallengeTrail : MonoBehaviour
{
    [Serializable] public class Save { public int number; public string json; }
    public readonly List<TrailStop> stops = new();
    public MarketAdventure Player { get; private set; }
    public StoryCampaign Story => Player.Story;
    public Vector3 StartPoint { get; private set; }
    public KeyGate Gate { get; private set; }
    public CaveBats Bats { get; private set; }
    public EmeraldMist MistPass { get; private set; }
    public LastWatch Watch {get; private set;}
    public StolenShard Shadow {get; private set;}
    public RacingClock Clock {get; private set;}
    public SingingGrove Grove {get; private set;}
    public BootHound Hound {get; private set;}
    public HeavyGift Gift { get; private set; }
    public bool Reversed { get; set; }
    public const float East = 80;
    public static Vector3 Center(int number) => new Vector3(East,0,(number-3)*14);
    public static readonly Color Snow = new(.76f,.86f,1);
    public static readonly Color Slate = new(.18f,.24f,.39f);
    public static readonly Color Gold = new(1,.63f,.12f);
    public static readonly Color Green = new(.12f,1,.4f);
    public static readonly Color Red = new(.95f,.13f,.16f);
    public static readonly Color Dark = new(.055f,.04f,.09f);
    public Material material;
    Material vapor;
    Transform spruce;
    public Transform Spruce(Vector3 position, float scale)
    {
        var tree=Instantiate(spruce,position,Quaternion.Euler(0,position.z*71,0),land);
        tree.localScale=Vector3.one*scale;
        if(Route) ThirdPersonCamera.ProtectCanopy(tree.gameObject);
        return tree;
    }
    public void Mist(Transform part, Color color)
    {
        part.GetComponent<Renderer>().sharedMaterial=vapor;
        Tint(part,color);
    }
    public WorldRoute Route { get; private set; }
    public Vector3 Station(int id) => Route ? Route.stations[id].position : Center(id);
    Transform land;
    void Awake()
    {
        Player=GetComponent<MarketAdventure>();
        StartPoint=transform.position;
        land=new GameObject("Winter pass").transform;
        Route=GetComponent<WorldRoute>();
        if(Route)
        {
            material=new Material(Route.paint);
            material.SetColor("_BaseColor",Color.white);
            vapor=new Material(Resources.Load<Shader>("TrailMist"));
            spruce=Route.spruce;
            Grove=Route.stations[15].root.GetComponentInChildren<SingingGrove>();
            Install();
            return;
        }
        var source=GameObject.Find("Snowfield").GetComponent<Renderer>().sharedMaterial;
        material=new Material(source);
        material.SetColor("_BaseColor",Color.white);
        Sign(new Vector3(-2,.8f,-5),"Žiemos perėja","Winter pass",()=>Move(Center(3)+Vector3.back*5));
        Sign(Center(3)+new Vector3(-2,.8f,-5),"Į miestelį","Village",()=>Move(StartPoint));
        vapor=new Material(Resources.Load<Shader>("TrailMist"));
        spruce=GameObject.Find("Quill spruce").transform;
        Install();
        float length=14*stops.Count;
        var middle=Center(3)+Vector3.forward*(length/2-7);
        Box("Snow",middle-Vector3.up*.29f,new Vector3(12,.58f,length),Snow,true);
        Box("Valley",middle-Vector3.up*1.1f,new Vector3(85,1,length+75),Snow);
        var bank=GameObject.Find("Wind pillow");
        for(int i=0;i<stops.Count*3;i++)
        {
            float z=i*14f/3-6;
            foreach(int side in new[]{-1,1})
            {
                Spruce(new Vector3(East+side*(8+2*Mathf.Sin(i)),0,z),.7f+.2f*Mathf.Cos(i*3));
                Spruce(new Vector3(East+side*(13+2*Mathf.Cos(i)),0,z+2),1.2f+.45f*Mathf.Sin(i*2));
                var drift=Instantiate(bank,new Vector3(East+side*6.2f,0,z),Quaternion.identity,land);
                drift.transform.localScale=new Vector3(1.45f,1.9f,3.8f);
            }
        }
        foreach(int side in new[]{-1,1})
        {
            Box("Ridge",middle+Vector3.right*side*5.5f,new Vector3(1,5,length),Slate,true).GetComponent<Renderer>().enabled=false;
            Box("Bank",middle+Vector3.forward*side*(length/2-.2f),new Vector3(12,5,.4f),Slate,true);
        }
        Sign(middle+new Vector3(0,.8f,length/2-2),"Į miestelį","Village",()=>Move(StartPoint));
    }
    void Install()
    {
        Add(new CoalRain());
        Add(new TwistedSign());
        Add(Gate=new KeyGate());
        Add(new FrostTracks());
        Add(new FalseStar());
        Add(new BlizzardBanks());
        Add(MistPass=new EmeraldMist());
        Add(Bats=new CaveBats());
        Add(new FrozenSpruces());
        Add(new SnowKeeper());
        Add(new LostPenguins());
        Add(new FallingLaughter());
        Add(new MemoryForest());
        if(Route)
        {
            foreach(var drift in FindObjectsByType<StickySnowdrift>(FindObjectsInactive.Exclude))
                Figure(drift.transform,"Wind scallops");
            Add(Gift=new HeavyGift());
            Add(new OrnamentSlide());
            Add(Hound=new BootHound());
            Add(Clock=new RacingClock());
            Add(Shadow=new StolenShard());
            Add(Watch=new LastWatch());
        }
    }
    void Add(TrailStop stop)
    {
        stops.Add(stop);
        stop.Setup(this);
    }
    public Transform Group(string name,Vector3 position,Transform parent=null)
    {
        var t=new GameObject(name).transform;
        t.SetParent(parent?parent:land,false);
        t.localPosition=position;
        return t;
    }

    readonly Dictionary<string,Mesh> sculptures=new();
    Mesh Sculpture(string name)
    {
        if(sculptures.Count==0)
            foreach(var mesh in Resources.LoadAll<Mesh>("TrailSculptures")) sculptures.Add(mesh.name,mesh);
        return sculptures[name];
    }

    public Transform Figure(Transform parent,string name,Vector3 offset=default)
    {
        var piece=Group(name,offset,parent);
        piece.gameObject.AddComponent<MeshFilter>().sharedMesh=Sculpture(name);
        piece.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
        return piece;
    }

    public Transform Detail(Transform parent,string name,Vector3 offset,Vector3 size,Color color,
        PrimitiveType shape=PrimitiveType.Sphere)
    {
        var piece=Box(name,Vector3.zero,size,color,false,shape);
        piece.SetParent(parent,false);
        piece.localPosition=offset;
        return piece;
    }

    public void Move(Vector3 p) => GetComponent<ExplorerController>().RestorePosition(p+Vector3.up*.08f,Quaternion.identity);
    public Transform Box(string name,Vector3 position,Vector3 size,Color color,bool solid=false,PrimitiveType shape=PrimitiveType.Cube)
    {
        if(Route && name is "Basalt" or "Cave arch")
        {
            // The cave mouth uses the very same fitted rock surface as the surrounding cliffs.
            var stone=Instantiate(Route.boulder,position-Vector3.up*size.y*.46f,Quaternion.identity,land);
            stone.localScale=new Vector3(size.x*.57f,size.y*1.1f,size.z*.59f);
            return stone;
        }
        var go=GameObject.CreatePrimitive(shape);
        go.name=name;
        if(!solid && shape==PrimitiveType.Cube && size.sqrMagnitude<12)
            go.GetComponent<MeshFilter>().sharedMesh=Sculpture("TrailSculptures");
        go.transform.SetParent(land,false);
        go.transform.position=position;
        go.transform.localScale=size;
        if(!solid) { var c=go.GetComponent<Collider>(); c.enabled=false; Destroy(c); }
        go.GetComponent<Renderer>().sharedMaterial=material;
        Tint(go.transform,color);
        return go.transform;
    }
    static MaterialPropertyBlock ink;
    public static void Tint(Transform part,Color color)
    {
        ink ??= new MaterialPropertyBlock();
        ink.SetColor("_BaseColor",color);
        part.GetComponent<Renderer>().SetPropertyBlock(ink);
    }
    public TrailAction Sign(Vector3 pos,string lt,string en,Action action)
    {
        var post=Box(lt,pos,new Vector3(.35f,1.6f,.35f),Gold);
        Box("Lantern",pos+Vector3.up*.8f,Vector3.one*.55f,Green,false,PrimitiveType.Sphere);
        return TrailAction.Attach(post,lt,en,action);
    }
    public Save[] Capture() => stops.ConvertAll(stop=>new Save{number=stop.Number,json=stop.Capture()}).ToArray();
    public void Restore(Save[] saves)
    {
        if(saves==null) return;
        foreach(var save in saves)
            stops.Find(stop=>stop.Number==save.number)?.Restore(save.json);
    }
    void LateUpdate()
    {
        if(!Player.BlocksMovement)
        {
            foreach(var stop in stops)
            {
                stop.Tick(Time.deltaTime);
                if(Route) stop.TimeHint(Time.deltaTime);
            }
        }
        Story.FlushAutosave();
    }
    void OnGUI()
    {
        if(!Player || Player.BlocksMovement || (Route && Route.AtlasOpen)) return;
        WinterUI.Prepare();
        foreach(var stop in stops) stop.Draw();
        if(Route)
        {
            foreach(var stop in stops) if(stop.NeedsHint && stop.DrawObjective()) break;
            return;
        }
        var position=Player.transform.position;
        int index=Mathf.FloorToInt((position.z+7)/14);
        if(Mathf.Abs(position.x-East)<6 && index>=0 && index<stops.Count)
            stops[index].DrawObjective();
    }
    void OnDestroy()
    {
        foreach(var stop in stops) stop.Dispose();
        if(material) Destroy(material);
        if(vapor) Destroy(vapor);
        if(land) Destroy(land.gameObject);
    }
}

public abstract class TrailStop
{
    protected ChallengeTrail world;
    protected MarketAdventure Player => world.Player;
    protected StoryCampaign Story => world.Story;
    protected Vector3 center;
    protected Vector3 Local => Player.transform.position-center;
    public virtual bool InArea => Near;
    protected bool Near => Mathf.Abs(Local.x)<5.5f && Mathf.Abs(Local.z)<7;
    public abstract int Number { get; }
    protected virtual int Anchor=>Number;
    protected virtual Vector3 Location=>world.Station(Anchor);
    string entered,completed,objectiveLt,objectiveEn;
    float nearbySeconds;
    public void TimeHint(float dt)
    {
        if(!InArea) nearbySeconds=0;
        else if(nearbySeconds<13 && Story.HasEvent(entered)) nearbySeconds+=dt;
    }
    // Leave discoveries to the player. Offer a single short hint if they linger.
    public bool NeedsHint=>nearbySeconds>=8 && nearbySeconds<13;
    public bool DrawObjective()
    {
        if(objectiveLt==null || Story.HasEvent(completed)) return false;
        float width=Mathf.Min(440,Screen.width-32);
        WinterUI.Badge(new Rect((Screen.width-width)/2,Screen.height-56,width,38),Player.T(objectiveLt,objectiveEn));
        return true;
    }
    public void Setup(ChallengeTrail trail)
    {
        world=trail;
        center=Location;
        entered=$"challenge-{Number:00}.encountered";
        completed=$"challenge-{Number:00}.completed";
        foreach(var quest in Story.book.quests)
        {
            if(quest.events==null || Array.IndexOf(quest.events,completed)<0) continue;
            objectiveLt=world.Route ? quest.lt : $"{Number:00}  ·  {quest.lt}";
            objectiveEn=world.Route ? quest.en : $"{Number:00}  ·  {quest.en}";
            break;
        }
        Build();
    }
    protected void Enter() => Story.Record(entered);
    protected void Complete() => Story.Record(completed);
    protected void Hint(string lt,string en) => Player.Notify(Player.T(lt,en));
    protected Transform Part(string name,float x,float y,float z,float w,float h,float d,Color color,bool solid=false,
        PrimitiveType shape=PrimitiveType.Cube) => world.Box(name,center+new Vector3(x,y,z),new Vector3(w,h,d),color,solid,shape);
    protected abstract void Build();
    public abstract void Tick(float dt);
    public virtual void Draw() {}
    public virtual void Dispose() {}
    public virtual string Capture() => "";
    public virtual void Restore(string json) {}
}
