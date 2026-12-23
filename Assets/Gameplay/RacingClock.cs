using UnityEngine;
using static ChallengeTrail;

public sealed class RacingClock : TrailStop
{
    public static readonly Vector3 Site=new(23.85f,0,73.2f);
    public override int Number=>19;
    protected override Vector3 Location=>Site;
    public bool HasPhoto=>Story.HasEvent("challenge-19.completed") && !Story.HasEvent("challenge-21.completed");
    public TrailAction Window {get;private set;}
    Transform door,hand,print;
    float angle, beat;
    AudioSource escapement;
    AudioClip tick;
    bool alternate;
    protected override void Build()
    {
        var lacquer=new Color(.14f,.22f,.33f);
        var body=Part("Winter regulator",0,1.29f,0,1.13f,2.52f,.56f,lacquer,true);
        foreach(int s in new[]{-1,1})
        {
            Part("Column",.52f*s,1.26f,-.322f,.104f,2.19f,.104f,Gold);
            Part("Pediment",.32f*s,2.74f,0,.898f,.133f,.76f,Gold).localRotation=Quaternion.Euler(0,0,-s*28);
        }
        foreach(float y in new[]{.17f,1.48f,2.57f}) Part("Rail",0,y,0,1.36f,.134f,.766f,Gold);
        Part("Bezel",0,2.034f,-.31f,.984f,.984f,.18f,Gold,false,PrimitiveType.Sphere);
        Part("Dial",0,2.034f,-.356f,.897f,.897f,.155f,Snow,false,PrimitiveType.Sphere);
        for(int i=0;i<12;i++)
        {
            float a=i*Mathf.PI/6;
            Part("Hour",Mathf.Sin(a)*.347f,2.034f+Mathf.Cos(a)*.347f,-.424f,.032f,.071f,.031f,Dark)
                .localRotation=Quaternion.Euler(0,0,-30*i);
        }
        hand=world.Group("Escapement",center+new Vector3(0,2.034f,-.46f));
        world.Detail(hand,"Minute",Vector3.up*.15f,new Vector3(.033f,.369f,.04f),Dark,PrimitiveType.Cube);
        world.Detail(hand,"Hour",Vector3.left*.094f,new Vector3(.23f,.053f,.04f),Red,PrimitiveType.Cube);
        Part("Pin",0,2.034f,-.49f,.107f,.107f,.094f,Gold,false,PrimitiveType.Sphere);
        door=world.Group("Hinged window",center+new Vector3(-.44f,.851f,-.366f));
        world.Detail(door,"Hatch",Vector3.right*.445f,new Vector3(.89f,1.08f,.072f),new Color(.44f,.19f,.144f),PrimitiveType.Cube);
        world.Detail(door,"Glass",new Vector3(.445f,.051f,-.053f),new Vector3(.721f,.663f,.037f),lacquer,PrimitiveType.Cube);
        world.Detail(door,"Pendulum",new Vector3(.445f,.098f,-.094f),new Vector3(.028f,.57f,.039f),Gold,PrimitiveType.Cube);
        world.Detail(door,"Bob",new Vector3(.445f,-.145f,-.121f),new Vector3(.291f,.291f,.055f),Gold);
        world.Detail(door,"Clasp",new Vector3(.806f,-.401f,-.07f),Vector3.one*.124f,Gold);
        print=Part("Photograph",0,.846f,-.294f,.631f,.437f,.023f,Snow);
        Window=TrailAction.Attach(body,"Atverti laikrodžio langelį","Open clock window",Open);
        Window.focusOffset=new Vector3(0,-.15f,-.45f);
        escapement=hand.gameObject.AddComponent<AudioSource>();
        escapement.playOnAwake=false;
        escapement.spatialBlend=1;
        escapement.rolloffMode=AudioRolloffMode.Linear;
        escapement.minDistance=2;
        escapement.maxDistance=16;
        var data=new float[1764];
        for(int i=0;i<data.Length;i++)
        {
            float t=i/22050f;
            data[i]=Mathf.Exp(-72*t)*(.44f*Mathf.Sin(7100*t)+.18f*Mathf.Sin(18500*t));
        }
        tick=AudioClip.Create("Escapement",data.Length,1,22050,false);
        tick.SetData(data,0);
    }

