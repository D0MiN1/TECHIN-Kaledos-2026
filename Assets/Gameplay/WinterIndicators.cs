using UnityEngine;
using static UnityEngine.Mathf;
using static Folio;

public sealed partial class WorldRoute
{
    enum Mark { Heart, Flame, Bolt, Bread, Drop, Moon, Shard, Key, Bell, Wave }
    static Texture2D marks, shadow;
    static GUIStyle figure, right, smallRight, detail;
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
        smallRight=new GUIStyle(detail){alignment=TextAnchor.MiddleRight};
        const int n=64;
        shadow=new Texture2D(n,n,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
        marks=new Texture2D(n*10,n,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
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
            Pixel(Mark.Flame,(Within(x,y,12,14,7.5f) || (y>1.5f && y<15 && Abs(x-14+y*.36f)<y*.46f) ||
                (x>15 && x<18.6f && y>26-x && y<16)) && !(y>12 && Abs(x-12)<(y-12)*.36f));
            Pixel(Mark.Bolt,(y>2 && y<13 && x>14-y*.81f && x<18-y*.5f) ||
                (y>=11 && y<22 && x>14-y*.30f && x<29-y*.98f));
            Pixel(Mark.Bread,Within(Clamp(x,7,17),Clamp(y,11,14),x,y,4.88f) &&
                !(y<11 && Repeat(x+.44f*y,5.2f)<1.4f && x>5 && x<19));
            Pixel(Mark.Drop,Within(x,y,12,14.7f,6.8f) || y>1 && y<15 && dx<(y-1)*.52f);
            Pixel(Mark.Moon,Within(x,y,12,12,9.5f) && !Within(x,y,16,8,8.8f));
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
        var uv=new Rect((int)mark*.1f,0,.1f,1);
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
    public void JourneyHud(float stamina)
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
        Corner(0,h-227,421,-227);
        Corner(w-308,h-165,-308,-165);
        InkText(33,26,360,player.T(lt[region],en[region]),figure,Snow);
        string sky=winter.Inside?player.T("Pastogė","Shelter"):(player.English?weatherEN:weatherLT)[(int)winter.Sky];
        InkText(34,58,324,sky+"   "+RoundToInt(v.FeelsLike)+"°C     ·     M  "+player.T("Atlasas","Map"),detail,paper);

        InkText(w-205,25,170,$"{time/60:00}:{time%60:00}",right,v.MinutesLeft<30?Rose:Snow);
        Icon(Mark.Shard,w-121,64,23,Gold);
        InkText(w-100,58,64,$"{story.Count} / 12",smallRight,Gold);

        void Row(Mark mark,int index,float value,Color tint)
        {
            float y=h-138+index*29;
            Icon(mark,30,y-12,24,tint);
            WinterUI.Fill(new Rect(65,y-4,161,8),outline);
            WinterUI.Fill(new Rect(67,y-2,157*Clamp01(value),4),tint);
            InkText(232,y-17,52,$"{value:0%}",smallRight,Snow);
        }
        Row(Mark.Heart,0,v.Health,health);
        Row(Mark.Flame,1,v.Warmth,v.Warmth<winter.Balance.criticalWarmth?Rose:Gold);
        Row(Mark.Bolt,2,stamina,Mint);
        void Need(Mark mark,float x,float value)
        {
            Color tint=value>.8f?health:paper;
            Icon(mark,x,h-55,21,tint);
            InkText(x+26,h-62,55,$"{value:0%}",detail,tint);
        }
        Need(Mark.Bread,32,v.Hunger); Need(Mark.Drop,120,v.Thirst); Need(Mark.Moon,203,v.Fatigue);
        if(v.Warmth<=winter.Balance.criticalWarmth) InkText(32,h-193,300,player.T("Šąli! Rask šilumos.","Freezing! Find heat."),detail,health);

        bool locked=story.Trail.Gate.Locked;
        InkText(w-246,h-94,178,locked?player.T("Raktas","Key")+$"   {story.Trail.Gate.Count}/3" :
            player.T("Varpai","Bells")+$"   {Voices}/3",smallRight,Gold);
        Icon(locked?Mark.Key:Mark.Bell,w-56,h-89,23,Gold);
        InkText(w-265,h-61,197,"Q   "+player.T("Aidas","Echo")+(Cooldown>0?$"   {CeilToInt(Cooldown)} s":""),smallRight,paper);
        Icon(Mark.Wave,w-57,h-56,24,Cooldown>0?Muted:Mint);
        GUI.matrix=old;
    }
}
