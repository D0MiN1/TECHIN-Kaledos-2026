using UnityEngine;
using UnityEngine.InputSystem;

// A campaign uses authored locations. The compact trial keeps its original coordinate system.
public sealed partial class WorldRoute : MonoBehaviour
{
    public Material paint;
    public Transform boulder;
    public string Clue(string id)
    {
        foreach(var n in shards)
            if(n.storyNode==id) return AreaAt(n.transform.position);
        return "";
    }

    void Awake()
    {
        story=GetComponent<StoryCampaign>();
        player=GetComponent<MarketAdventure>();
        foreach(var shard in shards) shard.gameObject.SetActive(false);
        story.StoryEvent+=RevealRewards;
    }

    public void RevealRewards(string eventId=null)
    {
        // Unlock the physical passage on the same event as its reward. Loading
        // a checkpoint calls this method before restoring the player's capsule.
        for(int i=0;i<seals.Length;i++)
            if(seals[i].activeSelf && story.HasEvent(keys[i])) seals[i].SetActive(false);
        foreach(var n in shards)
        {
            var entry=story.book.Find(n.storyNode);
            bool shown=!story.HasShard(entry.id) && story.HasEvent(entry.requiredEvent);
            if(entry.id=="hearth" && !story.HasEvent("challenge-21.completed")) shown=false;
            if(entry.id==StolenShard.Id && story.Trail?.Shadow?.Chasing==true) shown=false;
            if(n.gameObject.activeSelf!=shown) n.gameObject.SetActive(shown);
        }
    }

    public Transform spruce;
    public Transform[] stations=new Transform[16];
    public GameObject[] seals;
    public string[] keys;
    public Transform[] huts;
    public SupplyTarget[] shards;
    public Transform[] crossings;
    StoryCampaign story;
    MarketAdventure player;
    int region=-1;
    public string AreaName=>AreaAt(transform.position);
    public string AreaAt(Vector3 position)
    {
        int area=Region(position);
        return player.T(lt[area],en[area]);
    }
    readonly string[] lt={"Senelio miestelis","Užburtas miškas","Užšalęs ežeras","Senos dirbtuvės","Ledo perėjos","Ledinis kalnas","Grinčo ola"};
    readonly string[] en={"Santa’s Village","Frostwood","Frozen Lake","Old Workshop","Shattered Pass","Frozen Summit","Grinch’s Lair"};
    public static int Region(Vector3 p) => p.z<18?0:p.z<60?1:p.z<102?(p.x<0?2:3):p.z<144?4:p.z<178?5:6;
    void Start()
    {
        StartEchoes();
        for(int i=0;i<crossings.Length;i++)
        {
            int index=i;
            TrailAction.Attach(crossings[i],i==0?"Keltuvas į perėją":"Keltuvas į miestelį",
                i==0?"Lift to the pass":"Lift to the village",()=>{
                    if(story.Trail.Gate.Locked)
                    {
                        player.Notify(player.T("Pirmiausia atrakink miestelio vartus.","Unlock the village gate first."));
                        return;
                    }
                    if(index==0 && !story.HasEvent("lift"))
                    {
                        player.Notify(player.T("Pirmiausia pereik tiltą į viršutinę stotį.","Cross the bridge to the upper landing first."));
                        return;
                    }
                    story.Record("lift");
                    story.Trail.Move(crossings[1-index].position+Vector3.back*1.6f);
                }).focusOffset=Vector3.up*1.1f;
        }
    }
    void LateUpdate()
    {
        UpdateSong();
        if(!player || player.BlocksMovement) return;
        // Also cover falls beyond the map rim and teleports into the locked zone.
        if(story.Trail.Gate.Locked && transform.position.z<17.8f)
            story.Trail.Move(story.Trail.StartPoint);
        if(transform.position.y < -2 && transform.position.z>110)
        {
            story.Trail.Move(new Vector3(-8,0,108));
            player.Notify(player.T("Nukritai į tarpeklį. Grįžai prie tilto.","You fell into the gorge. Back at the bridge."));
        }
        UpdateEchoes();
        var pos=transform.position;
        // Reaching the upper landing unlocks the existing return trip. A failed
        // riddle or mist crossing need not cost another full walk from camp.
        if(!story.Trail.Gate.Locked && !story.HasEvent("lift") && pos.z>=130 && pos.y>=5.8f)
        {
            story.Record("lift");
            player.Notify(player.T("Keltuvas veikia. Iš miestelio galėsi grįžti į perėją.",
                "Lift online. You can now ride back from the village."));
        }
        int next=Region(pos);
        if(next!=region)
        {
            region=next;
            player.Supplies.Winter.SetLocalSky(next switch
            {
                2=>WinterSky.Wind, 5=>WinterSky.Blizzard, 6=>WinterSky.Fog, _=>(WinterSky?)null
            });
            if(next==1 && story.Trail.Gate.Count==0 && (pos-story.Trail.StartPoint).sqrMagnitude<36)
                player.Notify(player.T("Medžiotojų stovykla · Skambink varpu priekyje. Q rodo kryptį.","Hunters’ camp · Ring the bell ahead. Q shows the way."));
            // The HUD already names the area. Keep active challenge warnings visible.
        }

    }
}
