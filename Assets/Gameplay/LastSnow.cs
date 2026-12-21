using UnityEngine;
using static Folio;

public sealed partial class MarketAdventure
{
    const string LastWords="you ded maybe git gud?";
    float defeatTime=-1;
    GUIStyle lossTitle, lossReason, retry;
    public float DefeatAge => defeatTime<0 ? -1 : Time.unscaledTime-defeatTime;

    void BeginDefeat()
    {
        if(defeatTime>=0) return;
        defeatTime=Time.unscaledTime;
        var actor=GetComponent<ExplorerController>();
        var animator=actor ? actor.animator : null;
        if(!animator || !animator.runtimeAnimatorController || !animator.HasState(0,Animator.StringToHash("Base Layer.Death"))) return;
        animator.updateMode=AnimatorUpdateMode.UnscaledTime;
        animator.CrossFadeInFixedTime("Base Layer.Death",.16f,0,0);
    }

    bool DefeatScreen()
    {
        if(Supplies.Winter.Vitals.Health<=0) winterHud.DrawDamage(Supplies.Winter.Vitals);
        if(defeatTime<0) return false;
        Prepare();
        float t=DefeatAge;
        float fade=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.42f,2.1f,t));
        WinterUI.Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.025f,.045f,.11f,.12f*Mathf.Clamp01(t)+.24f*fade));
        if(fade<=0) return false;
        lossTitle ??= new GUIStyle(Heading){fontSize=34,alignment=TextAnchor.MiddleCenter};
        lossReason ??= new GUIStyle(Copy){alignment=TextAnchor.MiddleCenter};
        retry ??= new GUIStyle(WinterUI.Selected){alignment=TextAnchor.MiddleCenter,padding=new RectOffset(0,0,0,0)};
        float scale=Mathf.Min(1.3f,Screen.width/560f,Screen.height/590f);
        var old=GUI.matrix;
        var tint=GUI.color;
        GUI.color=new Color(1,1,1,fade);
        GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.5f,Screen.height-184*scale+22*(1-fade),0),
            Quaternion.identity,new Vector3(scale,scale,1));
        Card(new Rect(-258,0,516,157));
        Star(new Vector2(0,0),15,Gold);
        Text(-255,12,510,48,LastWords,lossTitle,Gold);
        string reason=Supplies.Winter.Vitals.Health<=0
            ? T("Žaizdos buvo per sunkios.","You succumbed to your wounds.")
            : T("Išmušė Kūčių vidurnaktis.","Christmas Eve midnight has arrived.");
        Text(-248,57,496,32,reason,lossReason,Snow);
        bool restart=GUI.Button(new Rect(-110,99,220,40),T("Pradėti iš naujo","Start again"),retry);
        GUI.matrix=old;
        GUI.color=tint;
        return restart;
    }
}
