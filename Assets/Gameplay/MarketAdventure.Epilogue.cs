using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

// A separate spread for the clock and the box keeps gameplay suspended through journal navigation.
// Only the completed MainWorld mission can turn past the letter.
public sealed partial class MarketAdventure
{
    Page returnPage;
    bool clockPrint;
    int chapter;
    float turnedAt;
    Texture2D memories, night, guidingStar;
    GUIStyle chapterTitle, chapterText, inscription, smallCaps, command;
    public bool ReadingKeepsake => page==Page.Keepsake;
    public int EpiloguePage => Story && Story.State==JourneyState.Victory && Story.Trail && Story.Trail.Route ? chapter : -1;
    bool ReadingStory => ReadingKeepsake || EpiloguePage>=0;

    internal void OpenKeepsake(bool photo)
    {
        if(!Story || Story.State is not (JourneyState.Playing or JourneyState.Paused)) return;
        returnPage=page==Page.Journal ? Page.Journal : Page.World;
        clockPrint=photo;
        Switch(Page.Keepsake);
        TurnTo(0);
    }

    StarRekindling reunion;
    public bool Rekindling => reunion!=null;
    internal float StarLight => reunion?.Light ?? 0;

    void EndReunion()
    {
        if(reunion==null) return;
        reunion.Dispose();
        reunion=null;
        turnedAt=Time.unscaledTime;
    }

    void DrawReunion()
    {
        float fade=Min(reunion.Age/.38f,(StarRekindling.Duration-reunion.Age)/.55f);
        if(fade<1) WinterUI.Fill(new Rect(0,0,Screen.width,Screen.height),
            new Color(.009f,.025f,.075f,1-SmoothStep(0,1,fade)));
        if(reunion.Age>.45f && Event.current.type==EventType.MouseDown)
        {
            Event.current.Use();
            EndReunion();
        }
    }

    void TurnTo(int index,bool skip=false)
    {
        EndReunion();
        if(!skip && EpiloguePage==WinterStory.Pages-2 && index==WinterStory.Pages-1)
        {
            var lens=Camera.main;
            var sky=Resources.Load<Shader>("RekindledSky");
            var glass=Resources.Load<Shader>("StarGlass");
            if(lens && sky && glass && sky.isSupported && glass.isSupported)
                reunion=new StarRekindling(lens,sky,glass);
        }
        chapter=Clamp(index,0,WinterStory.Pages-1);
        turnedAt=Time.unscaledTime;
    }

    void CloseStory()
    {
        if(ReadingKeepsake) Switch(returnPage);
        else if(chapter==WinterStory.Pages-1) RestartScene();
    }

    void ReadInput()
    {
        var kb=Keyboard.current;
        var pad=Gamepad.current;
        bool back=kb?.escapeKey.wasPressedThisFrame==true || pad?.buttonEast.wasPressedThisFrame==true;
        bool confirm=kb?.enterKey.wasPressedThisFrame==true || kb?.numpadEnterKey.wasPressedThisFrame==true ||
            pad?.buttonSouth.wasPressedThisFrame==true;
        if(Rekindling)
        {
            if(kb?.leftArrowKey.wasPressedThisFrame==true || pad?.dpad.left.wasPressedThisFrame==true)
                TurnTo(chapter-1);
            else if(back || confirm || kb?.rightArrowKey.wasPressedThisFrame==true ||
                pad?.dpad.right.wasPressedThisFrame==true || reunion.Age>=StarRekindling.Duration)
                EndReunion();
            else reunion.Sample(reunion.Age+Time.unscaledDeltaTime);
            return;
        }
        if(ReadingKeepsake)
        {
            if(back || confirm || kb?.jKey.wasPressedThisFrame==true) CloseStory();
            return;
        }
        if(kb?.leftArrowKey.wasPressedThisFrame==true || pad?.dpad.left.wasPressedThisFrame==true)
            TurnTo(Max(0,chapter-1));
        else if(chapter<WinterStory.Pages-1)
        {
            if(confirm || kb?.rightArrowKey.wasPressedThisFrame==true || pad?.dpad.right.wasPressedThisFrame==true)
                TurnTo(chapter+1);
            else if(back) TurnTo(WinterStory.Pages-1,true);
        }
        else if(kb?.rKey.wasPressedThisFrame==true || pad?.buttonWest.wasPressedThisFrame==true)
            TurnTo(0);
        else if(confirm || back) CloseStory();
    }

