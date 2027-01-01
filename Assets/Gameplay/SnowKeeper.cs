using UnityEngine;
using UnityEngine.InputSystem;
using static ChallengeTrail;

public sealed class SnowKeeper : TrailStop
{
    public override int Number => 12;
    Transform keeper, figure, hand,chime;
    float retreat;
    bool passed;
    public bool Asking { get; private set; }
    protected override void Build()
    {
        keeper=Part("Snow keeper",0,1.4f,0,10,2.8f,.55f,Snow,true);
        keeper.GetComponent<Renderer>().enabled=false;
        figure=world.Group("Winter sentry",center);
        world.Figure(figure,"Bell keeper");
        var holly=world.Figure(figure,"Holly cockade",new Vector3(.26f,2.54f,-.41f));
        holly.localRotation=Quaternion.Euler(0,-29,-12);
        chime=world.Figure(figure,"Sleigh chime",new Vector3(-.119f,1.55f,-.673f));
        // When the snow barrier clears, the sentry still occupies the place he slides to.
        var body=figure.gameObject.AddComponent<CapsuleCollider>();
        body.center=new Vector3(0,1.39f,-.08f);
        body.height=2.78f;
        body.radius=.78f;
        for(int side=-1;side<=1;side+=2)
        {
            var arm=world.Figure(figure,"Mittens",new Vector3(side*.637f,1.203f,0));
            if(side>0) hand=arm;
            else
            {
                arm.localScale=new Vector3(-1,1,1);
                arm.localRotation=Quaternion.Euler(0,0,62);
            }
            var drift=world.Figure(null,"Drift",center+Vector3.right*(side*3));
            drift.SetParent(keeper,true);
        }
    }
    public override void Tick(float dt)
    {
        if(Near || retreat<1 && passed)
        {
            float wave=Mathf.Sin(Time.time*(Asking?8:3));
            hand.localRotation=Quaternion.Euler(0,0,(Asking?27:4)+wave*13);
            float swing=passed && retreat<1?Mathf.Sin(4*Mathf.PI*retreat)*38:wave*(Asking?17:5);
            chime.localRotation=Quaternion.Euler(13,0,swing);
        }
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
        if(retreat<.5f && t>=.5f && t<1)
            Player.Supplies.Winter.BlowPowder(center+Vector3.right*1.67f);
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
