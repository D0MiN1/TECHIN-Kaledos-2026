using UnityEngine;
using static UnityEngine.Mathf;
using static Folio;

public sealed partial class WorldRoute
{
    enum Mark { Heart, Shard, Key, Bell, Wave }
    static Texture2D marks, shadow;
    static GUIStyle figure, right, smallRight, detail, prompt;
    static readonly Color outline=new(.022f,.051f,.096f,.89f);
    static readonly Color paper=new(.95f,.97f,1);
    static readonly Color health=new(1,.44f,.38f);

    // Silhouettes in a 24-unit square. Bake them together once, including transparent gutters.
    static void PrepareMarks()
    {
        Prepare();
        if(marks && figure!=null && figure.font) return;
        figure=new GUIStyle(Heading){fontSize=28};
        right=new GUIStyle(figure){alignment=TextAnchor.MiddleRight};
        detail=new GUIStyle(Copy){fontSize=16,wordWrap=false,padding=new RectOffset(),alignment=TextAnchor.MiddleLeft};
        prompt=new GUIStyle(detail){alignment=TextAnchor.MiddleCenter,fontSize=18,wordWrap=true};
        smallRight=new GUIStyle(detail){alignment=TextAnchor.MiddleRight};
        const int n=64;
        shadow=new Texture2D(n,n,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
        marks=new Texture2D(n*5,n,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
        bool Within(float x,float y,float a,float b,float r)=>(x-a)*(x-a)+(y-b)*(y-b)<r*r;
        for(int j=0;j<n;j++)
        for(int i=0;i<n;i++)
        {
            float u=(i+.5f)/n,v=(j+.5f)/n;
            float x=u*24,y=v*24;
            float dx=Abs(x-12),dy=Abs(y-12);
            float fade=(1-SmoothStep(0,1,InverseLerp(.08f,1,u)))*(1-SmoothStep(0,1,InverseLerp(.14f,1,v)));
            shadow.SetPixel(i,j,new Color(.006f,.031f,.076f,fade*.88f));
            void Pixel(Mark mark,bool fill)=>marks.SetPixel(n*(int)mark+i,n-1-j,new Color(1,1,1,fill?1:0));
            Pixel(Mark.Heart,Within(dx,y,4.55f,8.35f,5.25f) || y>8 && dx<(21.5f-y)*.827f && dx<9.5f);
            Pixel(Mark.Shard,dx+dy*.66f<7.05f && (x<11.45f || x>13 && y>10 || y<9 && x>12));
            Pixel(Mark.Key,(Within(x,y,16.3f,7.7f,5.9f) && !Within(x,y,16.3f,7.7f,2.95f)) ||
                (x>2 && x<14 && Abs(x+y-23)<2.06f) || (Within(x,y,6,20,2.25f) || Within(x,y,9.6f,16.6f,1.67f)));
            Pixel(Mark.Bell,Within(x,y,12,19,2.3f) || (y<17 && y>4 && dx<3.2f+y*y*.018f) || Within(x,y,12,8,5));
            float d=Sqrt(dx*dx+dy*dy);
            Pixel(Mark.Wave,d<2 || (dy<dx*.91f && (Abs(d-6)<1.1f || Abs(d-10)<1)));
        }
        marks.Apply(false,true); shadow.Apply(false,true);
    }

    static void Corner(float x,float y,float w,float h)
    {
        GUI.DrawTextureWithTexCoords(new Rect(x,y,Abs(w),Abs(h)),shadow,new Rect(w>0?0:1,h>0?1:0,Sign(w),-Sign(h)));
    }

    static void Icon(Mark mark,float x,float y,float size,Color color)
    {
        var old=GUI.color;
        var uv=new Rect((int)mark*.2f,0,.2f,1);
        GUI.color=outline;
        GUI.DrawTextureWithTexCoords(new Rect(x+1,y+1.6f,size,size),marks,uv);
        GUI.color=color;
        GUI.DrawTextureWithTexCoords(new Rect(x,y,size,size),marks,uv);
        GUI.color=old;
    }
    static void InkText(float x,float y,float width,string text,GUIStyle font,Color col)
    {
        Text(x+1,y+1.5f,width,34,text,font,outline);
        Text(x,y,width,34,text,font,col);
    }
    public void JourneyHud(string notice, float remaining)
    {
        if(AtlasOpen || Event.current.type!=EventType.Repaint || region<0) return;
        PrepareMarks();
        var old=GUI.matrix;
        float scale=Min(Screen.width/1110f,Screen.height/782f);
        float w=Screen.width/scale,h=Screen.height/scale;
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        var winter=player.Supplies.Winter;
        var v=winter.Vitals;
        int time=1440-CeilToInt(v.MinutesLeft);
        Corner(0,0,452,156);
        Corner(w-353,0,-353,156);
        Corner(0,h-133,382,-133);
        Corner(w-308,h-165,-308,-165);
        InkText(33,26,360,player.T(lt[region],en[region]),figure,Snow);
        string sky=winter.Inside?player.T("Pastogė","Shelter"):(player.English?weatherEN:weatherLT)[(int)winter.Sky];
        InkText(34,58,324,sky+"     ·     M  "+player.T("Atlasas","Map"),detail,paper);

        if(winter.ClockScale>1) InkText(w-302,29,127,"×2",smallRight,Rose);
        InkText(w-205,25,170,$"{time/60:00}:{time%60:00}",right,v.MinutesLeft<30?Rose:Snow);
        Icon(Mark.Shard,w-121,64,23,Gold);
        InkText(w-100,58,64,$"{story.Count} / 12",smallRight,Gold);

        float saved=story.AutosaveNoticeUntil-Time.unscaledTime;
        if(saved>0)
        {
            var tint=GUI.color;
            bool failed=story.AutosaveFailed;
            GUI.color=new Color(1,1,1,SmoothStep(0,1,saved/.4f));
            var message=failed ? player.T("Nepavyko išsaugoti","Autosave failed")
                               : player.T("Automatiškai išsaugota","Autosaved");
            InkText(w-260,89,224,message,smallRight,failed?Rose:Mint);
            GUI.color=tint;
        }

        if(remaining>0 && !string.IsNullOrEmpty(notice))
        {
            var tint=GUI.color;
            float width=Min(w-548,608);
            float fade=SmoothStep(0,1,Min(remaining/.38f,(3-remaining)/.14f));
            GUI.color=new Color(1,1,1,fade);
            Corner(w*.5f-width*.62f,0,-width*.62f,122);
            Corner(w*.5f,0,width*.62f,122);
            Text((w-width)*.5f+1,19,width,56,notice,prompt,outline);
            Text((w-width)*.5f,17,width,56,notice,prompt,Snow);
            GUI.color=tint;
        }

        Icon(Mark.Heart,30,h-61,30,health);
        WinterUI.Fill(new Rect(68,h-51,158,10),outline);
        WinterUI.Fill(new Rect(70,h-49,154*Clamp01(v.Health),6),health);
        InkText(226,h-63,53,$"{v.HealthPercent}%",smallRight,Snow);

        var hound=story.Trail.Hound;
        if(hound!=null && (hound.Missing || hound.Closing))
        {
            var offset=hound.Dog.position-transform.position;
            int metres=Max(1,RoundToInt(offset.magnitude));
            if(hound.Missing || offset.sqrMagnitude<=144)
            {
                var cameraSpace=Camera.main.transform.InverseTransformDirection(offset);
                string direction=Abs(cameraSpace.x)>Abs(cameraSpace.z) ?
                    (cameraSpace.x<0?player.T("kairėje","left"):player.T("dešinėje","right")) :
                    (cameraSpace.z>0?player.T("priekyje","ahead"):player.T("už tavęs","behind"));
                string label=hound.Missing?player.T("Batas","Boot"):player.T("Šuo","Hound");
                InkText(32,h-96,310,$"{label} {direction}  ·  {metres} m",detail,hound.Missing?Gold:Snow);
            }
        }
        bool locked=story.Trail.Gate.Locked;
        InkText(w-246,h-94,178,locked?player.T("Raktas","Key")+$"   {story.Trail.Gate.Count}/3" :
            player.T("Varpai","Bells")+$"   {Voices}/3",smallRight,Gold);
        Icon(locked?Mark.Key:Mark.Bell,w-56,h-89,23,Gold);
        InkText(w-265,h-61,197,"Q   "+player.T("Aidas","Echo")+(Cooldown>0?$"   {CeilToInt(Cooldown)} s":""),smallRight,paper);
        Icon(Mark.Wave,w-57,h-56,24,Cooldown>0?Muted:Mint);
        GUI.matrix=old;
    }
}
