using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class MemoryForestTests : TrailFixture
{
    [UnityTest]
    public IEnumerator VerifyMemoryForest()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(15);
        var stop = (MemoryForest)station;
        stop.Tick(6);
        void Touch(int tree)
        {
            Place((tree-1.5f)*2.3f,0); stop.Tick(.01f);
            Place(0,-1); stop.Tick(.01f);
        }
        Touch(2); Touch(0); Touch(3);
        Assert.AreEqual(4,stop.Length);
        stop.Tick(6); Touch(1); Assert.AreEqual(3,stop.Length);
        for(int count=3;count<=5;count++)
        {
            stop.Tick(6);
            int[] order={2,0,3,1,2};
            for(int i=0;i<count;i++) Touch(order[i]);
        }
        Assert.IsTrue(stop.Open);
        yield return new ExitPlayMode();
    }
}
