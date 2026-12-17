using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class BlizzardBanksTests : TrailFixture
{
    [UnityTest]
    public IEnumerator VerifyBlizzardBanks()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(8);
        var stop = (BlizzardBanks)station;
        stop.Tick(.02f);
        Assert.IsTrue(stop.Blocked);
        var winter=story.GetComponent<MarketAdventure>().Supplies.Winter;
        Assert.AreEqual(WinterSky.Blizzard,winter.Sky);
        winter.Simulate(34,false,false);
        stop.Tick(.02f);
        Assert.IsFalse(stop.Blocked);
        yield return new ExitPlayMode();
    }
}
