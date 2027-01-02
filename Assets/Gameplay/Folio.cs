using UnityEngine;
using UnityEngine.InputSystem;

// Shared ink, pin shapes and type used by the title screen, compass and traveller's atlas.
internal static class Folio
{
    internal static readonly Color Ink=new(.029f,.066f,.127f,.94f), Gold=new(1,.795f,.456f),
        Snow=new(1,.963f,.862f), Mint=new(.36f,.94f,.87f), Muted=new(.685f,.785f,.882f);
    internal static GUIStyle Display,Heading,Small,Copy,Middle,Command;
    static Texture2D veil;
    internal static void Prepare()
    {
        WinterUI.Prepare();
        if(veil && Display!=null && Display.font) return;
        Display=new GUIStyle(WinterUI.Title){fontSize=76,wordWrap=false,alignment=TextAnchor.MiddleLeft,padding=new RectOffset()};
        Heading=new GUIStyle(Display){fontSize=25};
        Small=new GUIStyle(WinterUI.Kicker){fontSize=13,wordWrap=false};
        Copy=new GUIStyle(WinterUI.Body){fontSize=16,wordWrap=true};
        Middle=new GUIStyle(Small){alignment=TextAnchor.MiddleCenter};
        Command=new GUIStyle(WinterUI.Body){alignment=TextAnchor.MiddleLeft,fontSize=23,wordWrap=false,
            padding=new RectOffset()};
        veil=new Texture2D(128,1,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
        for(int i=0;i<128;i++) veil.SetPixel(i,0,new Color(.014f,.056f,.092f,.96f*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(26,124,i)))));
        veil.Apply();
    }
    internal static void Veil()=>GUI.DrawTexture(new Rect(0,0,Screen.width*.73f,Screen.height),veil);
    internal static void Text(float x,float y,float width,float height,string value,GUIStyle font,Color tint)
    {
        var before=font.normal.textColor;
        font.normal.textColor=tint;
        GUI.Label(new Rect(x,y,width,height),value,font);
        font.normal.textColor=before;
    }
    internal static void Line(Vector2 a,Vector2 b,float w,Color tint)
    {
        var old=GUI.matrix;
        var d=b-a;
        GUI.matrix=old*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg),Vector3.one)
            *Matrix4x4.Translate(-a);
        WinterUI.Fill(new Rect(a.x,a.y-w*.5f,d.magnitude,w),tint);
        GUI.matrix=old;
    }
    internal static void Gem(Vector2 p,float r,Color color)
    {
        var old=GUI.matrix;
        GUI.matrix=old*Matrix4x4.TRS(p,Quaternion.Euler(0,0,45),Vector3.one)*Matrix4x4.Translate(-p);
        WinterUI.Fill(new Rect(p.x-r/2,p.y-r/2,r,r),color);
        GUI.matrix=old;
    }
    internal static void Star(Vector2 p,float r,Color c)
    {
        for(int i=0;i<4;i++)
        {
            var d=new Vector2(Mathf.Sin(i*Mathf.PI/4),Mathf.Cos(i*Mathf.PI/4))*r*(i%2==0?1:.6f);
            Line(p-d,p+d,1.7f,c);
        }
        Gem(p,r*.58f,c);
        Gem(p,r*.25f,Ink);
    }
    internal static void Card(Rect r)
    {
        WinterUI.Fill(r,Ink);
        WinterUI.Fill(new Rect(r.x+8,r.y,r.width-16,1),new Color(.98f,.79f,.51f,.7f));
        Gem(new Vector2(r.x+5,r.y),5,Gold);
        Gem(new Vector2(r.xMax-5,r.y),5,Gold);
    }
}

public sealed partial class MarketAdventure
{
    int choice;
    Vector2 lastPointer;
    const int TitleItems=6;
    SaveChoice TitleSave(int index) => index==1 ? autosave : index==2 ? manualSave : null;

    void NavigateTitle(Keyboard keys,Gamepad pad)
    {
        int step=0;
        if(keys?.downArrowKey.wasPressedThisFrame==true || pad?.dpad.down.wasPressedThisFrame==true) step=1;
        if(keys?.upArrowKey.wasPressedThisFrame==true || pad?.dpad.up.wasPressedThisFrame==true) step=-1;
        if(step!=0)
            do { choice=(choice+step+TitleItems)%TitleItems; } while(TitleSave(choice)?.available==false);
        if(keys?.enterKey.wasPressedThisFrame==true || keys?.numpadEnterKey.wasPressedThisFrame==true ||
            pad?.buttonSouth.wasPressedThisFrame==true) ChooseTitle(choice);
    }

    void ChooseTitle(int index)
    {
        switch(index)
        {
            case 0: StartJourney(); break;
            case 1:
            case 2: ResumeFrom(TitleSave(index).slot); break;
            case 3: OpenOptions(); break;
            case 4: credits=true; break;
            case 5:
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
                break;
        }
    }

    void TitleScreen()
    {
        Folio.Prepare();
        Folio.Veil();
        if(draft!=null) { Options(); return; }
        if(credits) { Home(); return; }
        var old=GUI.matrix;
        float scale=Mathf.Min(Screen.height/728f,Screen.width/1170f);
        GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.084f,Screen.height*.5f-scale*303,0),
            Quaternion.identity,Vector3.one*scale);
        var white=Folio.Snow;
        var amber=Folio.Gold;
        Folio.Text(0,22,510,94,T("Kelrodės","The Broken"),Folio.Display,white);
        Folio.Text(0,98,510,94,T("šukės","Guiding Star"),Folio.Display,white);
        var thread=new Color(1,.76f,.41f,.66f);
        Folio.Line(new Vector2(4,224),new Vector2(126,224),1,thread);
        Folio.Line(new Vector2(188,224),new Vector2(310,224),1,thread);
        Folio.Star(new Vector2(157,224),18,amber);
        for(int i=0;i<2;i++) Folio.Gem(new Vector2(131+52*i,224),5,amber);

        Vector2 pointer=Event.current.mousePosition;
        bool moved=lastPointer!=pointer;
        lastPointer=pointer;
        float y=250;
        for(int i=0;i<TitleItems;i++)
        {
            var save=TitleSave(i);
            var button=save!=null ? new Rect(36,y,462,68) : new Rect(-10,y,329,46);
            y+=button.height+(save!=null ? 8 : 2);
            bool enabled=save==null || save.available;
            if(enabled && moved && button.Contains(pointer)) choice=i;
            bool focus=i==choice;
            if(focus)
            {
                float dx=GameOptions.Current.smooth ? 2*Mathf.Sin(3.2f*Time.unscaledTime):0;
                var arrow=new Vector2(9+dx,button.center.y);
                Folio.Line(arrow-Vector2.right*18,arrow+Vector2.right*12,2,amber);
                Folio.Gem(arrow+Vector2.right*10,8,amber);
                Folio.Gem(arrow-Vector2.right*16,5,amber);
            }
            if(save!=null) DrawSave(button,save,focus,1);
            else
            {
                string text=i switch
                {
                    0 => T("Naujas žygis","New journey"),
                    3 => T("Nustatymai","Settings"),
                    4 => T("Kūrėjai","Credits"),
                    _ => T("Išeiti","Exit")
                };
                Folio.Text(42,button.y,277,button.height,text,Folio.Command,focus?amber:white);
            }
            if(enabled && GUI.Button(button,GUIContent.none,GUIStyle.none)) ChooseTitle(i);
        }
        if(Time.unscaledTime<noticeUntil) Folio.Text(0,600,510,34,notice,Folio.Copy,white);
        GUI.matrix=old;
    }
}
