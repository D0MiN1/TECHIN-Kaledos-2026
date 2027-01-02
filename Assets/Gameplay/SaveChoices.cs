using UnityEngine;
using static Folio;

public sealed partial class MarketAdventure
{
    sealed class SaveChoice
    {
        public readonly JourneySlot slot;
        public bool available, unreadable;
        public System.DateTime written;
        public string label, area, shards, remaining;
        public SaveChoice(JourneySlot slot) => this.slot=slot;

        public void Read(MarketAdventure menu)
        {
            var story=menu.Story;
            var preview=story ? story.Preview(slot) : null;
            available=preview.HasValue;
            unreadable=!available && story && JourneyFiles.Exists(story.saveKey,slot);
            label=slot==JourneySlot.Automatic ? menu.T("Automatinis įrašas","Autosave") : menu.T("Rankinis įrašas","Manual save");
            if(!available)
            {
                remaining=unreadable ? menu.T("Nepavyko perskaityti","Unreadable") : menu.T("Nėra įrašo","Empty");
                return;
            }
            var data=preview.Value;
            written=data.written;
            label=menu.T("Tęsti  ·  ","Continue  ·  ")+label;
            area=story.Trail.Route ? story.Trail.Route.AreaAt(data.position) : menu.T("Žiemos perėja","Winter pass");
            shards=menu.T("Šukės  ","Shards  ")+data.shards+" / 12";
            remaining=$"{data.minutes/60:00}:{data.minutes%60:00}"+menu.T(" iki vidurnakčio"," until midnight");
        }
    }

    readonly SaveChoice autosave=new(JourneySlot.Automatic), manualSave=new(JourneySlot.Manual);
    string previewKey;
    bool previewEnglish;
    GUIStyle saveLabel, saveArea, saveCount, saveClock;

    // Read once on menu entry. IMGUI can redraw a card several times in one frame.
    void ReadSaves()
    {
        autosave.Read(this);
        manualSave.Read(this);
        previewKey=Story ? Story.saveKey : null;
        previewEnglish=English;
    }

    void ResumeFrom(JourneySlot slot)
    {
        if(Story.LoadCheckpoint(slot)) { ReturnToWorld(); return; }
        ReadSaves();
        choice=0;
        Notify(T("Nepavyko įkelti pasirinkto įrašo.","Could not load the selected save."));
    }

    void DrawSave(Rect box,SaveChoice save,bool focused,float alpha)
    {
        saveLabel ??= new GUIStyle(Command){fontSize=19,fontStyle=FontStyle.Bold};
        saveArea ??= new GUIStyle(Command){fontSize=17};
        saveCount ??= new GUIStyle(saveArea){alignment=TextAnchor.MiddleRight,fontStyle=FontStyle.Bold};
        saveClock ??= new GUIStyle(saveArea){alignment=TextAnchor.MiddleRight};

        Color tint=focused ? Gold : save.available ? new Color(.057f,.115f,.192f,.95f) : new Color(.09f,.14f,.2f,.47f);
        tint.a*=alpha;
        WinterUI.Fill(box,tint);
        Color ink=focused ? Ink : save.available ? Snow : Muted;
        Color detail=focused ? new Color(.19f,.15f,.12f) : Muted;
        Color accent=focused ? Ink : Gold;
        ink.a=detail.a=alpha*(save.available ? 1f : .76f);
        accent.a=alpha;
        float x=box.x+18,y=box.center.y,w=box.width-36;
        if(!save.available)
        {
            Text(x,y-15,w,30,save.label,saveLabel,ink);
            Text(x,y-15,w,30,save.remaining,saveClock,detail);
            return;
        }
        WinterUI.Fill(new Rect(box.x,y-22,3,44),accent);
        Text(x,y-27,w,28,save.label,saveLabel,ink);
        Text(x,y-27,w,28,save.shards,saveCount,accent);
        Text(x,y,w,26,save.area,saveArea,detail);
        Text(x,y,w,26,save.remaining,saveClock,detail);
    }
}
