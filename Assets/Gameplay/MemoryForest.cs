using UnityEngine;
using static ChallengeTrail;

public sealed class MemoryForest : TrailStop
{
    public override int Number => 15;
    readonly Transform[] trees=new Transform[4], lights=new Transform[4];
    readonly int[] sequence={2,0,3,1,2};
    Transform gate;
    TrailAction replay;
    WinterSound music;
    int flash=-1;
    int index,last=-1;
    float show, response;
    int answer=-1;
    Transform viewpoint;
    public int Length { get; private set; }=3;
    public bool Open => world.Grove ? world.Grove.Open : !gate.gameObject.activeSelf;
    public override bool InArea=>!Open && Near;
    protected override void Build()
    {
        viewpoint=Camera.main?Camera.main.transform:null;
        music=Player.GetComponent<WinterSound>();
        if(!world.Grove) gate=Part("Enchanted hedge",0,1.5f,4,10,3,.6f,new Color(.05f,.25f,.19f),true);
        for(int i=0;i<4;i++)
        {
            float x=(i-1.5f)*2.3f;
            trees[i]=world.Spruce(center+new Vector3(x,0,0),.64f);
            lights[i]=Part("Star",x,3.29f,0,.22f,.22f,.22f,Slate,false,PrimitiveType.Sphere);
            for(int j=0;j<2;j++)
            {
                var ray=world.Detail(lights[i],"Light ray",Vector3.zero,new Vector3(.26f,1.76f,.26f),Gold);
                ray.localRotation=Quaternion.Euler(0,0,90*j);
            }
        }
        var stand=world.Group("Carillon",center+new Vector3(0,0,-3));
        var timber=new Color(.27f,.126f,.098f);
        void Ring(float y,float r,float h,Color ink) =>
            world.Detail(stand,"Ring",Vector3.up*y,new Vector3(r,h*.5f,r),ink,PrimitiveType.Cylinder);
        Ring(.49f,.31f,.98f,timber);
        Ring(.15f,.46f,.19f,Slate);
        Ring(.91f,.38f,.085f,Gold);
        Ring(1.02f,.62f,.14f,timber);
        Ring(1.125f,.48f,.093f,Gold);
        world.Detail(stand,"Bell",Vector3.up*1.214f,new Vector3(.37f,.29f,.37f),Gold);
        Ring(1.384f,.081f,.087f,Gold);
        Ring(1.451f,.127f,.048f,Red);
        replay=TrailAction.Attach(stand,"Pakartoti melodiją","Replay melody",Replay);
        replay.focusOffset=Vector3.up*1.14f;
    }
    void Replay() { index=0; show=Length*.85f+.35f; }
    bool inside;
    public override void Tick(float dt)
    {
        if(Open) { if(world.Grove) world.Grove.Advance(dt); return; }
        if(!Near) { response=0; if(inside) SetFlash(-1); inside=false; last=-1; return; }
        if(!inside) { inside=true; Enter(); Replay(); }
        show=Mathf.Max(0,show-dt);
        float beat=(Length*.85f-show)/.85f;
        int touch=-1;
        SetFlash(show>0 && beat>=0 && beat<Length && beat%1<.72f ? sequence[(int)beat] : -1);
        for(int i=0;i<4;i++)
        {
            var d=Player.transform.position-trees[i].position;
            if(d.x*d.x+d.z*d.z<.49f) touch=i;
        }
        if(show<=0 && touch>=0 && last!=touch)
        {
            answer=touch;
            response=.28f;
            if(music) music.TreeNote(touch);
            if(touch!=sequence[index])
            {
                Length=3; Replay(); Hint("Pasiklausyk pirmųjų trijų natų.","Listen for the first three notes again.");
            }
            else if(++index==Length)
            {
                if(Length==sequence.Length)
                {
                    if(world.Grove) world.Grove.Unlock(false);
                    else gate.gameObject.SetActive(false);
                    replay.enabled=false;
                    SetFlash(-1);
                    Complete();
                    if(world.Grove) Hint("Atsivėrė Lapių giraitė. Sek taku po šakomis ežero link.",
                        "Foxglove Hollow is open. Follow the path under the boughs to the lake.");
                }
                else { Length++; Replay(); }
            }
        }
        last=touch;
        response=Mathf.Max(0,response-dt);
    }
    void SetFlash(int current)
    {
        if(flash==current) return;
        flash=current;
        if(current>=0 && music) music.TreeNote(current);
        for(int i=0;i<4;i++)
        {
            bool lit=flash==i;
            lights[i].localScale=Vector3.one*(lit?.56f:.14f);
            Tint(lights[i],lit?new Color(1,.93f,.52f):Slate);
        }
    }

    public override void Draw()
    {
        if(!Near || Open) return;
        Folio.Prepare();
        float y=world.Route?110:54;
        WinterUI.Fill(new Rect(22,y,202,65),Folio.Ink);
        string label=show>0?Player.T("Klausykis","Listen"):Player.T("Paliesk egles","Touch the firs");
        Folio.Text(36,y+5,146,23,label,Folio.Copy,Folio.Snow);
        Folio.Text(172,y+5,40,23,$"{index}/{Length}",Folio.Middle,Folio.Gold);
        // Keep the four positions readable if the camera cannot see a treetop.
        Folio.Line(new Vector2(47,y+44),new Vector2(197,y+44),1,Folio.Muted);
        for(int i=0;i<4;i++)
        {
            int slot=viewpoint && viewpoint.right.x<0 ? 3-i : i;
            var p=new Vector2(47+slot*50,y+44);
            Folio.Gem(p,18,Folio.Ink);
            if(flash==i) Folio.Star(p,17,Folio.Gold);
            else if(response>0 && answer==i) Folio.Star(p,15,Folio.Mint);
            else Folio.Gem(p,8,Folio.Muted);
        }
    }
    public override string Capture() => Length.ToString();
    public override void Restore(string json)
    {
        Length=Mathf.Clamp(int.Parse(json),3,sequence.Length);
        bool unlocked=Story.HasEvent("challenge-15.completed");
        if(!world.Grove) gate.gameObject.SetActive(!unlocked);
        else if(unlocked) world.Grove.Unlock(true);
        replay.enabled=!Open;
    }
}
