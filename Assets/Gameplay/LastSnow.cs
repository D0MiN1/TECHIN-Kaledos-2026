using UnityEngine;
using UnityEngine.InputSystem;
using static Folio;

public sealed partial class MarketAdventure
{
    const string LastWords="you have perished";
    const float BlackAt=2.46f, RevealAt=BlackAt+.14f, RetryAt=RevealAt+1.06f;
    float defeatTime=-1;
    GUIStyle lossTitle, lossReason, retry;
    public string LossHint { get; private set; }
    public float DefeatAge => defeatTime<0 ? -1 : Time.unscaledTime-defeatTime;
    public float DefeatBlackout => Fade(1.48f,BlackAt,DefeatAge);
    static float Fade(float start,float end,float time) =>
        Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,time));

    string DefeatHint(WinterSession winter)
    {
        if(winter.Vitals.Health>0)
            return winter.ClockScale>1
                ? T("Dirbtuvių laikrodis skuba dvigubai. Atverk jo langelį kuo anksčiau.",
                    "The workshop clock runs twice as fast. Open its little door early in your journey.")
                : T("Pasilik laiko nunešti dovaną ir įžiebti kelrodį olos gilumoje.",
                    "Leave time to deliver the gift and light the beacon at the back of the cave.");

        return winter.Vitals.FatalHit switch
        {
            DamageSource.Icicle => T("Išgirdęs traškesį traukis į šalį. Sudrebėjęs varveklis nukrenta po sekundės.",
                                    "Dodge sideways when the ice cracks. A shaking icicle falls after one second."),
            DamageSource.IceNeedle => T("Stebėk šerkšną ant eglių. Peršok ledo adatas, kai jos pasieks taką.",
                                      "Watch for frost on the firs. Jump over the ice needles as they cross the path."),
            DamageSource.Penguin => T("Pasidalyk taškais su pingvinais ir jie liausis puolę. Taškų gausi paskambinęs varpu.",
                                    "Give the penguins some points to stop their attacks. Ring a bell to earn points."),
            DamageSource.FallingLetter => T("Išgirdęs juoką stebėk žemę. Pasitrauk nuo auksinių žymių, kol jos neparaudo.",
                                          "Laughter warns of falling letters. Step off the gold marks before they turn red."),
            DamageSource.RollingOrnament => T("Stebėk, kur nuo uolos atšoks žaisliukas. Kirsk taką jam nuriedėjus.",
                                             "Ornaments bounce off rocks. Wait for one to rebound, then cross behind it."),
            DamageSource.CaveSpike => T("Kai oloje po kojomis atsiranda žiedas, išbėk iš jo, kol nenukrito varveklis.",
                                       "When a ring appears under your feet in the cave, run out of it before the icicle falls."),
            _ => T("Kai ekrano kraštai parausta, inventoriuje panaudok vaistinėlę.",
                   "When the screen edges turn red, use a first aid kit from your inventory.")
        };
    }

    void UpdateDefeat()
    {
        if(defeatTime>=0)
        {
            if(DefeatAge>=RetryAt && (Keyboard.current?.enterKey.wasPressedThisFrame==true ||
                Keyboard.current?.numpadEnterKey.wasPressedThisFrame==true ||
                Gamepad.current?.buttonSouth.wasPressedThisFrame==true)) RestartScene();
            return;
        }
        defeatTime=Time.unscaledTime;
        LossHint=DefeatHint(Supplies.Winter);
        var actor=GetComponent<ExplorerController>();
        var animator=actor ? actor.animator : null;
        if(!animator || !animator.runtimeAnimatorController || !animator.HasState(0,Animator.StringToHash("Base Layer.Death"))) return;
        animator.updateMode=AnimatorUpdateMode.UnscaledTime;
        animator.CrossFadeInFixedTime("Base Layer.Death",.12f,0,0);
    }

    bool DefeatScreen()
    {
        bool died=Supplies.Winter.Vitals.Health<=0;
        if(died) winterHud.DrawDamage(Supplies.Winter.Vitals);
        float age=DefeatAge;
        if(age<0) return false;
        // Hold a moment of complete darkness between the landing and the epitaph.
        WinterUI.Fill(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,DefeatBlackout));
        if(age<=RevealAt) return false;
        Prepare();
        lossTitle ??= new GUIStyle(Heading){fontSize=54,alignment=TextAnchor.MiddleCenter};
        lossReason ??= new GUIStyle(Copy){fontSize=19,alignment=TextAnchor.MiddleCenter};
        retry ??= new GUIStyle(Copy){fontSize=17,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,padding=new RectOffset()};
        float scale=Mathf.Min(1.6f,Screen.width/680f,Screen.height/590f);
        float title=Fade(RevealAt,RevealAt+.54f,age);
        float tip=Fade(RevealAt+.32f,RevealAt+.82f,age);
        float button=Fade(RetryAt-.35f,RetryAt,age);
        var old=GUI.matrix;
        GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.5f,Screen.height*.5f,0),
            Quaternion.identity,new Vector3(scale,scale,1));
        Text(-325,-110+10*(1-title),650,78,died?LastWords:T("Išmušė vidurnaktis","Midnight has struck"),
            lossTitle,new Color(1,.875f,.674f,title));

        var gold=new Color(Gold.r,Gold.g,Gold.b,title);
        for(int side=-1;side<=1;side+=2)
        {
            float end=side*(26+98*title);
            Line(new Vector2(side*22,-7),new Vector2(end,-7),1,new Color(.93f,.7f,.4f,title*.6f));
            Gem(new Vector2(end+side*7,-7),6,gold);
        }
        Star(new Vector2(0,-7),10+5*title,gold);
        Text(-258,18,516,76,LossHint,lossReason,new Color(.77f,.83f,.91f,tip));

        var box=new Rect(-114,124,228,46);
        bool ready=age>=RetryAt;
        bool hover=ready && box.Contains(Event.current.mousePosition);
        WinterUI.Fill(box,new Color(.95f,.71f,.4f,button*(hover?1:.66f)));
        WinterUI.Fill(new Rect(box.x+1,box.y+1,box.width-2,box.height-2),Color.black);
        if(hover) WinterUI.Fill(box,new Color(.86f,.57f,.23f,.25f));
        bool restart=ready && GUI.Button(box,GUIContent.none,GUIStyle.none);
        Text(box.x,box.y,box.width,box.height,T("Pradėti iš naujo","Start again"),retry,
            new Color(1,.86f,.65f,button));
        GUI.matrix=old;
        return restart;
    }
}
