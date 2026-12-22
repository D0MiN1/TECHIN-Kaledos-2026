using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class LastTrailTests
{
    StoryCampaign story;
    MarketAdventure player;
    ChallengeTrail Trail=>story.Trail;
    T Stop<T>() where T:TrailStop=>Trail.stops.OfType<T>().Single();

    [UnitySetUp]
    public IEnumerator StartJourney()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        story=Object.FindAnyObjectByType<StoryCampaign>();
        player=story.GetComponent<MarketAdventure>();
        story.Begin();
    }

    [UnityTearDown]
    public IEnumerator Leave() { yield return new ExitPlayMode(); }

    void Place(Vector3 position)
    {
        Trail.Move(position);
        Physics.SyncTransforms();
    }

    [Test]
    public void OrnamentsBounceShatterAndCostOneLife()
    {
        var slide=Stop<OrnamentSlide>();
        Place(new Vector3(3.5f,6,142));
        slide.Tick(.71f);
        Assert.Greater(slide.Deflections,0);
        var ball=GameObject.Find("Solstice bauble").transform;
        Assert.Greater(ball.position.x,-.63f);
        Place(ball.position-Vector3.up*.83f);
        slide.Tick(.01f);
        Assert.IsTrue(slide.Shattered);
        Assert.IsFalse(ball.gameObject.activeSelf);
        Assert.Zero(player.Supplies.Winter.Vitals.Health);
        Assert.AreEqual(JourneyState.GameOver,story.State);
    }
}
