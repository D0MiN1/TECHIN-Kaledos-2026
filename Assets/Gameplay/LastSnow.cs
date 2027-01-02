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

    enum LossAction { Automatic, Manual, Restart, Menu }
    LossAction lossChoice;
    SaveChoice LossSave(LossAction action) => action switch
    {
        LossAction.Automatic => autosave,
        LossAction.Manual => manualSave,
        _ => null
    };

    // Restore only on a fresh world. The previous scene still has the fatal hit,
    // a stopped animator and the old challenge objects until the reload finishes.
    static (string scene, string slot, WinterMode mode, LossAction action)? afterLoss;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ClearLossRequest() => afterLoss=null;

    void ChooseAfterLoss(LossAction action)
    {
        if(DefeatAge<RetryAt || afterLoss.HasValue || LossSave(action)?.available==false) return;
        if(Story) afterLoss=(gameObject.scene.path,Story.saveKey,Supplies.Winter.Mode,action);
        RestartScene();
    }

    // First menu update runs after StoryCampaign.Start has installed the trail.
    void ApplyLossRequest()
    {
        var request=afterLoss.Value;
        afterLoss=null;
        if(request.scene!=gameObject.scene.path) return;
        Story.saveKey=request.slot;
        switch(request.action)
        {
            case LossAction.Automatic:
            case LossAction.Manual:
                ResumeFrom(LossSave(request.action).slot);
                break;
            case LossAction.Restart:
                Supplies.Winter.Mode=request.mode;
                StartJourney();
                break;
            case LossAction.Menu:
                ReadSaves();
                break;
        }
    }

    void NavigateLoss()
    {
        var keys=Keyboard.current;
        var pad=Gamepad.current;
        int step=0;
        if(keys?.downArrowKey.wasPressedThisFrame==true || keys?.sKey.wasPressedThisFrame==true ||
            pad?.dpad.down.wasPressedThisFrame==true) step=1;
        if(keys?.upArrowKey.wasPressedThisFrame==true || keys?.wKey.wasPressedThisFrame==true ||
            pad?.dpad.up.wasPressedThisFrame==true) step=-1;
        if(step!=0)
            do { lossChoice=(LossAction)(((int)lossChoice+step+4)%4); }
            while(LossSave(lossChoice)?.available==false);
        if(keys?.enterKey.wasPressedThisFrame==true || keys?.numpadEnterKey.wasPressedThisFrame==true ||
            pad?.buttonSouth.wasPressedThisFrame==true) ChooseAfterLoss(lossChoice);
    }

    void UpdateDefeat()
    {
        if(defeatTime>=0)
        {
            if(DefeatAge>=RetryAt && !afterLoss.HasValue) NavigateLoss();
            return;
        }
        defeatTime=Time.unscaledTime;
        LossHint=DefeatHint(Supplies.Winter);
        ReadSaves();
        if(manualSave.available && (!autosave.available || manualSave.written>=autosave.written))
            lossChoice=LossAction.Manual;
        else if(autosave.available) lossChoice=LossAction.Automatic;
        else lossChoice=manualSave.unreadable || autosave.unreadable ? LossAction.Menu : LossAction.Restart;
        var actor=GetComponent<ExplorerController>();
        var animator=actor ? actor.animator : null;
        if(!animator || !animator.runtimeAnimatorController || !animator.HasState(0,Animator.StringToHash("Base Layer.Death"))) return;
        animator.updateMode=AnimatorUpdateMode.UnscaledTime;
        animator.CrossFadeInFixedTime("Base Layer.Death",.12f,0,0);
    }

    void DefeatScreen()
    {
        bool died=Supplies.Winter.Vitals.Health<=0;
        if(died) winterHud.DrawDamage(Supplies.Winter.Vitals);
        float age=DefeatAge;
        if(age<0) return;
        // Hold a moment of complete darkness between the landing and the epitaph.
        WinterUI.Fill(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,DefeatBlackout));
        if(age<=RevealAt) return;
        Prepare();
        lossTitle ??= new GUIStyle(Heading){fontSize=54,alignment=TextAnchor.MiddleCenter};
        lossReason ??= new GUIStyle(Copy){fontSize=19,alignment=TextAnchor.MiddleCenter};
        retry ??= new GUIStyle(Copy){fontSize=17,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,padding=new RectOffset()};
        float scale=Mathf.Min(1.6f,Screen.width/680f,Screen.height/580f);
        float title=Fade(RevealAt,RevealAt+.54f,age);
        float tip=Fade(RevealAt+.32f,RevealAt+.82f,age);
        float button=Fade(RetryAt-.35f,RetryAt,age);
        var old=GUI.matrix;
        GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.5f,Screen.height*.5f-119*scale,0),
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

        var pointer=Event.current.mousePosition;
        bool moved=pointer!=lastPointer;
        lastPointer=pointer;
        float y=108;
        for(int i=0;i<4;i++)
        {
            var action=(LossAction)i;
            var save=LossSave(action);
            bool ready=age>=RetryAt && save?.available!=false && !afterLoss.HasValue;
            var box=new Rect(-231,y,462,save!=null ? 68 : 48);
            y+=box.height+9;
            if(ready && moved && box.Contains(pointer)) lossChoice=action;
            bool focused=action==lossChoice;
            if(save!=null) DrawSave(box,save,focused,button);
            else
            {
                string label=action==LossAction.Restart ? T("Pradėti iš naujo","Start again")
                    : T("Grįžti į pagrindinį meniu","Return to main menu");
                Color ink=focused?Ink:Snow;
                ink.a=button;
                var outline=Gold;
                outline.a=button*(focused?1:.53f);
                WinterUI.Fill(box,outline);
                if(!focused) WinterUI.Fill(new Rect(box.x+1,box.y+1,box.width-2,box.height-2),Color.black);
                else
                    for(int side=-1;side<=1;side+=2)
                        Gem(new Vector2(side*207,box.center.y),8,ink);
                Text(box.x,box.y,box.width,box.height,label,retry,ink);
            }
            if(ready && GUI.Button(box,GUIContent.none,GUIStyle.none)) ChooseAfterLoss(action);
        }
        GUI.matrix=old;
    }
}
