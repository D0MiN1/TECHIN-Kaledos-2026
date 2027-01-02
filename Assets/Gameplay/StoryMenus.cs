using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class MarketAdventure
{
    WinterDisplay display;
    GameOptions draft, previousScreen;
    float deadline, fpsAverage, openedAt;
    bool credits;
    Vector2 settingsScroll;
    readonly List<Vector2Int> sizes = new();

    void InitializeMenus()
    {
        display=gameObject.AddComponent<WinterDisplay>();
        display.Initialize(this);
        openedAt=Time.unscaledTime;
    }
    void OpenOptions()
    {
        draft=GameOptions.Current.Copy();
        draft.english=English;
        sizes.Clear();
        foreach(var resolution in Screen.resolutions)
        {
            var size=new Vector2Int(resolution.width,resolution.height);
            if(size.x>=800 && size.y>=600 && !sizes.Contains(size)) sizes.Add(size);
        }
        var current=new Vector2Int(draft.width,draft.height);
        if(!sizes.Contains(current)) sizes.Add(current);
        settingsScroll=Vector2.zero;
    }
    void CloseOptions(bool apply)
    {
        if(apply)
        {
            draft.Commit();
            display.Apply(GameOptions.Current);
            SetLanguage(draft.english);
        }
        else if(previousScreen!=null) WinterDisplay.SetScreen(previousScreen);
        draft=null;
        previousScreen=null;
    }
    void StartJourney()
    {
        Story.Begin();
        ReturnToWorld();
        if(!Story.Trail.Route) Notify(T("Žiemos perėja · prie žalio žibinto kairėje", "Winter pass · green lamp on the left"));
    }

    bool MenuInput()
    {
        fpsAverage=Mathf.Lerp(fpsAverage,Time.unscaledDeltaTime,.1f);
        bool escape=Keyboard.current?.escapeKey.wasPressedThisFrame==true;
        if(draft!=null)
        {
            if(escape || (previousScreen!=null && Time.realtimeSinceStartup>=deadline)) CloseOptions(false);
            return true;
        }
        if(credits) { if(escape) credits=false; return true; }
        if (Story && Story.State == JourneyState.NewGame)
        {
            if(afterLoss.HasValue) { ApplyLossRequest(); return true; }
            if(previewKey!=Story.saveKey || previewEnglish!=English) ReadSaves();
            var keyboard = Keyboard.current;
            if(Story.Trail && Story.Trail.Route) NavigateTitle(keyboard,Gamepad.current);
            else if(keyboard!=null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
                StartJourney();
            return true;
        }
        if(Story && Story.State is JourneyState.Playing or JourneyState.Paused &&
            Keyboard.current?.jKey.wasPressedThisFrame==true)
        {
            Switch(page==Page.Journal?Page.World:Page.Journal);
            return true;
        }
        return false;
    }

    static Rect Frame(float width,float height)
    {
        var box=new Rect(0,0,Mathf.Min(width,Screen.width-16),Mathf.Min(height,Screen.height-16));
        box.center=new Vector2(Screen.width*.5f,Screen.height*.5f);
        WinterUI.Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.02f,.045f,.105f,.54f));
        WinterUI.Fill(box,WinterUI.Gold);
        WinterUI.Fill(new Rect(box.x+1,box.y+1,box.width-2,box.height-2),WinterUI.Pine);
        foreach(float x in new[]{box.x+9,box.xMax-9})
            foreach(float y in new[]{box.y+9,box.yMax-9})
            {
                WinterUI.Fill(new Rect(x-6,y-1,12,2),WinterUI.Gold);
                WinterUI.Fill(new Rect(x-1,y-6,2,12),WinterUI.Gold);
            }
        return new Rect(box.x+24,box.y+16,box.width-48,box.height-32);
    }

    void Home()
    {
        var rect=Frame(credits ? 466 : 510,credits ? 496 : 578);
        rect.y+=12*(1-Mathf.SmoothStep(0,1,(Time.unscaledTime-openedAt)*3));
        GUILayout.BeginArea(rect);
        var crest=GUILayoutUtility.GetRect(40,58);
        var center=crest.center;
        var matrix=GUI.matrix;
        for(int i=0;i<4;i++)
        {
            GUIUtility.RotateAroundPivot(45,center);
            float length=i%2==0?13:22;
            WinterUI.Fill(new Rect(center.x-1,center.y-length,2,length*2),WinterUI.Gold);
        }
        GUI.matrix=matrix;
        WinterUI.Fill(new Rect(center.x-5,center.y-5,10,10),WinterUI.Gold);
        WinterUI.Fill(new Rect(center.x-3,center.y-3,6,6),WinterUI.Pine);
        GUILayout.Label(T("KŪČIŲ VAKARAS","CHRISTMAS EVE"),WinterUI.Kicker);
        GUILayout.Label(T("Kelrodės šukės","The broken guiding star"),WinterUI.Title);
        if(credits)
        {
            Body(T("TECHIN 2026  ·  Žiemos nuotykis","TECHIN 2026  ·  Winter adventure"));
            Body(T("Žaidimo kūrimas ir originalūs modeliai · D0MiN1 ir Codex","Game development and original models · D0MiN1 and Codex"));
            Body("Unity 6  ·  Universal Render Pipeline");
            if(Action(T("Grįžti","Back"))) credits=false;
        }
        else
        {
            Body(T("Gruodžio 23-iosios naktį Grinčas sudaužė kelrodę žvaigždę. Iki Kūčių vidurnakčio surink 12 šukių ir įžiebk kelrodį. Pirmasis varpas skamba į šiaurę nuo stovyklos.",
                "On the night of December 23 the Grinch shattered the guiding star. Recover 12 shards and light the beacon before midnight. Listen for the first bell north of camp."));
            GUILayout.Space(10);
            if(GUILayout.Button(T("Naujas žaidimas   [Enter]","New game   [Enter]"),WinterUI.Selected)) StartJourney();
            Folio.Prepare();
            for(int i=1;i<=2;i++)
            {
                var save=TitleSave(i);
                var box=GUILayoutUtility.GetRect(40,59);
                DrawSave(box,save,save.available && box.Contains(Event.current.mousePosition),1);
                if(save.available && GUI.Button(box,GUIContent.none,GUIStyle.none)) ResumeFrom(save.slot);
                GUILayout.Space(4);
            }
            if(Action(T("Nustatymai","Settings"))) OpenOptions();
            if(Action(T("Kūrėjai","Credits"))) credits=true;
            if(Action(T("Išeiti","Exit")))
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
            }
            if(Time.unscaledTime<noticeUntil) Body(notice);
        }
        GUILayout.EndArea();
    }

    int Choice(string name,int current,params string[] values)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(name,WinterUI.Body,GUILayout.Width(210));
        if(Action(values[current]))
        {
            current=(current+1)%values.Length;
            GUI.changed=true;
        }
        GUILayout.EndHorizontal();
        return current;
    }
    bool Toggle(string name,bool value) => Choice(name,value?1:0,T("Išjungta","Off"),T("Įjungta","On"))==1;
    float Slider(string name,float value,float min,float max)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(name,WinterUI.Body,GUILayout.Width(210));
        GUILayout.BeginVertical();
        GUILayout.Space(10);
        float next=GUILayout.HorizontalSlider(value,min,max);
        GUILayout.EndVertical();
        GUILayout.Label(next.ToString("0.##"),WinterUI.Body,GUILayout.Width(58));
        GUILayout.EndHorizontal();
        return next;
    }

    void Options()
    {
        GUILayout.BeginArea(Frame(650,690));
        GUILayout.Label(T("Nustatymai","Settings"),WinterUI.Title);
        if(previousScreen!=null)
        {
            Body(T("Palikti pasirinktą raišką? ","Keep these display settings? ")+Mathf.CeilToInt(deadline-Time.realtimeSinceStartup)+" s");
            if(Action(T("Patvirtinti","Confirm"))) CloseOptions(true);
            if(Action(T("Atkurti","Revert"))) CloseOptions(false);
            GUILayout.EndArea();
            return;
        }
        var o=draft;
        settingsScroll=GUILayout.BeginScrollView(settingsScroll);
        o.english=Choice("Kalba / Language",o.english?1:0,"Lietuvių","English")==1;
        int preset=Choice(T("Kokybė","Quality"),o.profile,"Low","Medium","High","Ultra","Custom");
        if(preset!=o.profile) o.Preset(preset);
        var size=new Vector2Int(o.width,o.height);
        GUILayout.BeginHorizontal();
        GUILayout.Label(T("Raiška","Resolution"),WinterUI.Body,GUILayout.Width(210));
        if(Action(o.width+" × "+o.height))
        {
            var next=sizes[(sizes.IndexOf(size)+1)%sizes.Count];
            o.width=next.x; o.height=next.y;
        }
        GUILayout.EndHorizontal();
        var modes=new[]{FullScreenMode.ExclusiveFullScreen,FullScreenMode.FullScreenWindow,FullScreenMode.Windowed};
        o.mode=modes[Choice(T("Ekranas","Display"),Mathf.Max(0,System.Array.IndexOf(modes,o.mode)),
            T("Visas ekranas","Fullscreen"),T("Be rėmelių","Borderless"),T("Langas","Windowed"))];
        o.vsync=Toggle("V-Sync",o.vsync);
        if(!o.vsync)
        {
            int[] rates={30,60,90,120,144,165,240,-1};
            o.fps=rates[Choice(T("Kadrų riba","FPS limit"),System.Array.IndexOf(rates,o.fps),"30","60","90","120","144","165","240","∞")];
        }
        o.counter=Toggle(T("FPS skaitiklis","FPS counter"),o.counter);
        bool changed=GUI.changed;
        GUI.changed=false;
        o.scale=Slider(T("Vaizdo mastelis","Render scale"),o.scale,.5f,1.5f);
        o.mip=Choice(T("Tekstūros","Textures"),o.mip,"100%","50%","25%");
        o.shadows=Choice(T("Šešėliai","Shadows"),o.shadows,T("Išjungta","Off"),T("Ryškūs","Hard"),T("Švelnūs","Soft"));
        o.shadowDistance=Slider(T("Šešėlių nuotolis","Shadow distance"),o.shadowDistance,10,120);
        o.view=Slider(T("Matymo nuotolis","View distance"),o.view,45,300);
        o.lod=Slider(T("Detalumas","LOD bias"),o.lod,.4f,3);
        o.post=Toggle(T("Vaizdo efektai","Post-processing"),o.post);
        if(o.post)
        {
            o.aa=Choice(T("Glotninimas","Anti-aliasing"),o.aa,T("Išjungta","Off"),"FXAA","SMAA");
            o.bloom=Toggle(T("Švytėjimas","Bloom"),o.bloom);
        }
        if(display.HasAO) o.ao=Toggle(T("Aplinkos šešėliai","Ambient occlusion"),o.ao);
        if(TryGetComponent<ToonVillage>(out _))
        {
            o.inkWidth=Slider(T("Kontūrai (0 išjungia)","Outlines (0 disables)"),o.inkWidth,0,2);
            o.toonAccents=Toggle(T("Pašvaistė, vėjas ir blyksniai","Aurora, wind and glints"),o.toonAccents);
        }
        o.fog=Toggle(T("Rūkas","Fog"),o.fog);
        o.particles=Slider(T("Sniego tankis","Snow density"),o.particles,0,1.5f);
        if(GUI.changed) o.profile=4;
        GUI.changed|=changed;
        GUILayout.Label(T("VALDYMAS IR GARSAS","CONTROLS AND SOUND"),WinterUI.Kicker);
        Key[] bindings={Key.E,Key.F,Key.R};
        o.interact=bindings[Choice(T("Sąveika","Interact"),System.Array.IndexOf(bindings,o.interact),"E","F","R")];
        o.sensitivity=Slider(T("Pelės jautrumas","Mouse sensitivity"),o.sensitivity,.1f,3);
        if(display.Perspective) o.fov=Slider("FOV",o.fov,40,110);
        o.smooth=Toggle(T("Kameros glodinimas","Camera smoothing"),o.smooth);
        o.master=Slider(T("Bendras garsas","Master"),o.master,0,1);
        o.music=Slider(T("Muzika","Music"),o.music,0,1);
        o.effects=Slider(T("Efektai","Effects"),o.effects,0,1);
        o.ambient=Slider(T("Aplinka","Ambient"),o.ambient,0,1);
        GUILayout.EndScrollView();
        GUILayout.BeginHorizontal();
        if(Action(T("Numatytieji","Restore defaults"))) draft=GameOptions.Defaults();
        if(Action(T("Atšaukti","Cancel"))) CloseOptions(false);
        if(GUILayout.Button(T("Taikyti","Apply"),WinterUI.Selected))
        {
            if(o.width!=GameOptions.Current.width || o.height!=GameOptions.Current.height || o.mode!=GameOptions.Current.mode)
            {
                previousScreen=GameOptions.Defaults();
                deadline=Time.realtimeSinceStartup+15;
                WinterDisplay.SetScreen(o);
            }
            else CloseOptions(true);
        }
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }
}