    public void StartCurse()
    {
        bool cursed=!Story.HasEvent("challenge-19.completed");
        Player.Supplies.Winter.SetClockCurse(cursed);
        print.gameObject.SetActive(cursed);
        door.localRotation=Quaternion.Euler(0,cursed?0:112,0);
        Window.enabled=cursed;
        if(!cursed) return;
        Enter();
        Hint("Laikas ×2 · rask laikrodį senose dirbtuvėse [M].","Time ×2 · find the clock in the Old Workshop [M].");
    }

    void Open()
    {
        if(Story.HasEvent("challenge-19.completed")) return;
        Player.Supplies.Winter.SetClockCurse(false);
        if(Player.Supplies.Winter.Vitals.Ended) return;
        Complete();
        Window.enabled=false;
        print.gameObject.SetActive(false);
        door.localRotation=Quaternion.Euler(0,112,0);
        ShowPhoto();
    }

    public void ShowPhoto()=>Player.ReadLetter(Player.T(
        "Prieš 50 metų. Kalėdų Senelis ir Grinčas prie kelrodžio. Laikrodis vėl eina teisingai. Pasiimk nuotrauką į olą.",
        "Fifty years ago. Santa and the Grinch beside the beacon. The clock keeps time again. Take the print into the cave."),photo:true);

    public override void Tick(float dt)
    {
        if(Local.sqrMagnitude>16*16 || Player.BlocksMovement) return;
        if((beat-=dt)<=0)
        {
            beat=Window.enabled?.5f:1f;
            alternate=!alternate;
            escapement.pitch=alternate?1:.78f;
            escapement.PlayOneShot(tick,GameOptions.Current.effects*.55f);
        }
        angle=Mathf.Repeat(angle+dt*(Window.enabled?284:6),360);
        hand.localRotation=Quaternion.Euler(0,0,-angle);
    }

    // An original sepia print, drawn at UI resolution. The witness wears the cave mask.
    public override void Dispose() { if(tick) Object.Destroy(tick); }

    public static void PrintPhoto()
    {
        Rect r=GUILayoutUtility.GetRect(260,143);
        if(Event.current.type!=EventType.Repaint) return;
        var paper=new Color(1,.928f,.778f);
        var sepia=new Color(.324f,.202f,.18f);
        var sky=new Color(.655f,.469f,.33f);
        Vector2 At(float x,float y)=>new(r.center.x+x,r.y+y);
        void Stroke(float x,float y,float a,float b,float w,Color tint)=>Folio.Line(At(x,y),At(a,b),w,tint);
        Stroke(-113,71,113,71,136,paper);
        Stroke(-106,67,106,67,113,sky);
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<3;j++)
            {
                Stroke(84*s,36+j*17,(68-j*5)*s,61+j*18,6,paper);
                Stroke(84*s,36+j*17,(97+j*2)*s,61+j*18,6,paper);
            }
            Stroke(35*s,95,35*s,123,54,sepia);
            Folio.Gem(At(35*s,75),42,sepia);
        }
        Stroke(-54,70,-33,34,13,sepia);
        Stroke(-33,34,-13,58,11,sepia);
        Stroke(-57,67,-13,67,8,paper);
        Folio.Gem(At(-35,91),24,paper);
        Folio.Gem(At(-13,56),10,paper);
        Folio.Gem(At(35,76),29,sky);
        for(int s=-1;s<=1;s+=2)
        {
            Stroke(35+11*s,60,35+18*s,35,6,paper);
            Stroke(35+5*s,76,35+12*s,73,3,paper);
        }
        Folio.Star(At(0,26),12,paper);
        Stroke(-7,106,5,109,6,paper);
    }
}
