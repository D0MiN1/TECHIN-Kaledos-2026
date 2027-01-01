using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class CaveBatsTests : TrailFixture
{
    [UnityTest]
    public IEnumerator VerifyCaveBats()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        yield return new EnterPlayMode();
        yield return null;
        Open(10);
        var stop = (CaveBats)station;
        stop.Tick(.1f); Assert.IsTrue(stop.Guarding);
        var leader=GameObject.Find("Pipistrelle").transform;
        var wrist=leader.GetChild(0).GetChild(0);
        var pose=wrist.localRotation;
        stop.Tick(.09f);
        Assert.Greater(Quaternion.Angle(pose,wrist.localRotation),.1f);
        Assert.AreEqual(leader.lossyScale.x,leader.lossyScale.z,.001f);
        Place(0,-4);
        ProximityTarget.Nearest(story.transform,WorldTarget.Active,2).Interact(story.GetComponent<MarketAdventure>());
        Place(0,-1); stop.Tick(.1f);
        Assert.IsFalse(stop.Guarding);
        Assert.IsTrue(leader.gameObject.activeInHierarchy);
        Place(0,9);
        var flock=Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Exclude);
        for(int frame=0;frame<32;frame++)
        {
            stop.Tick(.05f);
            foreach(var part in flock)
            {
                if(part.name!="Pipistrelle" || !part.gameObject.activeSelf) continue;
                var p=part.transform.position-ChallengeTrail.Center(10);
                if(p.z>3.5f) continue;
                Assert.Less(Mathf.Abs(p.x),1.4f,"Leave room for the outer wing");
                Assert.Less(p.y,2.53f,"Stay below the cave roof");
            }
        }
        Assert.IsFalse(leader.gameObject.activeInHierarchy);
        stop.Tick(9); Assert.Zero(stop.Charge);
        stop.Restore("0");
        Assert.IsFalse(stop.Guarding);
        Assert.IsFalse(leader.gameObject.activeInHierarchy);
        yield return new ExitPlayMode();
    }
}
