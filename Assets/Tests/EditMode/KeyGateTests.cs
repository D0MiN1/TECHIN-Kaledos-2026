using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class KeyGateTests : TrailFixture
{
    [UnityTest]
    public IEnumerator VerifyKeyGate()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(5);
        var stop = (KeyGate)station;
        foreach(int i in new[]{0,2,1})
        {
            Place((i-1)*3,i==1?1:-2);
            var p=story.GetComponent<MarketAdventure>();
            var target=ProximityTarget.Nearest(story.transform,WorldTarget.Active,2);
            Assert.IsNotNull(target);
            target.Interact(p);
            Assert.AreEqual(i!=1,stop.Locked);
        }
        yield return new ExitPlayMode();
    }
}
