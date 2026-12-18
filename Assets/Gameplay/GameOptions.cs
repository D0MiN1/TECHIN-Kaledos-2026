using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[System.Serializable]
public sealed class GameOptions
{
    const string Key = "TECHIN.Options.v1";
    public static bool Saved => PlayerPrefs.HasKey(Key);
    public static GameOptions Current { get; private set; } = new();
    public int profile=2, width, height, fps=120, mip, shadows=2, aa=0;
    public FullScreenMode mode;
    public float scale=1, shadowDistance=48, view=130, lod=1, particles=1, sensitivity=1, fov=65;
    public float master=.75f, music=.4f, effects=.7f, ambient=.5f;
    public float inkWidth=1;
    public bool toonAccents=true;
    public bool vsync, ao=true, bloom=true, fog=true, post=true, counter, smooth=true, english;
    public UnityEngine.InputSystem.Key interact = UnityEngine.InputSystem.Key.E;
    public GameOptions Copy() => (GameOptions)MemberwiseClone();
    public static GameOptions Defaults() => new GameOptions { width=Screen.width, height=Screen.height,
        mode=Screen.fullScreenMode, english=PlayerPrefs.GetInt("TECHIN.Language",0)==1 };
    public static void Read()
    {
        Current=Defaults();
        try { if(PlayerPrefs.HasKey(Key)) JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(Key),Current); }
        catch(System.ArgumentException) { Current=Defaults(); }
        Current.english=PlayerPrefs.GetInt("TECHIN.Language",0)==1;
    }
    public void Commit()
    {
        Current=Copy();
        PlayerPrefs.SetString(Key,JsonUtility.ToJson(this));
        PlayerPrefs.SetInt("TECHIN.Language",english?1:0);
        PlayerPrefs.Save();
    }
    public void Preset(int level)
    {
        profile=level;
        if(level==4) return;
        scale=new[]{.65f,.85f,1f,1.2f}[level];
        mip=Mathf.Max(0,2-level);
        shadows=Mathf.Min(2,level);
        shadowDistance=24+level*12;
        view=70+level*30;
        lod=.5f+level*.25f;
        particles=.5f+level*.25f;
        aa=level==3 ? 2 : level==1 ? 1 : 0;
        inkWidth=level==0 ? 0 : 1;
        toonAccents=level>0;
        post=level>0; bloom=ao=level>=2; fog=true;
    }
}

