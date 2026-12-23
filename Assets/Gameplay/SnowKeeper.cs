using UnityEngine;
using UnityEngine.InputSystem;
using static ChallengeTrail;

public sealed class SnowKeeper : TrailStop
{
    public override int Number => 12;
    Transform keeper, figure;
    float retreat;
    bool passed;
    public bool Asking { get; private set; }
    protected override void Build()
    {
        keeper=Part("Snow keeper",0,1.4f,0,10,2.8f,.55f,Snow,true);
        keeper.GetComponent<Renderer>().enabled=false;
        figure=world.Group("Winter sentry",center);
        void Ball(float x,float y,float z,float size,Color color)
        {
            Part("Snow",x,y,z,size,size,size,color,false,PrimitiveType.Sphere).SetParent(figure,true);
        }
        Ball(0,.84f,0,1.8f,Snow); Ball(0,2,0,1.05f,Snow);
        Ball(-.2f,2.1f,-.46f,.13f,Dark); Ball(.2f,2.1f,-.46f,.13f,Dark);
        Ball(0,1.98f,-.54f,.18f,Gold);
        Part("Scarf",0,1.58f,0,1.1f,.14f,1.1f,Red).SetParent(figure,true);
        Part("Hat brim",0,2.4f,0,1.05f,.09f,1.05f,Slate,false,PrimitiveType.Cylinder).SetParent(figure,true);
        Part("Hat",0,2.62f,0,.77f,.21f,.77f,Dark,false,PrimitiveType.Cylinder).SetParent(figure,true);
        Part("Hat band",0,2.51f,0,.79f,.052f,.79f,Red,false,PrimitiveType.Cylinder).SetParent(figure,true);
        foreach(int side in new[]{-1,1})
            Part("Snow wall",side*3,.85f,0,4,1.7f,.55f,Snow).SetParent(keeper,true);
    }
    public override void Tick(float dt)
    {
        if(passed)
        {
            if(retreat<1) Slide(Mathf.Min(1,retreat+dt*1.1f));
            return;
        }
        bool close=Near && Mathf.Abs(Local.z)<2.8f;
        if(close && !Asking) Enter();
        Asking=close;
        var keys=Keyboard.current;
        if(!Asking || keys==null || (world.Route && world.Route.AtlasOpen)) return;
        if(keys.digit1Key.wasPressedThisFrame) Answer(24);
        else if(keys.digit2Key.wasPressedThisFrame) Answer(25);
        else if(keys.digit3Key.wasPressedThisFrame) Answer(26);
    }
    void Slide(float t)
    {
        retreat=t;
        float slide=Mathf.SmoothStep(0,1,t);
        figure.position=center+Vector3.right*(3.46f*slide)+Vector3.up*(.27f*Mathf.Abs(Mathf.Sin(Mathf.PI*t*2)));
        figure.rotation=Quaternion.Euler(0,slide*65,Mathf.Sin(Mathf.PI*4*t)*8);
    }
    public void Answer(int day)
    {
        if(!Asking) return;
        Asking=false;
        if(day==25) { passed=true; keeper.gameObject.SetActive(false); Complete(); world.Gift?.Handoff(); }
        else { world.Move(world.StartPoint); Hint("Sargas grąžino į pradžią.","The keeper sent you back."); }
    }
    public override void Draw()
    {
        if(!Asking) return;
        var panel=new Rect(Screen.width/2-180,65,360,105);
        WinterUI.Fill(panel,WinterUI.Pine);
        GUI.Label(new Rect(panel.x+10,72,340,46),Player.T("Kuri gruodžio diena yra pirmoji Kalėdų diena?","Which December date is Christmas Day?"),WinterUI.Body);
        for(int i=0;i<3;i++)
            if(GUI.Button(new Rect(panel.x+12+114*i,122,105,36), $"[{i+1}]  {24+i}",WinterUI.Button)) Answer(24+i);
    }
    public override void Restore(string json)
    {
        passed=Story.HasEvent("challenge-12.completed");
        keeper.gameObject.SetActive(!passed);
        Slide(passed?1:0);
    }
}
