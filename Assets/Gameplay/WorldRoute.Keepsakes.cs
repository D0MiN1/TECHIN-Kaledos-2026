using UnityEngine;
using static ChallengeTrail;

public sealed partial class WorldRoute
{
    // Use three existing stools and reversible room layouts. No new map icons.
    static readonly string[] MusicRooms={"chalet.boathouse","chalet.post","chalet.summit"};
    static readonly string[] MusicEvents={"song.boat","song.post","song.summit"};
    static readonly int[][] Phrases={new[]{0,1,2},new[]{2,1,0,1},new[]{0,2,1,2,0}};
    int phrase=-1, note;
    float beat;
    public int Keepsakes=> (story.HasEvent(MusicEvents[0])?1:0)+(story.HasEvent(MusicEvents[1])?1:0)
        +(story.HasEvent(MusicEvents[2])?1:0);

    void PlaceKeepsakes()
    {
        foreach(var n in landmarks)
        {
            if(n.kind!=SupplyKind.Door) continue;
            int id=System.Array.IndexOf(MusicRooms,n.storyNode);
            if(id<0) continue;
            var room=n.transform.parent;
            var desk=room.Find("Furniture/Trade and textiles");
            if(!desk) continue;
            float side=Mathf.Sign(desk.localScale.x);
            var trail=story.Trail;
            var box=trail.Group("Music box "+id,new Vector3(.951f*side,.716f,-.226f),room);
            box.localRotation=Quaternion.Euler(0,side*76,0);
            void Plate(string label,float y,float width,float height,Color color)
                =>trail.Detail(box,label,Vector3.up*y,new Vector3(width,height,width*.74f),color,PrimitiveType.Cube);
            Plate("Foot",.022f,.286f,.042f,Gold);
            Plate("Lacquer",.085f,.271f,.102f,id==0?Slate:id==1?Red:new Color(.04f,.42f,.42f));
            Plate("Brass comb",.145f,.284f,.026f,Gold);
            for(int j=0;j<5;j++)
                trail.Detail(box,"Tooth",new Vector3((j-2)*.036f,.16f,-.028f),
                    new Vector3(.017f,.018f,.072f+.011f*j),Snow,PrimitiveType.Cube);
            var key=trail.Detail(box,"Key",new Vector3(.177f,.092f,0),new Vector3(.108f,.015f,.018f),Gold,PrimitiveType.Cube);
            trail.Detail(box,"Winder",key.localPosition+Vector3.right*.052f,new Vector3(.021f,.086f,.021f),Gold);
            for(int j=0;j<3;j++)
                trail.Detail(box,"Brass star",new Vector3(0,.271f,.05f),new Vector3(.04f,.183f,.036f),Gold,PrimitiveType.Cube)
                    .localRotation=Quaternion.Euler(0,0,j*60);
            var chime=TrailAction.Attach(box,"Prisukti muzikos dėžutę","Wind the music box",()=>WindBox(id));
            chime.focusOffset=Vector3.up*.235f;
        }
    }

    void WindBox(int id)
    {
        if(!story.HasEvent(MusicEvents[id]))
        {
            story.Record(MusicEvents[id]);
            Cooldown=Mathf.Max(0,Cooldown-1);
        }
        phrase=id;
        beat=0;
        note=0;
        string text=id switch
        {
            0=>player.T("Žvejo įrašas\n\n„Aną naktį ant ežero liko dvi vėžės. Viena vedė į paštą. Antroji baigėsi vidury ledo.“",
                "The ferryman’s entry\n\n“Two sleigh tracks crossed the lake that night. One led to the post office. The other ended in the middle of the ice.”"),
            1=>player.T("Neišsiųstas vokas\n\n„Vieną nuotraukos pusę palikau laikrodyje. Kitą nunešiau ten, kur pro langą matyti visos žvaigždės.“",
                "An unsent envelope\n\n“I left half of the photograph in the clock. I carried the other half to a window that frames every star.”"),
            _=>player.T("Stebėtojo užrašai\n\n„Jis paprašė nežiūrėti į dangų. Pirmą kartą per penkiasdešimt žiemų iš olos atsklido ta pati melodija.“",
                "The observer’s notebook\n\n“He asked me to look away from the sky. For the first time in fifty winters, the same tune came from the cave.”")
        };
        player.ReadLetter(text+"\n\n"+player.T($"Melodijos {Keepsakes}/3   ·   Aido laukimas −{Keepsakes} s",
            $"Melodies {Keepsakes}/3   ·   Echo cooldown −{Keepsakes} s"));
    }

    void UpdateSong()
    {
        if(phrase<0 || (beat-=Time.unscaledDeltaTime)>0) return;
        var notes=Phrases[phrase];
        choir.PlayOneShot(tones[notes[note++]],GameOptions.Current.effects*.53f);
        if(note>=notes.Length) phrase=-1;
        beat=.33f;
    }
}
