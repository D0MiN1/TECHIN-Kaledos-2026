using UnityEngine;
using static ChallengeTrail;

public sealed class SnowKeeper : TrailStop
{
    public override int Number => 12;
    Transform keeper;
    public bool Asking { get; private set; }
    protected override void Build()
    {
        keeper=Part("Snow keeper",0,1.4f,0,10,2.8f,.55f,Snow,true);
        keeper.GetComponent<Renderer>().enabled=false;
        void Ball(float x,float y,float z,float size,Color color)
        {
            Part("Snow",x,y,z,size,size,size,color,false,PrimitiveType.Sphere).SetParent(keeper,true);
        }
        Ball(0,.84f,0,1.8f,Snow); Ball(0,2,0,1.05f,Snow);
        Ball(-.2f,2.1f,-.46f,.13f,Dark); Ball(.2f,2.1f,-.46f,.13f,Dark);
        Ball(0,1.98f,-.54f,.18f,Gold);
        Part("Scarf",0,1.58f,0,1.1f,.14f,1.1f,Red).SetParent(keeper,true);
        foreach(int side in new[]{-1,1})
            Part("Snow wall",side*3,.85f,0,4,1.7f,.55f,Snow).SetParent(keeper,true);
    }
    public override void Tick(float dt)
    {
        Asking=keeper.gameObject.activeSelf && Near && Mathf.Abs(Local.z)<2.8f;
        if(Asking) Enter();
    }
    public void Answer(int day)
    {
        if(!Asking) return;
        Asking=false;
        if(day==25) { keeper.gameObject.SetActive(false); Complete(); world.Gift?.Handoff(); }
        else { world.Move(world.StartPoint); Hint("Sargas grąžino į miestelį.","The keeper sent you back."); }
    }
    public override void Draw()
    {
        if(!Asking) return;
        var panel=new Rect(Screen.width/2-180,65,360,105);
        WinterUI.Fill(panel,WinterUI.Pine);
        GUI.Label(new Rect(panel.x+10,72,340,46),Player.T("Kuri gruodžio diena yra pirmoji Kalėdų diena?","Which December date is Christmas Day?"),WinterUI.Body);
        for(int i=0;i<3;i++)
            if(GUI.Button(new Rect(panel.x+12+114*i,122,105,36),(24+i).ToString(),WinterUI.Button)) Answer(24+i);
    }
    public override void Restore(string json) => keeper.gameObject.SetActive(!Story.HasEvent("challenge-12.completed"));
}
