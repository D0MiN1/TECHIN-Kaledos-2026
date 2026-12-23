using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

public class WinterAudioTests
{
    [Test]
    public void WindIsContinuousAndDoesNotRepeatAfterSixSeconds()
    {
        var stream=new ValleyWind();
        var first=new float[6*2*WinterFoley.Rate];
        var second=new float[first.Length];
        stream.Read(first);
        stream.Read(second);
        float energy=0,other=0,product=0,peak=0,width=0;
        for(int i=0;i<first.Length;i++)
        {
            energy+=first[i]*first[i]; other+=second[i]*second[i];
            product+=first[i]*second[i];
            peak=Mathf.Max(peak,Mathf.Abs(first[i]));
            width+=Mathf.Abs(first[i]-first[i^1]);
        }
        Assert.That(peak,Is.InRange(.01f,.99f));
        Assert.Greater(width,1);
        Assert.Less(Mathf.Abs(product)/Mathf.Sqrt(energy*other),.1f);
        Assert.Less(Mathf.Abs(first[^2]-second[0]),.15f);
    }

    [Test]
    public void FootfallsHaveDistinctAttacksAndSurfaceChanges()
    {
        Assert.AreEqual(Tread.Ice,WinterFoley.Underfoot(new Vector3(-28,0,80),false));
        Assert.AreEqual(Tread.Wood,WinterFoley.Underfoot(new Vector3(-8,3,121),false));
        Assert.AreEqual(Tread.Stone,WinterFoley.Underfoot(new Vector3(0,0,72),false));
        Assert.AreEqual(Tread.Wood,WinterFoley.Underfoot(new Vector3(-11,0,28),true));
        Assert.AreEqual(Tread.Snow,WinterFoley.Underfoot(new Vector3(-15,0,25),false));
        var attacks=new System.Collections.Generic.HashSet<float>();
        foreach(Tread type in System.Enum.GetValues(typeof(Tread)))
        for(int i=0;i<WinterFoley.Variants;i++)
        {
            var samples=WinterFoley.Step(type,i);
            Assert.AreEqual(0,samples[0]);
            Assert.IsTrue(samples.All(v=>Mathf.Abs(v)<1));
            Assert.IsTrue(samples.Any(v=>Mathf.Abs(v)>.04f));
            Assert.IsTrue(attacks.Add(samples[256]));
        }
    }

    [UnityTest]
    public IEnumerator MixerRespectsMuteAndWeatherInMainWorld()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        var s=Object.FindAnyObjectByType<StoryCampaign>();
        s.Begin();
        var audio=s.GetComponent<WinterSound>();
        var wind=s.GetComponents<AudioSource>().Single(v=>v.clip && v.clip.name=="Valley air");
        var settings=GameOptions.Current.Copy();
        settings.ambient=0;
        audio.Mix(settings);
        yield return null;
        Assert.Zero(wind.volume);
        Assert.IsTrue(wind.loop);
        Assert.AreEqual(2,wind.clip.channels);
        settings.ambient=1;
        audio.Mix(settings);
        s.Trail.Move(new Vector3(-22,0,81));
        yield return new WaitForSecondsRealtime(.42f);
        var outside=wind.volume;
        Assert.Greater(outside,.1f);
        s.Trail.Move(new Vector3(-1,0,72));
        yield return new WaitForSecondsRealtime(.45f);
        Assert.Less(wind.volume,outside);
        audio.Mix(GameOptions.Current);
        yield return new ExitPlayMode();
    }
}
