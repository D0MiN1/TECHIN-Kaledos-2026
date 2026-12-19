using UnityEngine;

// Shared ink, pin shapes and type used by the title screen, compass and traveller's atlas.
internal static class Folio
{
    internal static readonly Color Ink=new(.029f,.066f,.127f,.94f), Gold=new(1,.795f,.456f),
        Snow=new(1,.963f,.862f), Mint=new(.36f,.94f,.87f), Muted=new(.685f,.785f,.882f);
    internal static GUIStyle Display,Heading,Small,Copy,Middle,Command,Primary;
    static Texture2D veil;
    internal static void Prepare()
    {
        WinterUI.Prepare();
        if(veil && Display!=null && Display.font) return;
        Display=new GUIStyle(WinterUI.Title){fontSize=57,wordWrap=false};
        Heading=new GUIStyle(Display){fontSize=25};
        Small=new GUIStyle(WinterUI.Kicker){fontSize=13,wordWrap=false};
        Copy=new GUIStyle(WinterUI.Body){fontSize=16,wordWrap=true};
        Middle=new GUIStyle(Small){alignment=TextAnchor.MiddleCenter};
        Command=new GUIStyle(WinterUI.Button){alignment=TextAnchor.MiddleLeft,fontSize=17,
            padding=new RectOffset(20,12,4,4)};
        Primary=new GUIStyle(Command);
        Primary.normal.background=WinterUI.Selected.normal.background;
        Primary.normal.textColor=Ink;
        veil=new Texture2D(128,1,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
        for(int i=0;i<128;i++) veil.SetPixel(i,0,new Color(.026f,.061f,.13f,.99f-.99f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(30,124,i))));
        veil.Apply();
    }
    internal static void Veil()=>GUI.DrawTexture(new Rect(0,0,Mathf.Max(676,Screen.width*.69f),Screen.height),veil);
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
    Texture2D titleArt;

    void TitleScreen()
    {
        Folio.Prepare();
        if(!titleArt) titleArt=Resources.Load<Texture2D>("WinterTitle");
        float w=Screen.width,h=Screen.height;
        WinterUI.Fill(new Rect(0,0,w,h),Folio.Ink);
        if(titleArt)
        {
            float scale=Mathf.Max(w/titleArt.width,h/titleArt.height);
            float width=titleArt.width*scale,height=titleArt.height*scale;
            GUI.DrawTexture(new Rect((w-width)*.72f,(h-height)*.19f,width,height),titleArt);
        }
        // Keep the illustration behind the whole title flow, including settings and credits.
        if(Event.current.type==EventType.Repaint)
        {
            float t=Time.unscaledTime-openedAt;
            int flakes=Mathf.RoundToInt(65*GameOptions.Current.particles);
            for(int i=0;i<flakes;i++)
            {
                float size=1+i%3;
                float x=Mathf.Repeat(i*.618034f+.012f*Mathf.Sin(t*.61f+i),1);
                float y=Mathf.Repeat(i*.41421f+t*(.012f+size*.009f),1);
                WinterUI.Fill(new Rect(w*x,h*y,size,size),new Color(.84f,.95f,1,.28f+size*.12f));
            }
        }
        var color=GUI.color;
        GUI.color=new Color(1,1,1,w/h<1.46f?.88f:.54f);
        Folio.Veil();
        GUI.color=color;
        if(draft!=null) Options();
        else if(credits) Home();
        else Frontispiece();
    }

    void Frontispiece()
    {
        var old=GUI.matrix;
        float scale=Mathf.Min(Screen.height/694f,Screen.width/974f,1.38f);
        GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.068f,Screen.height*.5f-scale*323,0),Quaternion.identity,Vector3.one*scale);
        Folio.Star(new Vector2(26,42),23,Folio.Gold);
        Folio.Line(new Vector2(65,42),new Vector2(166,42),1,Folio.Gold);
        Folio.Text(187,30,290,24,T("K Ū Č I Ų   V A K A R A S","C H R I S T M A S   E V E"),Folio.Small,Folio.Gold);
        Folio.Text(0,78,540,80,T("Kelrodės","The Broken"),Folio.Display,Folio.Snow);
        Folio.Text(0,138,540,80,T("šukės","Guiding Star"),Folio.Display,Folio.Gold);
        Folio.Text(3,232,389,80,T("Grinčas užrakino miestelį. Trys varpai saugo raktą. Iki vidurnakčio surink dvylika kelrodės žvaigždės šukių.",
            "The village is sealed. Three bells hold the key. Recover twelve pieces of the guiding star before midnight."),Folio.Copy,Folio.Snow);
        if(GUI.Button(new Rect(4,333,355,52),T("Naujas žygis       [Enter]","New journey       [Enter]"),Folio.Primary)) StartJourney();
        GUI.enabled=Story.CanResume;
        if(GUI.Button(new Rect(4,393,355,48),T("Tęsti žygį","Continue journey"),Folio.Command) && !Story.LoadCheckpoint())
            Notify(T("Nepavyko atkurti žygio.","No readable checkpoint."));
        GUI.enabled=true;
        if(GUI.Button(new Rect(4,449,355,42),T("Nustatymai","Settings"),Folio.Command)) OpenOptions();
        if(GUI.Button(new Rect(4,499,355,42),T("Kūrėjai","Credits"),Folio.Command)) credits=true;
        if(GUI.Button(new Rect(4,549,355,42),T("Išeiti","Exit"),Folio.Command))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
        Folio.Text(4,610,480,28,Time.unscaledTime<noticeUntil?notice:"TECHIN     /     2026",Folio.Small,Folio.Muted);
        GUI.matrix=old;
    }
}