    void PrepareStory()
    {
        if(!memories) memories=Resources.Load<Texture2D>("WinterMemories");
        if(!night)
        {
            night=new Texture2D(128,80,TextureFormat.RGBA32,false)
                {wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
            var start=new Color(.018f,.045f,.095f);
            var end=new Color(.07f,.22f,.26f);
            for(int y=0;y<80;y++)
            for(int x=0;x<128;x++)
            {
                float dx=(x-36)/91f,dy=(y-49)/62f;
                night.SetPixel(x,y,Color.Lerp(end,start,SmoothStep(0,1,dx*dx+dy*dy)));
            }
            night.Apply(false,true);
        }
        if(chapterTitle!=null && chapterTitle.font==WinterUI.Title.font && chapterText.font==WinterUI.Body.font) return;
        GUIStyle Style(GUIStyle basis,TextAnchor anchor)=>new(basis)
            {alignment=anchor,padding=new RectOffset(),margin=new RectOffset(),wordWrap=true};
        chapterTitle=Style(WinterUI.Title,TextAnchor.UpperLeft);
        chapterText=Style(WinterUI.Body,TextAnchor.UpperLeft);
        inscription=Style(WinterUI.Title,TextAnchor.UpperLeft);
        inscription.fontStyle=FontStyle.Italic;
        smallCaps=Style(WinterUI.Kicker,TextAnchor.MiddleLeft);
        smallCaps.wordWrap=false;
        command=Style(WinterUI.Button,TextAnchor.MiddleCenter);
        command.wordWrap=false;
        command.normal.background=null;
        command.hover.background=null;
        command.active.background=null;
    }

    static void Fit(GUIStyle font,string value,Rect box,int size)
    {
        var label=new GUIContent(value);
        font.fontSize=size;
        while(font.fontSize>10 && font.CalcHeight(label,box.width)>box.height-1) font.fontSize--;
    }

    bool StoryButton(Rect box,string label,bool primary,Color accent)
    {
        bool over=box.Contains(Event.current.mousePosition);
        var tint=primary ? (over?Folio.Snow:accent) : (over?accent:Folio.Snow);
        if(primary) WinterUI.Fill(box,tint);
        else if(over) WinterUI.Fill(box,new Color(.22f,.55f,.59f,.14f));
        command.fontSize=RoundToInt(box.height*.35f);
        var content=new GUIContent(label);
        while(command.fontSize>10 && command.CalcSize(content).x>box.width-10) command.fontSize--;
        Folio.Text(box.x,box.y,box.width,box.height,label,command,primary?Folio.Ink:tint);
        return GUI.Button(box,GUIContent.none,GUIStyle.none);
    }

    // Fold each 72-degree sector onto a single facet. The halo fades to zero at the texture edge.
    static Texture2D MakeGuidingStar()
    {
        const int size=160;
        const float sector=PI/5;
        var pixels=new Color32[size*size];
        float invSin=1/Sin(sector);
        var amber=new Color(1,.54f,.105f);
        var glow=new Color(.18f,1,.71f);
        for(int i=0;i<pixels.Length;i++)
        {
            float x=(i%size+.5f)*2/size-1,y=(i/size+.5f)*2/size-1;
            float radius=Sqrt(x*x+y*y);
            float a=Repeat(Atan2(x,y)+sector,2*sector)-sector;
            float edge=radius*2.35f*invSin*(Sin(sector-Abs(a))+Sin(Abs(a))/.44f);
            var facet=Color.Lerp(Color.white,a>0?Folio.Gold:amber,edge*.9f);
            if(edge>.84f) facet=Folio.Snow;
            float falloff=Clamp01(1-radius);
            glow.a=.88f*falloff*falloff;
            pixels[i]=Color.Lerp(glow,facet,Clamp01((1.04f-edge)*18));
        }
        var texture=new Texture2D(size,size,TextureFormat.RGBA32,false)
            {wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
        texture.SetPixels32(pixels);
        texture.Apply(false,true);
        return texture;
    }

    void Illustration(Rect photo,int cell,float age,Color accent)
    {
        float s=photo.width;
        WinterUI.Fill(new Rect(photo.x-7,photo.y-7,s+14,s+14),new Color(.005f,.016f,.045f,.63f));
        WinterUI.Fill(new Rect(photo.x-2,photo.y-2,s+4,s+4),accent);
        // Keep UVs inside each quadrant, including the block-compressed border.
        float inset=.005f;
        var uv=new Rect(cell%2*.5f+inset,cell<2?.5f+inset:inset,.5f-2*inset,.5f-2*inset);
        if(memories) GUI.DrawTextureWithTexCoords(photo,memories,uv);
        for(int i=0;i<4;i++)
        {
            var p=new Vector2(i%2==0?photo.x:photo.xMax,i<2?photo.y:photo.yMax);
            Folio.Gem(p,10,accent);
            Folio.Gem(p,5,Folio.Ink);
        }
        if(cell!=3 || Event.current.type!=EventType.Repaint) return;

        // Twelve facets come together over the sleigh. Keep the final reflection green.
        var star=photo.position+new Vector2(s*.52f,s*.159f);
        float light=SmoothStep(0,1,Clamp01((age-.8f)/.66f));
        for(int i=0;i<12 && light<1;i++)
        {
            float a=i*PI/6;
            float t=SmoothStep(0,1,Clamp01((age-.052f*i)/.69f));
            var d=new Vector2(Cos(a),Sin(a))*s;
            var point=star+d*Lerp(.136f,.01f,t);
            var color=i%3==0 ? Folio.Mint : Folio.Gold;
            Folio.Gem(point,s*.014f,color);
            if(t>.6f) Folio.Line(star,point,Max(1,s*.004f),color);
        }
        if(light>0)
        {
            if(!guidingStar) guidingStar=MakeGuidingStar();
            float radius=s*.128f*light;
            GUI.DrawTexture(new Rect(star.x-radius,star.y-radius,radius*2,radius*2),guidingStar);
        }
    }

    void StorySpread()
    {
        PrepareStory();
        bool ending=EpiloguePage>=0;
        bool last=ending && chapter==WinterStory.Pages-1;
        bool print=!ending && clockPrint;
        var spread=print ? WinterStory.Photograph(English) : WinterStory.Chapter(chapter,English);
        float age=GameOptions.Current.smooth ? Time.unscaledTime-turnedAt : 5;
        float w=Screen.width,h=Screen.height;
        bool vertical=w/h<1.17f;
        float unit=vertical ? Min(w/690f,h/1030f) : Min(w/1180f,h/620f);
        float width=vertical?620:1080, height=vertical?960:520;
        float ox=(w-width*unit)/2, oy=(h-height*unit)/2;
        GUI.DrawTexture(new Rect(0,0,w,h),night);
        var accent=last?Folio.Mint:Folio.Gold;
        float side=(vertical?380:488)*unit;
        float x=ox+(vertical?0:552)*unit, y=oy+(vertical?432:0)*unit;
        float column=(vertical?620:528)*unit;
        float left=vertical?(w-side)/2:ox;
        float top=oy+(vertical?0:16)*unit;
        float bottom=oy+height*unit;
        smallCaps.fontSize=Max(10,RoundToInt(14*unit));
        if(Event.current.type==EventType.Repaint) Illustration(new Rect(left,top,side,side),spread.picture,last?5:age,accent);

        string label=ending?T("KŪČIŲ NAKTIS","CHRISTMAS EVE"):print?T("SENOS DIRBTUVĖS","OLD WORKSHOP"):T("GRINČO OLA","THE CAVE");
        Folio.Star(new Vector2(x+10*unit,y+16*unit),10*unit,accent);
        Folio.Text(x+32*unit,y,column*.7f,32*unit,label,smallCaps,accent);
        if(ending)
        {
            float p=x+column-117*unit;
            for(int i=0;i<WinterStory.Pages;i++)
            {
                Folio.Gem(new Vector2(p+i*21*unit,y+16*unit),i==chapter?10*unit:6*unit,
                    i<=chapter?accent:new Color(.24f,.37f,.46f));
            }
            Folio.Text(x+column-34*unit,y,60*unit,32*unit,$"{chapter+1} / {WinterStory.Pages}",smallCaps,Folio.Muted);
        }
        var title=new Rect(x,y+47*unit,column,67*unit);
        Fit(chapterTitle,spread.title,title,RoundToInt(43*unit));
        Folio.Text(title.x,title.y,column,title.height,spread.title,chapterTitle,Folio.Snow);
        WinterUI.Fill(new Rect(x,y+119*unit,column,Max(1,unit)),new Color(.67f,.77f,.81f,.25f));

        var content=new Rect(x,y+144*unit,column,bottom-y-229*unit);
        bool hasNote=spread.closing.Length>0;
        float noteHeight=hasNote? (chapter==0 && !print?159:100)*unit : 0;
        var body=new Rect(content.x,content.y,column,content.height-noteHeight);
        Fit(chapterText,spread.body,body,RoundToInt(22*unit));
        Folio.Text(x,body.y,column,body.height,spread.body,chapterText,Folio.Snow);
        if(hasNote)
        {
            var note=new Rect(x+19*unit,body.yMax+9*unit,column-24*unit,noteHeight-9*unit);
            Fit(inscription,spread.closing,note,RoundToInt((chapter==0?24:23)*unit));
            WinterUI.Fill(new Rect(x,note.y+4*unit,Max(2,2*unit),note.height-10*unit),accent);
            Folio.Text(note.x,note.y,note.width,note.height,spread.closing,inscription,accent);
        }

        float bar=bottom-53*unit;
        string next=last?T("Į pagrindinį meniu","Main menu"):ending?
            (chapter==2?T("Sujungti šukes","Join the shards"):T("Toliau","Continue")):
            returnPage==Page.Journal?T("Į žurnalą","Back to journal"):T("Grįžti į žaidimą","Return to game");
        bool advance=StoryButton(new Rect(x+column-236*unit,bar,236*unit,53*unit),next+"    ›",true,accent);
        bool previous=ending && chapter>0 &&
            StoryButton(new Rect(x,bar,105*unit,53*unit),T("‹  Atgal","‹  Back"),false,accent);
        bool jump=ending && StoryButton(new Rect(x+(chapter==0?0:114)*unit,bar,149*unit,53*unit),
            last?T("Skaityti vėl","Read again"):T("Praleisti","Skip"),false,accent);
        if(!ending) Folio.Text(x,bar,column*.52f,53*unit,T("ESC    Uždaryti","ESC    Close"),smallCaps,Folio.Muted);
        if(previous) TurnTo(chapter-1);
        else if(jump) TurnTo(last?0:WinterStory.Pages-1,true);
        else if(advance)
        {
            if(!ending || last) CloseStory();
            else TurnTo(chapter+1);
        }
    }
}
