using UnityEngine;
using UnityEngine.InputSystem;

// A campaign uses authored locations. The compact trial keeps its original coordinate system.
public sealed partial class WorldRoute : MonoBehaviour
{
    public Material paint;
    public Transform shutter, boulder;
    public string Clue(string id)
    {
        foreach(var n in shards)
        {
            if(n.storyNode!=id) continue;
            int area=Region(n.transform.position);
            var text=player.T(lt[area],en[area]);
            if(!string.IsNullOrEmpty(n.unlockEvent) && !story.HasEvent(n.unlockEvent))
                text+=" · "+player.T(n.lockedLt,n.lockedEn);
            return text;
        }
        return "";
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
    readonly string[] lt={"Senelio miestelis","Užburtas miškas","Užšalęs ežeras","Senos dirbtuvės","Ledo perėjos","Ledinis kalnas","Grinčo ola"};
    readonly string[] en={"Santa’s Village","Frostwood","Frozen Lake","Old Workshop","Shattered Pass","Frozen Summit","Grinch’s Lair"};
    public static int Region(Vector3 p) => p.z<18?0:p.z<60?1:p.z<102?(p.x<0?2:3):p.z<144?4:p.z<178?5:6;
    void Start()
    {
        story=GetComponent<StoryCampaign>();
        player=GetComponent<MarketAdventure>();
        StartEchoes();
        for(int i=0;i<crossings.Length;i++)
        {
            int index=i;
            TrailAction.Attach(crossings[i],i==0?"Keltuvas į perėją":"Keltuvas į miestelį",
                i==0?"Lift to the pass":"Lift to the village",()=>{
                    if(index==0 && !story.HasEvent("lift"))
                    {
                        player.Notify(player.T("Atlaisvink stabdį viršuje.","Release the brake at the upper station."));
                        return;
                    }
                    story.Record("lift");
                    story.Trail.Move(crossings[1-index].position+Vector3.back*1.6f);
                }).focusOffset=Vector3.up*1.1f;
        }
    }
    void LateUpdate()
    {
        if(!player || player.BlocksMovement) return;
        if(transform.position.y < -2 && transform.position.z>110)
        {
            story.Trail.Move(new Vector3(-8,0,108));
            player.Supplies.Winter.Vitals.Wetness=1;
            player.Notify(player.T("Nukritai į tarpeklį. Grįžai prie tilto.","You fell into the gorge. Back at the bridge."));
        }
        UpdateEchoes();
        var pos=transform.position;
        int next=Region(pos);
        if(next!=region)
        {
            region=next;
            player.Supplies.Winter.SetLocalSky(next switch
            {
                2=>WinterSky.Wind, 5=>WinterSky.Blizzard, 6=>WinterSky.Fog, _=>(WinterSky?)null
            });
            if(next!=0) player.Notify(player.T(lt[next],en[next]));
        }
        for(int i=0;i<seals.Length;i++)
            if(seals[i].activeSelf && story.HasEvent(keys[i])) seals[i].SetActive(false);
        foreach(var hut in huts)
        {
            var p=hut.InverseTransformPoint(pos);
            bool inside=Mathf.Abs(p.x)<2 && p.z>-1.9f && p.z<1.6f;
            var shell=hut.GetComponent<Renderer>();
            if(shell.enabled==inside) shell.enabled=!inside;
        }
    }
}
