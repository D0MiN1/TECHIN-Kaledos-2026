using UnityEngine;
using static UnityEngine.Mathf;

// Generated samples are owned by this scene. The wind has no repeating sample buffer.
public sealed class WinterSound : MonoBehaviour
{
    AudioSource music, wind, effects, steps;
    readonly AudioClip[] tones=new AudioClip[8];
    readonly AudioClip[] prints=new AudioClip[4*WinterFoley.Variants];
    readonly System.Random random=new System.Random();
    StoryCampaign story;
    MarketAdventure player;
    float ambient, swell, nextNote=2;
    int previous=-1, phrase, remaining;
    static readonly int[][] Phrases={new[]{0,2,4,3},new[]{2,5,4},new[]{5,6,3,2,0},
        new[]{1,4,2},new[]{3,5,7,5},new[]{0,3,2,1},new[]{2,1,0}};
    static AudioClip Sample(string label,float[] data)
    {
        var clip=AudioClip.Create(label,data.Length,1,WinterFoley.Rate,false);
        clip.SetData(data,0);
        return clip;
    }

    AudioSource Voice()
    {
        var source=gameObject.AddComponent<AudioSource>();
        source.playOnAwake=false;
        return source;
    }
    void Awake()
    {
        player=GetComponent<MarketAdventure>();
        story=GetComponent<StoryCampaign>();
        music=Voice(); wind=Voice(); effects=Voice(); steps=Voice();
        float[] notes={293.66f,329.63f,392,440,493.88f,587.33f,659.26f,783.99f};
        for(int i=0;i<notes.Length;i++) tones[i]=Sample("Glass "+i,WinterFoley.Bell(notes[i]));
        for(int i=0;i<prints.Length;i++)
        {
            var surface=(Tread)(i/WinterFoley.Variants);
            prints[i]=Sample(surface+" "+i,WinterFoley.Step(surface,i%WinterFoley.Variants));
        }
        var sky=new ValleyWind();
        wind.clip=AudioClip.Create("Valley air",WinterFoley.Rate*60,2,WinterFoley.Rate,true,sky.Read);
        wind.volume=0;
        wind.loop=true;
        wind.Play();
        if(story) story.StoryEvent+=OnEvent;
    }
    void OnEvent(string id)
    {
        if(id.EndsWith(".completed",System.StringComparison.Ordinal))
            effects.PlayOneShot(tones[5],.53f);
        else if(story.HasShard(id))
        {
            effects.PlayOneShot(tones[4],.67f);
            effects.PlayOneShot(tones[7],.55f);
        }
    }

    public void TreeNote(int tree)
    {
        nextNote=8;
        remaining=0;
        effects.PlayOneShot(tones[tree*2+1],.84f);
    }

    public void Step(Tread type,bool left,float speed,bool crouched,bool sock)
    {
        int take=(int)type*WinterFoley.Variants+random.Next(WinterFoley.Variants);
        if(take==previous) take=(int)type*WinterFoley.Variants+(take+1)%WinterFoley.Variants;
        previous=take;
        steps.pitch=.94f+(float)random.NextDouble()*.11f+(left?-.017f:.017f);
        steps.panStereo=left?-.14f:.14f;
        float volume=(.22f+.055f*(float)random.NextDouble())*Lerp(.54f,1,speed/7.25f);
        steps.PlayOneShot(prints[take],volume*(crouched?.48f:1)*(sock?.39f:1));
    }

    void Update()
    {
        if(!player || player.Supplies?.Winter==null) return;
        var winter=player.Supplies.Winter;
        var pos=transform.position;
        bool playing=!story || story.State==JourneyState.Playing;
        bool covered=winter.Inside || pos.z>=178 || (Abs(pos.x)<5 && Abs(pos.z-72)<2.6f);
        float exposure=covered?.09f : pos.z<60?.47f:1;
        float weather=Clamp01(winter.Balance.Forecast(winter.Sky).wind/12f);
        float level=playing ? exposure*Lerp(.19f,.86f,weather) : .084f;
        swell=Lerp(swell,level,1-Exp(-Time.unscaledDeltaTime*1.6f));
        wind.volume=ambient*swell;
        if(!playing && story.State!=JourneyState.NewGame) return;
        nextNote-=Time.unscaledDeltaTime;
        if(nextNote>0) return;
        if(remaining==0)
        {
            phrase=(phrase+1+random.Next(Phrases.Length-1))%Phrases.Length;
            remaining=Phrases[phrase].Length;
        }
        var sequence=Phrases[phrase];
        music.PlayOneShot(tones[sequence[sequence.Length-remaining]],.42f+.18f*(float)random.NextDouble());
        remaining--;
        nextNote=remaining==0 ? 9+random.Next(16):.54f+random.Next(4)*.26f;
    }

    public void Mix(GameOptions o)
    {
        AudioListener.volume=o.master;
        ambient=o.ambient;
        music.volume=o.music; wind.volume=ambient*swell;
        effects.volume=steps.volume=o.effects;
    }

    void OnDestroy()
    {
        if(story) story.StoryEvent-=OnEvent;
        if(wind) { wind.Stop(); Destroy(wind.clip); }
        foreach(var clip in tones) if(clip) Destroy(clip);
        foreach(var clip in prints) if(clip) Destroy(clip);
    }
}
