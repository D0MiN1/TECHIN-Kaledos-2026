using UnityEngine;
using static ChallengeTrail;

public sealed class MemoryForest : TrailStop
{
    public override int Number => 15;
    readonly Transform[] trees=new Transform[4], lights=new Transform[4];
    readonly int[] sequence={2,0,3,1,2};
    Transform gate;
    int index,last=-1;
    float show;
    public int Length { get; private set; }=3;
    public bool Open => !gate.gameObject.activeSelf;
    protected override void Build()
    {
        gate=Part("Enchanted hedge",0,1.5f,4,10,3,.6f,new Color(.05f,.25f,.19f),true);
        for(int i=0;i<4;i++)
        {
            float x=(i-1.5f)*2.3f;
            trees[i]=world.Spruce(center+new Vector3(x,0,0),.64f);
            lights[i]=Part("Star",x,3.04f,0,.22f,.22f,.22f,Slate,false,PrimitiveType.Sphere);
        }
        world.Sign(center+new Vector3(0,.8f,-3),"Pakartoti seką","Replay sequence",()=>{ if(!Open) Replay(); });
    }
    void Replay() { index=0; show=Length*.85f+.35f; }
    bool inside;
    public override void Tick(float dt)
    {
        if(Open) return;
        if(!Near) { inside=false; return; }
        if(!inside) { inside=true; Enter(); Replay(); }
        show=Mathf.Max(0,show-dt);
        float beat=(Length*.85f-show)/.85f;
        int touch=-1;
        for(int i=0;i<4;i++)
        {
            bool lit=show>0 && beat>=0 && beat<Length && beat%1<.72f && sequence[(int)beat]==i;
            lights[i].localScale=Vector3.one*(lit?.58f:.22f);
            Tint(lights[i],lit?Gold:Slate);
            var d=Player.transform.position-trees[i].position;
            if(d.x*d.x+d.z*d.z<.49f) touch=i;
        }
        if(show<=0 && touch>=0 && last!=touch)
        {
            if(touch!=sequence[index])
            {
                Length=3; Replay(); Hint("Klaida · pradėk iš naujo","Mistake · start again");
            }
            else if(++index==Length)
            {
                if(Length==sequence.Length) { gate.gameObject.SetActive(false); Complete(); }
                else { Length++; Replay(); }
            }
        }
        last=touch;
    }
    public override void Draw()
    {
        if(Near && !Open) WinterUI.Badge(new Rect(16,world.Route?150:54,300,30),
            (show>0?Player.T("Įsimink","Watch"):Player.T("Paliesk egles","Touch the trees"))+$" · {index}/{Length}");
    }
    public override string Capture() => Length.ToString();
    public override void Restore(string json)
    {
        Length=int.Parse(json); gate.gameObject.SetActive(!Story.HasEvent("challenge-15.completed"));
    }
}
