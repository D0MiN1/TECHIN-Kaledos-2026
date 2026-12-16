using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class SaveAndSettingsTests
{
    [Test]
    public void CorruptPrimaryRecoversPreviousVersionAndRejectsTwoBrokenFiles()
    {
        string key="TECHIN.test.files."+System.Guid.NewGuid();
        try
        {
            Assert.IsTrue(JourneyFiles.Write(key,"first"));
            Assert.IsTrue(JourneyFiles.Write(key,"second"));
            File.WriteAllText(JourneyFiles.TestPath(key),"partial");
            Assert.IsTrue(JourneyFiles.Load(key, text=>text=="first"));
            Assert.IsTrue(JourneyFiles.Write(key,"third"));
            File.WriteAllText(JourneyFiles.TestPath(key),"broken");
            Assert.IsTrue(JourneyFiles.Load(key,text=>text=="first"));
            File.WriteAllText(JourneyFiles.TestPath(key)+".bak","broken");
            Assert.IsFalse(JourneyFiles.Load(key,text=>true));
            PlayerPrefs.SetString(key,"legacy");
            Assert.IsTrue(JourneyFiles.Load(key,text=>text=="legacy"));
        }
        finally { JourneyFiles.RemoveTestSlot(key); PlayerPrefs.DeleteKey(key); }
    }

    [UnityTest]
    public IEnumerator ProfilesChangeTheCameraAndCancelLeavesOptionsIntact()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        var display=Object.FindAnyObjectByType<WinterDisplay>();
        var story=display.GetComponent<StoryCampaign>();
        Assert.AreEqual(JourneyState.NewGame,story.State);
        var original=GameOptions.Current;
        var copy=original.Copy();
        copy.Preset(0);
        display.Apply(copy);
        Assert.AreEqual(70,Camera.main.farClipPlane);
        Assert.AreEqual(2,QualitySettings.globalTextureMipmapLimit);
        copy.Preset(3);
        display.Apply(copy);
        Assert.AreEqual(160,Camera.main.farClipPlane);
        Assert.AreEqual(0,QualitySettings.globalTextureMipmapLimit);
        Assert.AreNotSame(copy,GameOptions.Current);
        display.Apply(original);
        story.Begin();
        story.Pause(true);
        var vitals=display.GetComponent<MarketAdventure>().Supplies.Winter.Vitals;
        float before=vitals.MinutesLeft;
        yield return new WaitForSeconds(.65f);
        Assert.AreEqual(before,vitals.MinutesLeft);
        yield return new ExitPlayMode();
    }
}
