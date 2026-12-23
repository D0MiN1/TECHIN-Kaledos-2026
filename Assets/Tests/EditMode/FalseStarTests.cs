using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class FalseStarTests : TrailFixture
{
    [UnityTest]
    public IEnumerator VerifyFalseStar()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(7);
        station.TimeHint(9);
        Assert.IsFalse(station.NeedsHint,"The decoy must not be announced before it is touched.");
        var stop = (FalseStar)station;
        var player=story.GetComponent<MarketAdventure>();
        ProximityTarget.Nearest(story.transform,WorldTarget.Active,2).Interact(player);
        Assert.Zero(story.Count);
        Assert.Zero(player.Supplies.Bag.Count("shard"));
        Place(1,0);
        ProximityTarget.Nearest(story.transform,WorldTarget.Active,2).Interact(player);
        Assert.IsTrue(story.HasEvent("challenge-07.completed"));
        yield return new ExitPlayMode();
    }
}
