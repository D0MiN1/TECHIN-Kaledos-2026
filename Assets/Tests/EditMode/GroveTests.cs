using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;

public class GroveTests
{
    [UnityTest]
    public IEnumerator MelodyOpensBothEndsOfTheForestTrail()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        var story=Object.FindAnyObjectByType<StoryCampaign>();
        var journey=story.Trail;
        var grove=journey.Grove;
        var actor=story.GetComponent<CharacterController>();
        var stars=journey.Route.shards.Single(n=>n.storyNode=="fox-track");
        var puzzle=journey.stops.OfType<MemoryForest>().Single();
        bool Connected(float x,float z)
        {
            var path=new NavMeshPath();
            return NavMesh.CalculatePath(new Vector3(x,0,z),stars.transform.position,NavMesh.AllAreas,path)
                && path.status==NavMeshPathStatus.PathComplete;
        }
        Assert.IsNotNull(grove);
        Assert.IsTrue(grove.Contains(stars.transform.position));
        Assert.IsFalse(grove.Contains(journey.Station(15)));
        Assert.IsFalse(stars.isActiveAndEnabled);
        yield return null;
        Assert.IsFalse(Connected(-13,45),"Locked south entrance");
        Assert.IsFalse(Connected(-34,59),"Locked north entrance");
        story.Begin();
        journey.Move(new Vector3(-13,0,45));
        for(int i=0;i<42;i++) actor.Move(new Vector3(0,-.05f,.1f));
        Assert.Less(actor.transform.position.z,46.6f);
        journey.Move(new Vector3(-34,0,59));
        for(int i=0;i<42;i++) actor.Move(new Vector3(0,-.05f,-.1f));
        Assert.Greater(actor.transform.position.z,57.4f);
        journey.Move(new Vector3(-13,0,41));
        foreach(int length in new[]{3,4,5})
        {
            puzzle.Tick(6);
            foreach(int tree in new[]{2,0,3,1,2}.Take(length))
            {
                journey.Move(new Vector3(-13+(tree-1.5f)*2.3f,0,42.37f));
                puzzle.Tick(.05f);
                journey.Move(new Vector3(-13,0,41));
                puzzle.Tick(.05f);
            }
            Assert.AreEqual(length==5,grove.Open);
        }
        Assert.IsTrue(stars.isActiveAndEnabled);
        puzzle.Tick(1.45f);
        Physics.SyncTransforms();
        int frame=Time.frameCount;
        yield return new WaitUntil(()=>Time.frameCount>=frame+3);
        Assert.IsTrue(Connected(-13,45));
        Assert.IsTrue(Connected(-34,59));
        void Walk(float x,float z)
        {
            for(int i=0;i<100;i++)
            {
                var delta=new Vector3(x,0,z)-actor.transform.position;
                delta.y=0;
                if(delta.magnitude<.11f) return;
                actor.Move(delta.normalized*.112f+Vector3.down*.07f);
            }
            Assert.Fail($"Blocked on the trail to {x}, {z} at {actor.transform.position}");
        }
        Walk(-13,47.9f); Walk(-16,48.65f); Walk(-19.1f,48.3f);
        Walk(-23.6f,45.55f); Walk(-28.5f,44.5f); Walk(-31,45);
        stars.Interact(story.GetComponent<MarketAdventure>());
        Assert.IsTrue(story.HasShard("fox-track"));
        Walk(-34,48.7f); Walk(-34,54); Walk(-34,58); Walk(-36,62.8f);
        yield return new ExitPlayMode();
    }
}
