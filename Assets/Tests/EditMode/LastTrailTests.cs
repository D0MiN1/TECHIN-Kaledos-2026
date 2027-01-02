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
        Assert.AreEqual(DamageSource.RollingOrnament, player.Supplies.Winter.Vitals.FatalHit);
        Assert.AreEqual(JourneyState.GameOver,story.State);
    }

    [TestCase(0f,140.35f,false)]
    [TestCase(6.5f,148f,false)]
    [TestCase(0f,156.5f,true)]
    public void LaunchedOrnamentsFinishTheirRunAfterExit(float x,float z,bool summit)
    {
        var slide=Stop<OrnamentSlide>();
        Place(new Vector3(5,6,142));
        slide.Tick(1.95f);
        var all=Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
        var balls=all.Where(t=>t.name=="Solstice bauble").ToArray();
        Assert.AreEqual(3,balls.Length);
        Assert.IsTrue(balls.All(b=>b.gameObject.activeSelf));
        Place(new Vector3(x,summit?11:6,z));
        var last=balls.Select(b=>b.position.z).ToArray();
        slide.Tick(.08f);
        Assert.AreEqual(summit,story.HasEvent("challenge-17.completed"));
        Assert.IsTrue(balls.All(b=>b.gameObject.activeSelf));
        story.Pause(true);
        var paused=balls.Select(b=>b.position).ToArray();
        slide.Tick(1);
        CollectionAssert.AreEqual(paused,balls.Select(b=>b.position).ToArray());
        story.Pause(false);
        for(int frame=0;frame<100;frame++)
        {
            for(int i=0;i<balls.Length;i++)
            {
                var b=balls[i];
                if(b.gameObject.activeSelf)
                    Assert.Less(b.position.z,last[i],"An ornament stopped or restarted at the summit");
                else if(last[i]>141)
                {
                    Assert.That(b.position.z,Is.InRange(140.8f,141f));
                    Assert.IsTrue(all.Any(t=>t.name=="Enamel chip" && t.gameObject.activeSelf));
                }
                last[i]=b.position.z;
            }
            slide.Tick(.05f);
        }
        foreach(var t in all.Where(t=>t.name is "Solstice bauble" or "Slide chevron" or "Snow plume" or "Enamel chip"))
            Assert.IsFalse(t.gameObject.activeSelf,t.name);
        Assert.AreEqual(JourneyState.Playing,story.State);
        Place(new Vector3(5,6,142));
        slide.Tick(.2f);
        Assert.AreEqual(!summit,balls.Any(b=>b.gameObject.activeSelf),"Only unfinished slopes restart");
    }

    [Test]
    public void ReturningToSlopeKeepsTheSameRollingOrnament()
    {
        var slide=Stop<OrnamentSlide>();
        Place(new Vector3(5,6,142));
        slide.Tick(.35f);
        var ball=GameObject.Find("Solstice bauble").transform;
        var start=ball.position;
        var rotation=ball.rotation;
        Place(new Vector3(0,6,140.35f));
        slide.Tick(.95f);
        Assert.IsTrue(ball.gameObject.activeSelf);
        Assert.Less(ball.position.z,start.z);
        Assert.Greater(Quaternion.Angle(rotation,ball.rotation),1);
        Assert.Greater(slide.Deflections,0,"The outcrop still deflects the ball after exit");
        Assert.AreEqual(1,Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude).Count(t=>t.name=="Solstice bauble"));
        var outside=ball.position;
        Place(new Vector3(5,6,142));
        slide.Tick(.04f);
        Assert.Less(ball.position.z,outside.z);
        Assert.Less(Vector3.Distance(ball.position,outside),.5f);
        Assert.IsFalse(story.HasEvent("challenge-17.completed"));
    }

    [Test]
    public void HoundTracksStealsAndReturnsBoot()
    {
        var h=Trail.Hound;
        var den=h.Dog.position;
        Assert.IsTrue(h.Dog.gameObject.activeSelf);
        Place(new Vector3(-15.3f,0,26));
        for(int i=0;i<101;i++) h.Tick(.05f);
        Assert.Less(Vector3.Distance(den,h.Dog.position),.4f);
        h.Tick(.15f);
        var before=h.Dog.position.z;
        Place(new Vector3(-15.3f,0,27));
        h.Tick(.25f);
        Assert.Greater(h.Dog.position.z,before);
        story.Pause(true);
        var held=h.Dog.position;
        h.Tick(3); Assert.AreEqual(held,h.Dog.position);
        story.Pause(false);
        for(int i=0;i<125 && !h.Missing;i++) h.Tick(.05f);
        Assert.IsTrue(h.Missing);
        Assert.Less(h.SpeedFactor,1);
        var saved=h.Capture();
        h.Tick(1.2f);
        Assert.Greater(Vector3.Distance(h.Dog.position,story.transform.position),2);
        h.Restore(saved); h.Tick(1.2f);
        Place(h.Dog.position+Vector3.back*.45f);
        h.Dog.GetComponent<TrailAction>().Interact(player);
        Assert.AreEqual(1,h.SpeedFactor);
        Assert.IsTrue(story.HasEvent("challenge-18.completed"));
    }

    [Test]
    public void RecoverVisibleBootAmongPenguins()
    {
        var h=Trail.Hound;
        Place(Trail.Station(13)+new Vector3(-.2f,0,-4.2f));
        var flock=Stop<LostPenguins>();
        for(int i=0;i<40;i++) flock.Tick(.05f);
        for(int i=0;i<800 && !h.Missing;i++) h.Tick(.05f);
        Assert.IsTrue(h.Missing,h.Dog.position.ToString());
        for(int i=0;i<75;i++) h.Tick(.05f);
        var lens=Camera.main;
        var origin=player.transform.position+Vector3.up;
        lens.transform.SetPositionAndRotation(origin+new Vector3(0,3,-7),Quaternion.Euler(22,0,0));
        Assert.AreEqual("Penguin",ProximityTarget.Nearest(player.transform,WorldTarget.Active,2.8f).name);
        var selected=ProximityTarget.Nearest(player.transform,WorldTarget.Active,2.8f,lens);
        Assert.AreSame(h.Dog.GetComponent<TrailAction>(),selected);
        Assert.AreNotSame(selected,ProximityTarget.Nearest(player.transform,WorldTarget.Active,1.5f,lens));
        lens.transform.Rotate(0,180,0);
        Assert.IsNull(ProximityTarget.Nearest(player.transform,WorldTarget.Active,2.8f,lens));
        selected.Interact(player);
        Assert.IsFalse(h.Missing);
    }

    [UnityTest]
    public IEnumerator HoundPursuesBeyondTheForestWithoutWarping()
    {
        var h=Trail.Hound;
        var dog=h.Dog;
        Place(new Vector3(-28,0,81));
        for(int i=0;i<120;i++) h.Tick(.05f);
        float start=h.Speed;
        for(int i=0;i<105;i++) h.Tick(.05f);
        Assert.Greater(h.Speed,start);
        var save=h.Capture();
        var saved=dog.position;
        var speed=h.Speed;
        h.Tick(.15f);
        h.Restore(save);
        Assert.AreEqual(saved,dog.position);
        Assert.AreEqual(speed,h.Speed,.01f);
        // A lift or the mist can displace the player. The dog still has to take a bridge.
        story.Record("challenge-12.completed");
        Stop<SnowKeeper>().Restore("");
        story.Record("challenge-10.completed");
        Stop<CaveBats>().Restore("0");
        Physics.SyncTransforms();
        // Editor test ticks may run several times before a navigation frame.
        story.Pause(true);
        int frame=Time.frameCount;
        yield return new WaitUntil(()=>Time.frameCount>=frame+3);
        story.Pause(false);
        Place(new Vector3(-9,11,203));
        bool bridge=false;
        for(int i=0;i<1400 && !h.Missing;i++)
        {
            var before=dog.position;
            h.Tick(.05f);
            Assert.LessOrEqual(Vector3.Distance(before,dog.position),.33f);
            Assert.IsTrue(dog.gameObject.activeSelf);
            if(dog.position.z>116 && dog.position.z<124)
            {
                Assert.Less(Mathf.Abs(Mathf.Abs(dog.position.x)-8),2.1f);
                bridge=true;
            }
        }
        Assert.IsTrue(bridge,dog.position.ToString());
        Assert.IsTrue(h.Missing,dog.position.ToString());
        h.Tick(1.5f);
        Place(dog.position+Vector3.back*.55f);
        dog.GetComponent<TrailAction>().Interact(player);
        Assert.IsFalse(h.Missing);
        Assert.IsTrue(dog.gameObject.activeSelf);
        h.Tick(1);
        Assert.IsFalse(h.Missing);
        var point=dog.position;
        h.Summon(3.6f);
        h.Tick(.02f);
        Assert.Less(Vector3.Distance(point,dog.position),.18f);
        h.StandDown();
        h.Tick(20);
        Assert.IsTrue(h.Pacified);
        Assert.IsFalse(h.Missing);
        Assert.IsTrue(dog.gameObject.activeSelf);
    }

    IEnumerator Reload()
    {
        var key="TECHIN.test.last."+System.Guid.NewGuid().ToString("N");
        try
        {
            story.saveKey=key;
            Assert.IsTrue(story.SaveCheckpoint());
            SceneManager.LoadScene("MainWorld");
            yield return null; yield return null;
            story=Object.FindAnyObjectByType<StoryCampaign>();
            player=story.GetComponent<MarketAdventure>();
            story.saveKey=key;
            Assert.IsTrue(story.LoadCheckpoint());
        }
        finally { JourneyFiles.RemoveTestSlot(key); }
    }

    [UnityTest]
    public IEnumerator RepairRunningClockAndKeepPhoto()
    {
        var winter=player.Supplies.Winter;
        Assert.AreEqual(.35f,winter.Balance.gameMinutesPerSecond,.0001f);
        float rate=winter.Balance.gameMinutesPerSecond*winter.Rules.clock;
        float start=winter.Vitals.MinutesLeft;
        winter.Simulate(3);
        Assert.AreEqual(start-6*rate,winter.Vitals.MinutesLeft,.001f);
        Trail.Clock.Window.Interact(player);
        Assert.IsFalse(Trail.Clock.HasPhoto);
        Place(RacingClock.Site+Vector3.back*1.52f);
        Assert.AreSame(Trail.Clock.Window,ProximityTarget.Nearest(story.transform,WorldTarget.Active,2.8f));
        Trail.Clock.Window.Interact(player);
        Assert.IsTrue(Trail.Clock.HasPhoto);
        Assert.AreEqual(JourneyState.Paused,story.State);
        Assert.IsTrue(player.ReadingKeepsake);
        Assert.AreEqual(-1,player.EpiloguePage);
        float paused=winter.Vitals.MinutesLeft;
        yield return new WaitForSecondsRealtime(.32f);
        Assert.AreEqual(paused,winter.Vitals.MinutesLeft);
        player.ReturnToWorld();
        Assert.IsFalse(player.ReadingKeepsake);
        start=winter.Vitals.MinutesLeft;
        winter.Simulate(3);
        Assert.AreEqual(start-3*rate,winter.Vitals.MinutesLeft,.001f);
        yield return Reload();
        Assert.IsTrue(Trail.Clock.HasPhoto);
        Assert.IsFalse(Trail.Clock.Window.enabled);
        Assert.AreEqual(1,player.Supplies.Winter.ClockScale);
    }

    [UnityTest]
    public IEnumerator ChasePreservesExactlyOneShard()
    {
        story.Record("echo.brass");
        var pickup=Trail.Route.shards.Single(n=>n.storyNode==StolenShard.Id);
        Place(pickup.transform.position+Vector3.back);
        pickup.Interact(player);
        Assert.IsTrue(Trail.Shadow.Chasing);
        Assert.IsFalse(pickup.gameObject.activeSelf);
        Assert.Zero(story.Count);
        Trail.Shadow.Tick(1.6f);
        var position=Trail.Shadow.Runner.position;
        yield return Reload();
        Assert.IsTrue(Trail.Shadow.Chasing);
        Assert.Less(Vector3.Distance(position,Trail.Shadow.Runner.position),.1f);
        Assert.IsFalse(Trail.Route.shards.Single(n=>n.storyNode==StolenShard.Id).gameObject.activeSelf);
        Trail.Shadow.Tick(6);
        var elf=Trail.Shadow.Runner;
        var target=elf.GetComponent<TrailAction>();
        target.Interact(player);
        Assert.Zero(story.Count);
        Place(elf.position+Vector3.back);
        Assert.AreSame(target,ProximityTarget.Nearest(story.transform,WorldTarget.Active,2.8f));
        target.Interact(player);
        Assert.IsTrue(story.HasShard(StolenShard.Id));
        Assert.IsTrue(elf.Find("Witness").gameObject.activeSelf);
        Assert.AreEqual(JourneyState.Paused,story.State);
        player.ReturnToWorld();
        Assert.IsFalse(story.Collect(StolenShard.Id));
        Assert.AreEqual(1,player.Supplies.Bag.Count("shard"));
    }

    [UnityTest]
    public IEnumerator WardenRelentsOnlyForPhotograph()
    {
        var watch=Trail.Watch;
        var last=Trail.Route.shards.Single(n=>n.storyNode=="hearth");
        story.Record("challenge-10.completed");
        Assert.IsFalse(last.gameObject.activeSelf);
        Assert.IsFalse(story.Collect("hearth"));
        story.Record("challenge-20.completed");
        foreach(var entry in story.book.shards)
        {
            if(entry.id=="hearth") continue;
            story.Record(entry.requiredEvent);
            Assert.IsTrue(story.Collect(entry.id),entry.id);
        }
        Assert.IsTrue(watch.Ready);
        var approach=new Vector3(-10,11,204);
        Place(approach);
        watch.Guard.Interact(player);
        Assert.IsFalse(watch.Peace);
        var hp=player.Supplies.Winter.Vitals.Health;
        watch.Tick(1.42f);
        Assert.Less(player.Supplies.Winter.Vitals.Health,hp);
        watch.Tick(2.28f); watch.Tick(1.42f);
        Assert.Greater(watch.Soot,0);
        watch.Tick(2.28f);
        Place(approach+Vector3.right*1.5f);
        watch.Tick(1.42f);
        var cloud=Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude)
            .Single(r=>r.name=="Emerald vapor" && r.transform.position.x< -6);
        Assert.AreEqual(approach.x,cloud.bounds.center.x,.01f);
        Assert.AreEqual(approach.y,cloud.bounds.min.y,.01f);
        watch.Restore(watch.Capture());
        Assert.IsTrue(cloud.gameObject.activeSelf);
        Place(approach);
        watch.Tick(.05f);
        Assert.IsFalse(cloud.gameObject.activeSelf);
        Assert.Less(Vector3.Distance(story.transform.position,Trail.StartPoint),.2f);
        Place(RacingClock.Site+Vector3.back*1.52f);
        Trail.Clock.Window.Interact(player);
        player.ReturnToWorld();
        Place(approach);
        watch.Tick(.05f);
        Place(approach+Vector3.right*1.5f);
        watch.Tick(3.7f);
        Place(approach);
        watch.Tick(3.7f);
        Place(approach+Vector3.right*1.5f);
        watch.Tick(3.7f);
        Assert.AreEqual(3,watch.Attack);
        Trail.Hound.Tick(.05f);
        Assert.IsTrue(Trail.Hound.Dog.gameObject.activeSelf);
        Place(approach);
        Assert.AreSame(watch.Guard,ProximityTarget.Nearest(story.transform,WorldTarget.Active,2.8f));
        watch.Guard.Interact(player);
        Assert.IsTrue(watch.Peace);
        Assert.IsFalse(Trail.Clock.HasPhoto);
        watch.Tick(1);
        Assert.IsTrue(last.gameObject.activeSelf);
        Assert.IsTrue(Trail.Hound.Pacified);
        Assert.IsTrue(Trail.Hound.Dog.gameObject.activeSelf);
        Assert.IsTrue(watch.Letter.isActiveAndEnabled);
        Place(watch.Letter.transform.position+Vector3.back-Vector3.up*.656f);
        watch.Letter.Interact(player);
        Assert.IsTrue(story.HasEvent("warden.letter"));
        Assert.IsTrue(player.ReadingKeepsake);
        Assert.AreEqual(JourneyState.Paused,story.State);
        Assert.AreEqual(-1,player.EpiloguePage);
        var before=player.Supplies.Winter.Vitals.MinutesLeft;
        yield return new WaitForSecondsRealtime(.32f);
        Assert.AreEqual(before,player.Supplies.Winter.Vitals.MinutesLeft);
        player.ReturnToWorld();
        yield return Reload();
        Assert.IsTrue(Trail.Watch.Peace);
        Assert.IsTrue(story.HasEvent(WinterStory.LetterEvent));
        Assert.IsFalse(player.ReadingKeepsake);
        Assert.IsTrue(Trail.Watch.Letter.isActiveAndEnabled);
        var print=GameObject.Find("Workshop photograph").GetComponent<SpriteRenderer>();
        Assert.AreSame(Resources.Load<Texture2D>("WinterMemories"),print.sprite.texture);
        Assert.IsFalse(Trail.Clock.HasPhoto);
        Assert.IsTrue(story.Collect("hearth"));
        Assert.IsTrue(story.FinaleOpen);
    }
}
