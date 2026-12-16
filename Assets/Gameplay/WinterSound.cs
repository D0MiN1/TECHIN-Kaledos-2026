using UnityEngine;

// A quiet bell phrase and filtered wind, generated once per scene.
public sealed class WinterSound : MonoBehaviour
{
    const int Rate=22050;
    AudioSource music, wind, effects;
    AudioSource Voice(string label, float[] samples, bool loop)
    {
        var voice=gameObject.AddComponent<AudioSource>();
        voice.clip=AudioClip.Create(label,samples.Length,1,Rate,false);
        voice.clip.SetData(samples,0);
        voice.loop=loop;
        if(loop) voice.Play();
        return voice;
    }
    void Awake()
    {
        var melody=new float[Rate*16];
        var breeze=new float[Rate*6];
        var chime=new float[Rate/3];
        float[] notes={392,493.88f,587.33f,739.99f,659.26f,587.33f,440,493.88f};
        for(int i=0;i<melody.Length;i++)
        {
            float t=(i%(2*Rate))/(float)Rate;
            float phase=t*2*Mathf.PI*notes[i/(Rate*2)];
            melody[i]=.085f*Mathf.Sin(phase)*Mathf.Exp(-3*t)*Mathf.Min(1,t*55);
        }
        var random=new System.Random(234);
        float noise=0;
        for(int i=0;i<breeze.Length;i++)
        {
            noise=Mathf.Lerp(noise,(float)random.NextDouble()-.5f,.045f);
            breeze[i]=noise*(.5f-.5f*Mathf.Cos(2*Mathf.PI*i/breeze.Length));
        }
        for(int i=0;i<chime.Length;i++)
            chime[i]=.13f*Mathf.Sin(2*Mathf.PI*880*i/Rate)*Mathf.Exp(-20f*i/Rate);
        music=Voice("Winter bells",melody,true);
        wind=Voice("Valley wind",breeze,true);
        effects=Voice("Crystal",chime,false);
        var story=GetComponent<StoryCampaign>();
        if(story) story.StoryEvent+=OnEvent;
    }
    void OnEvent(string id) => effects.Play();
    public void Mix(GameOptions o)
    {
        AudioListener.volume=o.master;
        music.volume=o.music; wind.volume=o.ambient; effects.volume=o.effects;
    }
    void OnDestroy()
    {
        var story=GetComponent<StoryCampaign>();
        if(story) story.StoryEvent-=OnEvent;
        foreach(var voice in new[]{music,wind,effects}) if(voice) Destroy(voice.clip);
    }
}
