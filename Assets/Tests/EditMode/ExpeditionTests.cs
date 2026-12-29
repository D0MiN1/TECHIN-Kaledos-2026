using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class ExpeditionTests
{
    StoryCampaign story;
    MarketAdventure player;
    ChallengeTrail Trail=>story.Trail;
    WorldRoute Map=>Trail.Route;
    T Stop<T>() where T:TrailStop=>Trail.stops.OfType<T>().Single();

    [UnitySetUp]
    public IEnumerator Enter()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        yield return new EnterPlayMode();
        yield return null;
        story=Object.FindAnyObjectByType<StoryCampaign>();
        player=story.GetComponent<MarketAdventure>();
        story.Begin();
        yield return null;
    }
    [UnityTearDown]
    public IEnumerator Exit() { yield return new ExitPlayMode(); }
    void Place(Vector3 p)
    {
        Trail.Move(p);
        Physics.SyncTransforms();
    }

    [Test]
    public void SceneryMeetsTheGorgeWallsRiverbedAndSnowShelves()
    {
        // Only add colliders for the duration of this play-mode test. The moraine and gorge
        // are render meshes and must not catch the player or interfere with a fall.
        var meshes=Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Exclude);
        MeshCollider Probe(string mesh)
        {
            var surface=meshes.Single(m=>m.sharedMesh && m.sharedMesh.name==mesh);
            var probe=surface.gameObject.AddComponent<MeshCollider>();
            probe.sharedMesh=surface.sharedMesh;
            return probe;
        }
        var gorge=Probe("Basalt rift");
        var bank=Probe("Frostwood moraine");
        Physics.SyncTransforms();
        int columns=0,gems=0,trees=0,rims=0;
        foreach(var m in meshes)
        {
            if(m.name is not ("Quill spruce" or "Wind pillow" or "Snowcap boulder" or "Basalt crown"
                or "Rime quartz" or "Rose hip spray" or "Split rail")) continue;
            var p=m.transform.position;
            var bounds=m.GetComponent<Renderer>().bounds;
            string label=$"{m.name} at {p}";
            if(m.name=="Rime quartz" && m.transform.root.name=="05 Shattered Pass")
            {
                var ray=new Ray(new Vector3(p.x,p.y,120),Vector3.forward*Mathf.Sign(p.z-120));
                Assert.IsTrue(gorge.Raycast(ray,out var face,10),label);
                Assert.GreaterOrEqual(Mathf.Abs(p.z-120),face.distance-.01f,label);
                gems++;
                continue;
            }
            if(m.name=="Basalt crown" && m.transform.root.name=="05 Shattered Pass" &&
                Mathf.Abs(p.z-120) is >=8 and <10)
            {
                // A supported pivot alone permits a hollow, visibly floating overhang.
                var foot=m.sharedMesh.vertices.Select(v=>m.transform.TransformPoint(v)).Where(v=>v.y< -10).ToArray();
                Assert.GreaterOrEqual(foot.Length,10,label);
                Assert.IsTrue(foot.Any(v=>v.x<p.x-1) && foot.Any(v=>v.x>p.x+1) &&
                    foot.Any(v=>Mathf.Abs(v.z-120)<8),label);
                rims++;
            }
            if(p.z>112 && p.z<128)
            {
                Assert.AreEqual("Basalt crown",m.name,label);
                Assert.IsTrue(gorge.Raycast(new Ray(p+Vector3.up*25,Vector3.down),out var bed,35),label);
                Assert.Less(bounds.min.y,bed.point.y,label);
                Assert.Greater(bounds.max.y,bed.point.y,label);
                columns++;
                continue;
            }
            var hits=Physics.RaycastAll(p+Vector3.up*20,Vector3.down,45);
            var support=hits.Where(h=>h.collider==bank || h.collider.name=="Shelf").Max(h=>h.point.y);
            Assert.LessOrEqual(bounds.min.y,support+.025f,label);
            if(m.name=="Quill spruce") trees++;
        }
        Assert.AreEqual(56,rims);
        Assert.AreEqual(16,columns);
        Assert.Greater(gems,0);
        Assert.Greater(trees,80);
    }

    [TestCase(1)]
    [TestCase(-1)]
    public void IslandCrossingFromEitherShorePersistsAndRevealsOneShard(int direction)
    {
        var ford=Stop<FrostTracks>();
        var motor=story.GetComponent<CharacterController>();
        var center=Trail.Station(6);
        var shard=Map.shards.Single(n=>n.storyNode=="blue-ice");
        Assert.AreEqual(12,Map.shards.Length);
        Assert.IsFalse(shard.isActiveAndEnabled);
        var prints=Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude)
            .Where(t=>t.name=="Frost print").OrderBy(t=>direction*t.position.z).ToArray();
        Assert.AreEqual(12,prints.Length);
        var tint=new MaterialPropertyBlock();
        foreach(var print in prints)
        {
            float gap=print.position.y-center.y-.043f;
            Assert.That(gap,Is.InRange(.0031f,.007f));
            var sole=print.Find("Sole");
            Assert.That(sole.localPosition.y,Is.InRange(.001f,.004f));
            sole.GetComponent<Renderer>().GetPropertyBlock(tint);
            var color=tint.GetColor("_BaseColor");
            Assert.That(color.g,Is.InRange(.68f,.9f));
            Assert.Greater(color.g,color.b);
        }
        // Skipping the trail cannot unlock the reward. A fall sends us to the starting bank.
        Place(prints[0].position); ford.Tick(.02f);
        Place(center+Vector3.up*.43f); ford.Tick(.02f);
        Assert.IsFalse(shard.isActiveAndEnabled);
        Place(prints[0].position); ford.Tick(.02f);
        Place(center+new Vector3(-4,0,-direction*2)); ford.Tick(.02f);
        Assert.Less(direction*(story.transform.position.z-center.z),-FrostTracks.FordLength);
        Assert.AreEqual("0",ford.Capture());

        void Walk(Vector3 to)
        {
            for(int j=0;j<90;j++)
            {
                var dir=Vector3.ProjectOnPlane(to-story.transform.position,Vector3.up);
                if(dir.magnitude<.10f) return;
                motor.Move(dir.normalized*.09f-Vector3.up*.067f);
                ford.Tick(.02f);
            }
            Assert.Fail($"Blocked on the way to {to} at {story.transform.position}");
        }
        for(int i=0;i<6;i++)
        {
            Walk(prints[i].position);
            if(i==2)
            {
                var saved=ford.Capture();
                ford.Restore("0");
                ford.Restore(saved);
                Assert.AreEqual((direction*3).ToString(),ford.Capture());
            }
        }
        Assert.IsFalse(shard.isActiveAndEnabled);
        Walk(center-Vector3.forward*direction*.8f);
        Assert.IsTrue(story.HasEvent("challenge-06.completed"));
        Assert.IsTrue(shard.isActiveAndEnabled);
        Assert.Greater(story.transform.position.y,.37f);
        var ground=GameObject.Find("Starling Isle").GetComponent<MeshCollider>();
        Assert.IsTrue(ground.Raycast(new Ray(center+Vector3.up*2,Vector3.down),out var hit,3));
        Assert.Less(Vector3.Distance(hit.point,shard.transform.position),.02f);
        Assert.AreSame(shard,ProximityTarget.Nearest(story.transform,WorldTarget.Active,player.Supplies.Winter.InteractionRange));
        shard.Interact(player);
        Assert.IsTrue(story.HasShard("blue-ice"));
        for(int i=6;i<prints.Length;i++) Walk(prints[i].position);
        Walk(center+Vector3.forward*direction*8.3f);
        Map.RevealRewards();
        Assert.IsFalse(shard.isActiveAndEnabled);
    }

    [Test]
    public void ReversalCostsControlButBreaksPursuitAndSootThinsWithDistance()
    {
        var dog=Trail.Hound;
        Place(Trail.Station(4));
        for(int i=0;i<221;i++) dog.Tick(.05f);
        Assert.IsTrue(dog.Closing);
        float speed=dog.Speed;
        var sign=Stop<TwistedSign>();
        sign.Tick(.01f);
        Assert.IsTrue(Trail.Reversed && dog.Searching);
        dog.Tick(.1f);
        Assert.Less(dog.Speed,speed);
        Assert.IsFalse(dog.LoseScent(7),"Cannot chain the same bonus");
        dog.Restore(dog.Capture());
        Assert.IsTrue(dog.Searching);
        sign.Tick(4);
        Assert.IsFalse(Trail.Reversed);
        Place(Trail.Station(3));
        var rain=Stop<CoalRain>();
        rain.Tick(1.6f);
        float dense=rain.Soot;
        Place(Trail.Station(3)+Vector3.left*7);
        Assert.That(rain.Soot,Is.InRange(.1f,dense*.5f));
        rain.Tick(3);
        Assert.Zero(rain.Soot);
    }

    [UnityTest]
    public IEnumerator MusicBoxesRewardExplorationOnceAndSurviveReload()
    {
        string key="TECHIN.test.music."+System.Guid.NewGuid().ToString("N");
        try
        {
            Assert.AreEqual(0,Map.Keepsakes);
            for(int i=0;i<3;i++)
            {
                var box=GameObject.Find("Music box "+i).GetComponent<TrailAction>();
                var room=box.transform.parent;
                Place(room.TransformPoint(0,.27f,-.2f));
                Assert.AreSame(box,ProximityTarget.Nearest(story.transform,WorldTarget.Active,2.8f),room.name);
                for(int j=0;j<2;j++)
                {
                    box.Interact(player);
                    Assert.AreEqual(i+1,Map.Keepsakes);
                    player.ReturnToWorld();
                }
            }
            Place(Trail.StartPoint);
            story.saveKey=key;
            Assert.IsTrue(story.SaveCheckpoint());
            SceneManager.LoadScene("MainWorld");
            yield return null; yield return null;
            story=Object.FindAnyObjectByType<StoryCampaign>();
            story.saveKey=key;
            Assert.IsTrue(story.LoadCheckpoint());
            yield return null; yield return null;
            Assert.AreEqual(3,Map.Keepsakes);
            Assert.IsTrue(Map.SoundCompass());
            Assert.AreEqual(15,Map.Cooldown,.2f);
            Assert.AreSame(Map.bells[0],Map.Bearing);
        }
        finally { JourneyFiles.RemoveTestSlot(key); }
    }

    [UnityTest]
    public IEnumerator ReachTheUpperLandingAndUseTheLiftAfterASendBack()
    {
        foreach(string key in new[]{"echo.wood","echo.lake","echo.brass"}) story.Record(key);
        Trail.Gate.Unlock();
        Assert.IsFalse(Trail.Gate.Locked);
        Trail.Gate.Tick(.46f);
        Assert.That(Map.stations[5].localPosition.y,Is.InRange(.5f,3.98f));
        Trail.Gate.Tick(1);
        Assert.IsFalse(Map.stations[5].gameObject.activeSelf);
        Place(new Vector3(1,0,15));
        Assert.IsTrue(Map.SoundCompass());
        Assert.IsTrue(Map.Bearing.name is "letter" || Map.Bearing.name.StartsWith("wood.") ||
            Map.Bearing.name.StartsWith("matches."),Map.Bearing.name);
        Assert.IsFalse(story.HasEvent("lift"));
        Place(new Vector3(8,6,131));
        yield return null; yield return null;
        Assert.IsTrue(story.HasEvent("lift"));
        var keeper=Stop<SnowKeeper>();
        Place(new Vector3(0,11,160));
        keeper.Tick(.1f);
        keeper.Answer(24);
        Assert.Less(Vector3.Distance(story.transform.position,Trail.StartPoint),.18f);
        Place(Map.crossings[0].position-Vector3.forward*1.6f);
        Map.crossings[0].GetComponent<TrailAction>().Interact(player);
        Assert.AreEqual(4,WorldRoute.Region(story.transform.position));
    }

    [Test]
    public void WalkBothLampTrailsWithTheCharacterController()
    {
        var motor=story.GetComponent<CharacterController>();
        var mist=Stop<EmeraldMist>();
        foreach(float phase in new[]{0f,2.9f})
        {
            Place(Trail.Station(9)-Vector3.forward*8);
            mist.Tick(.02f);
            mist.Restore(JsonUtility.ToJson(new FogPhase {clock=phase}));
            Trail.Bats.Restore("8");
            Place(Trail.Station(9)-Vector3.forward*6);
            mist.Tick(.01f);
            var markers=Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude)
                .Where(n=>n.name=="Lamplight on ice").OrderBy(n=>n.position.z).ToArray();
            Assert.AreEqual(9,markers.Length);
            foreach(var m in markers)
            {
                for(int j=0;j<40;j++)
                {
                    var dir=Vector3.ProjectOnPlane(m.position-story.transform.position,Vector3.up);
                    if(dir.magnitude<.10f) break;
                    motor.Move(dir.normalized*.09f-Vector3.up*.03f);
                    mist.Tick(.02f);
                    Assert.Greater(story.transform.position.z,190,"Route entered the fog");
                    Assert.Less(j,39,$"Trail to {m.position} blocked at {story.transform.position}");
                }
            }
            Assert.Greater(story.transform.position.z,200.4f);
        }
    }
    [System.Serializable] class FogPhase { public float clock; }

    [Test]
    public void LampRevealsAMistBypassAndOnlyEasesTheLoadWhileLit()
    {
        Place(new Vector3(0,11,160));
        var keeper=Stop<SnowKeeper>();
        keeper.Tick(.01f);
        keeper.Answer(25);
        var gift=Trail.Gift;
        gift.Tick(17);
        float speed=gift.SpeedFactor;
        var bats=Trail.Bats;
        var lamp=bats.Lantern.Find("Storm lamp").GetComponent<Renderer>();
        float ground=Trail.Station(10).y+.019f;
        Assert.AreEqual(ground,lamp.bounds.min.y,.005f);
        Place(Trail.Station(10)-Vector3.forward*4.5f);
        bats.Lantern.GetComponent<TrailAction>().Interact(player);
        Assert.AreEqual(8,bats.Charge);
        Place(Trail.Station(10)-Vector3.forward);
        bats.Tick(.4f);
        Assert.IsFalse(bats.Guarding);
        gift.Tick(.4f);
        Assert.Greater(gift.SpeedFactor,speed);
        var mist=Stop<EmeraldMist>();
        Place(Trail.Station(9)-Vector3.forward*5.7f);
        mist.Tick(.02f);
        var sparks=Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude)
            .Where(n=>n.name=="Lamplight on ice").OrderBy(n=>n.position.z).ToArray();
        Assert.AreEqual(9,sparks.Length);
        foreach(var spark in sparks)
        {
            Place(spark.position-Vector3.up*(spark.position.y-11));
            mist.Tick(.35f);
            Assert.Greater(story.transform.position.z,190,"Motes led into the mist");
        }
        Assert.IsTrue(story.HasEvent("challenge-09.completed"));
        bats.Tick(8); gift.Tick(.01f); mist.Tick(.01f);
        Assert.AreEqual(ground,lamp.bounds.min.y,.005f);
        Assert.AreEqual(speed,gift.SpeedFactor);
        Assert.IsFalse(sparks[0].gameObject.activeSelf);
        var laugh=Stop<FallingLaughter>();
        Place(Trail.Station(14)+Vector3.left*5);
        laugh.Tick(3.63f);
        Assert.IsTrue(story.HasEvent("challenge-14.completed"));
    }
}
