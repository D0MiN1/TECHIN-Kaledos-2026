using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using NUnit.Framework;

public class MainWorldTests
{
    const string Scene="Assets/Scenes/MainWorld.unity";

    static void OpenGate(StoryCampaign s)
    {
        foreach(string key in new[]{"echo.wood","echo.lake","echo.brass"}) s.Record(key);
        s.Trail.Gate.Unlock();
    }

    [Test]
    public void JournalSeparatesTheOptionalCourierFromShardRequirements()
    {
        var book=UnityEditor.AssetDatabase.LoadAssetAtPath<StoryBook>("Assets/World/Atlas/Northern Star.asset");
        var mandatory=book.quests.Where(q=>!q.optional).SelectMany(q=>q.events).ToArray();
        CollectionAssert.Contains(mandatory,"letter");
        CollectionAssert.DoesNotContain(mandatory,"courier");
        CollectionAssert.DoesNotContain(mandatory,"challenge-08.completed");
        Assert.AreEqual("challenge-19.completed",book.Find("deep-snow").requiredEvent);
        Assert.AreEqual(1,book.quests.Count(q=>q.optional && q.events.Contains("courier")));
        foreach(var shard in book.shards)
        {
            // The three bell keys are covered by the village gate objective.
            string key=shard.requiredEvent.StartsWith("echo.") ? "challenge-05.completed" : shard.requiredEvent;
            CollectionAssert.Contains(mandatory,key,shard.id);
        }
    }

    [UnityTest]
    public IEnumerator WalkEveryChaletInBothDirections()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var story=Object.FindAnyObjectByType<StoryCampaign>();
        story.Begin();
        OpenGate(story);
        var actor=story.GetComponent<ExplorerController>();
        var motor=story.GetComponent<CharacterController>();
        var rig=Camera.main.GetComponent<ThirdPersonCamera>();
        rig.smoothCamera=false;
        var huts=story.Trail.Route.huts;
        Assert.AreEqual(12,huts.Length);
        var doors=Object.FindObjectsByType<ChaletDoor>(FindObjectsInactive.Exclude);
        var player=story.GetComponent<MarketAdventure>();
        Assert.AreEqual(huts.Length,doors.Length);
        Assert.AreEqual(huts.Length,doors.Select(d=>d.GetComponent<SupplyTarget>().storyNode).Distinct().Count());
        Assert.AreEqual(6,doors.Select(d=>d.transform.parent.Find("Furniture/Trade and textiles")
            .GetComponent<MeshFilter>().sharedMesh).Distinct().Count());
        foreach(var door in doors)
        {
            var room=door.transform.parent;
            var target=door.GetComponent<SupplyTarget>();
            Assert.IsFalse(target.Activated);
            Assert.IsTrue(room.Find("Hearth glow").GetComponent<Light>().enabled);
            Assert.IsNotEmpty(target.storyNode);
            actor.RestorePosition(room.TransformPoint(0,.27f,-2.36f),room.rotation);
            Physics.SyncTransforms();
            for(int i=0;i<34;i++) motor.Move(room.forward*.06f+Vector3.down*.025f);
            Assert.Less(room.InverseTransformPoint(actor.transform.position).z,-1.55f,target.storyNode);
            Assert.AreSame(target,ProximityTarget.Nearest(actor.transform,WorldTarget.Active,2.8f));
            target.Interact(player);
            Assert.IsTrue(target.Activated,target.storyNode);
        }
        yield return WaitForDoors(doors);
        Physics.SyncTransforms();
        foreach(var hut in huts)
        {
            var label=hut.name+" at "+hut.position;
            actor.RestorePosition(hut.TransformPoint(0,.15f,-3.18f),hut.rotation);
            Physics.SyncTransforms();
            motor.Move(Vector3.down*.35f);
            // Standing walk, without crouch, jump or sideways correction.
            Vector3 Local()=>hut.InverseTransformPoint(actor.transform.position);
            void Walk(int direction,float goal)
            {
                bool onLanding=false;
                for(int i=0;i<140 && direction*(goal-Local().z)>0;i++)
                {
                    motor.Move(hut.forward*(direction*.065f)+Vector3.down*.025f);
                    var p=Local();
                    Assert.Less(Mathf.Abs(p.x),.04f,"Diverted at "+label);
                    if(p.z > -2.04f && p.z < -1.85f)
                    {
                        Assert.GreaterOrEqual(p.y,.239f,"Sank into landing at "+label);
                        onLanding=true;
                    }
                }
                Assert.IsTrue(onLanding,"Missed steps at "+label);
                Assert.GreaterOrEqual(direction*(Local().z-goal),0,"Blocked at "+label);
            }
            Walk(1,-.25f);
            Assert.IsTrue(hut.GetComponentInChildren<WinterShelter>().Contains(actor.transform.position),label);
            var door=doors.Single(d=>Vector3.Distance(d.transform.parent.position,hut.position)<.01f);
            var target=door.GetComponent<SupplyTarget>();
            Assert.IsTrue(ProximityTarget.Reachable(actor.transform,target,target.Range),label);
            Walk(-1,-3.1f);

            // Looking down and away from the door used to put the lens inside the carved beam.
            actor.RestorePosition(hut.TransformPoint(0,.24f,-2.27f),hut.rotation);
            rig.yaw=hut.eulerAngles.y+180;
            rig.pitch=71;
            rig.distance=6.1f;
            int frame=Time.frameCount;
            yield return new WaitUntil(()=>Time.frameCount>=frame+2);
            var eye=hut.InverseTransformPoint(rig.transform.position);
            Assert.Less(eye.z,-1.945f,"Camera clipped through the lintel at "+label);
            Assert.Greater(eye.y,Local().y+1.45f/hut.lossyScale.y,"Camera below pivot at "+label);
        }
        yield return new ExitPlayMode();
    }

    static IEnumerator WaitForDoors(params ChaletDoor[] doors)
    {
        float timeout=Time.realtimeSinceStartup+4;
        while(doors.Any(d=>d.Moving) && Time.realtimeSinceStartup<timeout) yield return null;
        Assert.IsFalse(doors.Any(d=>d.Moving),"Door did not finish its travel.");
    }

    [UnityTest]
    public IEnumerator PocketDoorsReverseAndSaveIndependently()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var s=Object.FindAnyObjectByType<StoryCampaign>();
        var key="TECHIN.test.chalets."+System.Guid.NewGuid().ToString("N");
        try
        {
            s.Begin();
            OpenGate(s);
            var player=s.GetComponent<MarketAdventure>();
            var actor=s.GetComponent<ExplorerController>();
            var target=Object.FindObjectsByType<SupplyTarget>(FindObjectsInactive.Exclude)
                .Single(t=>t.storyNode=="chalet.post");
            var door=target.GetComponent<ChaletDoor>();
            var room=door.transform.parent;
            void Stand(float z)
            {
                actor.RestorePosition(room.TransformPoint(0,.27f,z),room.rotation);
                Physics.SyncTransforms();
            }
            Stand(-.65f);
            target.Interact(player);
            Assert.IsTrue(target.Activated);
            yield return WaitForDoors(door);
            Stand(-1.51f);
            target.Interact(player);
            Assert.IsTrue(target.Activated,"Closed on a stationary player");
            Stand(-.65f);
            target.Interact(player);
            Assert.IsFalse(target.Activated);
            yield return WaitForDoors(door);
            Assert.AreEqual(-ChaletDoor.HalfWidth*.5f,door.left.localPosition.x,.002f);
            target.Interact(player);
            yield return WaitForDoors(door);
            target.Interact(player);
            Assert.IsFalse(target.Activated);
            Stand(-1.51f);
            yield return WaitForDoors(door);
            Assert.IsTrue(target.Activated,"Did not reverse when the player stepped in");
            Stand(-.65f);
            s.saveKey=key;
            Assert.IsTrue(s.SaveCheckpoint());
            SceneManager.LoadScene("MainWorld");
            yield return null; yield return null;
            s=Object.FindAnyObjectByType<StoryCampaign>();
            s.saveKey=key;
            Assert.IsTrue(s.LoadCheckpoint());
            var entries=Object.FindObjectsByType<ChaletDoor>(FindObjectsInactive.Exclude);
            Assert.AreEqual(12,entries.Length);
            var open=entries.Single(d=>d.GetComponent<SupplyTarget>().Activated);
            Assert.AreEqual("chalet.post",open.GetComponent<SupplyTarget>().storyNode);
            Assert.Greater(open.right.localPosition.x,.78f);
            Assert.IsFalse(open.Moving);
        }
        finally { JourneyFiles.RemoveTestSlot(key); }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator WalkBothBranchesAndBothSlopes()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var s=Object.FindAnyObjectByType<StoryCampaign>();
        s.Begin();
        var controller=s.GetComponent<CharacterController>();
        Assert.IsTrue(s.Trail.Gate.Locked);
        Assert.Less(Vector3.Distance(s.transform.position,GameObject.Find("hunters").transform.position),3);
        Assert.IsTrue(GameObject.Find("hunters").GetComponentInChildren<Light>().gameObject.activeInHierarchy);
        Assert.IsTrue(s.Trail.stops.All(stop=>!stop.InArea));
        s.Trail.Move(new Vector3(1,0,22.4f));
        Assert.Greater(s.transform.position.z,18);
        for(int i=0;i<80;i++) controller.Move(Vector3.back*.1f+Vector3.down*.03f);
        Assert.Greater(s.transform.position.z,18);
        OpenGate(s);
        var gate=s.Trail.Station(5);
        var panel=s.Trail.Route.stations[5].gameObject;
        float deadline=Time.realtimeSinceStartup+3;
        while(panel.activeSelf && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.IsFalse(panel.activeSelf,"Unlocked gate did not finish lifting.");
        Physics.SyncTransforms();
        var blockers=Physics.RaycastAll(gate+Vector3.up+Vector3.forward,Vector3.back,2,
            ~0,QueryTriggerInteraction.Ignore).Where(hit=>!hit.transform.IsChildOf(s.transform));
        CollectionAssert.IsEmpty(blockers.Select(hit=>hit.collider.name).ToArray(),"Raised gate still blocks the traveller");

        void Path(string label,float y,params (float x,float z)[] points)
        {
            s.Trail.Move(new Vector3(points[0].x,y,points[0].z));
            controller.Move(Vector3.down*.24f);
            foreach(var p in points)
            {
                for(int i=0;i<320;i++)
                {
                    var offset=new Vector3(p.x-s.transform.position.x,0,p.z-s.transform.position.z);
                    if(offset.magnitude<.13f)break;
                    controller.Move(offset.normalized*.112f+Vector3.down*.07f);
                    if(i==319 || s.transform.position.y < -1)
                    {
                        Assert.Fail($"{label} blocked towards {p} at {s.transform.position}");
                        return;
                    }
                }
            }
            Assert.AreEqual(y+(label=="lake" || label=="ice"?6:label=="summit"?5:0),s.transform.position.y,.55f,label);
        }
        Path("first bell",0,(-15.3f,23.2f),(-15.5f,28),(-16,32.45f));
        // Stop beside the signpost, not inside it. Both branches start at this same fork.
        Path("road",0,(0,-9),(0,17),(3,24),(0,30),(-2,36),(-2,40),(2,46),(.82f,53));
        Path("lake",0,(.82f,53),(.82f,54),(-10,55),(-18,53),(-26,60),(-36,63),(-44,73),(-44,87),(-37,95),(-17,102),(-8,107),(-8,131));
        Path("workshop",0,(.82f,53),(10,55),(18,53),(26,60),(21,66),(12,74),(10,78),(7,85),(9,97),(17,102),(8,106));
        Path("sled road",0,(-26,72),(-18,73),(-7,72),(7,72),(15,71),(20,71.3f));
        Path("south runner",0,(-6,71.22f),(6,71.22f));
        Path("north runner",0,(6,72.78f),(-6,72.78f));
        Path("ice",0,(8,112),(8,131));
        Path("summit",6,(0,142),(0,156),(0,160.5f));
        var keeper=s.Trail.stops.OfType<SnowKeeper>().Single();
        keeper.Tick(.02f);
        Assert.IsTrue(keeper.Asking,"The sentry must be reachable from the summit slope");
        keeper.Answer(25);
        keeper.Tick(1);
        Physics.SyncTransforms();
        Path("cave",11,(0,160.5f),(0,163),(0,183),(0,185));
        Path("vault",11,(0,188),(0,194),(-3,197),(0,199),(2,204),(0,210),(0,216));
        var beacon=GameObject.Find("beacon").GetComponent<SupplyTarget>();
        Assert.IsTrue(ProximityTarget.Reachable(s.transform,beacon,beacon.Range));
        for(int i=0;i<16;i++) controller.Move(Vector3.forward*.1f+Vector3.down*.03f);
        Assert.Less(s.transform.position.z,beacon.transform.position.z-.4f,"Walked into the beacon");
        var entry=Object.FindObjectsByType<SupplyTarget>(FindObjectsInactive.Exclude)
            .Single(t=>t.storyNode=="chalet.post");
        s.Trail.Move(new Vector3(8,0,1.43f));
        Physics.SyncTransforms();
        entry.Interact(s.GetComponent<MarketAdventure>());
        Assert.IsTrue(entry.Activated);
        yield return WaitForDoors(entry.GetComponent<ChaletDoor>());
        Physics.SyncTransforms();
        Path("shelter",0,(8,1),(8,5));
        Path("island",0,(-28,87),(-34,85),(-39,83));
        Assert.IsFalse(Camera.main.orthographic);
        var rig=Camera.main.GetComponent<ThirdPersonCamera>();
        Assert.AreEqual(s.transform,rig.target);
        rig.yaw=90;
        Assert.Less(Vector3.Distance(Vector3.right,rig.GroundDirection(Vector2.up)),.001f);
        rig.yaw=0;
        s.Trail.Move(new Vector3(8,.42f,5));
        int entryFrame=Time.frameCount;
        yield return new WaitUntil(()=>Time.frameCount>=entryFrame+2);
        var player=s.GetComponent<MarketAdventure>();
        player.Supplies.Winter.Simulate(.6f);
        Assert.IsTrue(player.Supplies.Winter.Inside);
        Assert.IsTrue(s.Trail.Route.huts.All(t=>t.GetComponent<Renderer>().enabled));
        rig.smoothCamera=false;
        for(int angle=0;angle<360;angle+=45)
        {
            rig.yaw=angle;
            rig.pitch=20;
            int frame=Time.frameCount;
            yield return new WaitUntil(()=>Time.frameCount>=frame+2);
            var head=s.transform.position+Vector3.up*1.45f;
            Assert.Less(Vector3.Distance(head,rig.transform.position),rig.distance+.01f);
            Assert.IsFalse(Physics.Linecast(head,rig.transform.position,~0,QueryTriggerInteraction.Ignore),"Wall at "+angle);
        }
        var weather=player.Supplies.Winter;
        var outside=weather.Sky;
        // The editor test coroutine can advance before the next player LateUpdate.
        IEnumerator Arrive(WinterSky expected)
        {
            float timeout=Time.realtimeSinceStartup+2;
            do { yield return null; } while(weather.Sky!=expected && Time.realtimeSinceStartup<timeout);
            Assert.AreEqual(expected,weather.Sky);
        }
        s.Trail.Move(new Vector3(-28,0,72)); yield return Arrive(WinterSky.Wind);
        s.Trail.Move(new Vector3(0,11,166)); yield return Arrive(WinterSky.Blizzard);
        s.Trail.Move(new Vector3(0,11,195)); yield return Arrive(WinterSky.Fog);
        Assert.AreEqual(outside,weather.CaptureWeather().sky);
        s.Trail.Move(s.Trail.StartPoint); yield return Arrive(outside);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator OrbitEachRegionAndExerciseTraveller()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var s=Object.FindAnyObjectByType<StoryCampaign>();
        s.Begin();
        OpenGate(s);
        var rig=Camera.main.GetComponent<ThirdPersonCamera>();
        rig.smoothCamera=false;
        var actor=s.GetComponent<ExplorerController>();
        yield return null;
        yield return null;
        var animator=actor.animator;
        foreach(string clip in new[]{"Idle","Walk","Run","Sprint","Crouch","Jump","Fall","Land","Gather","Interact"})
            Assert.IsTrue(animator.runtimeAnimatorController.animationClips.Any(c=>c.name==clip),clip);
        foreach(var point in new[]{new Vector3(0,0,-9),new Vector3(0,0,31),new Vector3(-37,0,95),
                new Vector3(21,0,66),new Vector3(-8,0,110),new Vector3(0,11,166),new Vector3(0,11,196)})
        {
            s.Trail.Move(point);
            for(int angle=0;angle<360;angle+=45)
            {
                rig.yaw=angle;
                rig.pitch=14;
                // The editor coroutine can tick several times per rendered frame.
                Physics.SyncTransforms();
                int frame=Time.frameCount;
                yield return new WaitUntil(()=>Time.frameCount>=frame+2);
                var pivot=s.transform.position+Vector3.up*1.45f;
                Assert.Less(Mathf.Abs(Mathf.DeltaAngle(angle,rig.transform.eulerAngles.y)),.1f);
                if(Physics.Linecast(pivot,rig.transform.position,out var obstruction,~0,QueryTriggerInteraction.Ignore))
                    Assert.Fail($"Hit {obstruction.collider.name} at {pivot} heading {angle}, camera {rig.transform.position}");
                Assert.Greater(Camera.main.WorldToViewportPoint(pivot).z,.05f);
            }
        }
        yield return new ExitPlayMode();
    }

    [Test]
    public void OfficialEndingKeepsTheLetterInBothLanguages()
    {
        var art=Resources.Load<Texture2D>("WinterMemories");
        Assert.IsNotNull(art);
        Assert.AreEqual(art.width,art.height);
        Assert.GreaterOrEqual(art.width,1024);
        Assert.AreEqual(4,WinterStory.Pages);
        for(int i=0;i<WinterStory.Pages;i++)
        {
            var lt=WinterStory.Chapter(i,false);
            var en=WinterStory.Chapter(i,true);
            Assert.AreEqual(i,lt.picture);
            Assert.AreEqual(i,en.picture);
            Assert.AreNotEqual(lt.title,en.title);
            Assert.IsNotEmpty(lt.body);
            Assert.IsNotEmpty(en.body);
            Assert.AreNotEqual(lt.body,en.body);
        }
        StringAssert.Contains("Tu esi mano vienintelis draugas.",WinterStory.Chapter(0,false).closing);
        StringAssert.Contains("only friend",WinterStory.Chapter(0,true).closing);
        StringAssert.DoesNotContain("draugas",WinterStory.Photograph(false).body);
        StringAssert.Contains("anglį",WinterStory.Chapter(1,false).body);
        StringAssert.Contains("atsiprašė",WinterStory.Chapter(2,false).closing);
        Assert.AreEqual("Kalėdos išgelbėtos!",WinterStory.Chapter(3,false).title);
        Assert.AreEqual("Ačiū, kad suspėjote iki vidurnakčio!",WinterStory.Chapter(3,false).closing);
        StringAssert.Contains("midnight",WinterStory.Chapter(3,true).closing);
    }

    [UnityTest]
    public IEnumerator RestoreWorldThenLightCaveBeacon()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var s=Object.FindAnyObjectByType<StoryCampaign>();
        var p=s.GetComponent<MarketAdventure>();
        var slot="TECHIN.test.world."+System.Guid.NewGuid().ToString("N");
        void Place(float x,float z,float y=0)
        {
            s.Trail.Move(new Vector3(x,y,z));
            Physics.SyncTransforms();
        }
        void UseTarget(WorldTarget n)
        {
            Assert.IsNotNull(n);
            Assert.AreSame(n,ProximityTarget.Nearest(s.transform,WorldTarget.Active,p.Supplies.Winter.InteractionRange),n.name);
            n.Interact(p);
        }
        void Use(string id)
        {
            var n=Object.FindObjectsByType<SupplyTarget>(FindObjectsInactive.Exclude)
                .Single(t=>t.storyNode==id || t.storyNode.StartsWith(id+".01 "));
            var v=n.transform.position;
            Place(v.x,v.z-.74f,v.y);
            UseTarget(n);
            if(n.kind==SupplyKind.Witness || n.kind==SupplyKind.Letter) p.ReturnToWorld();
            if(n.itemId=="shard") Assert.IsTrue(s.HasShard(id),id);
        }
        TrailStop Stop(int i)=>s.Trail.stops.Single(t=>t.Number==i);
        try
        {
            s.Begin();
            CollectionAssert.AreEquivalent(Enumerable.Range(3,19),s.Trail.stops.Select(t=>t.Number));
            Assert.IsNotEmpty(Object.FindObjectsByType<StickySnowdrift>(FindObjectsInactive.Exclude));
            Assert.IsNotEmpty(Object.FindObjectsByType<FallingIcicle>(FindObjectsInactive.Exclude));
            for(int i=1;i<=21;i++)
                Assert.AreEqual(1,s.book.quests.Count(q=>q.events.Contains($"challenge-{i:00}.completed")));
            Assert.AreEqual(7,s.Trail.Route.shards.Select(t=>WorldRoute.Region(t.transform.position)).Distinct().Count());
            var route=s.Trail.Route;
            Assert.IsTrue(route.shards.All(n=>!n.isActiveAndEnabled));
            Assert.IsFalse(s.Collect("split-stone"));
            var gate=route.stations[5].GetComponent<TrailAction>();
            foreach(int i in new[]{2,0,1})
            {
                Place(1,19.5f);
                UseTarget(gate);
                Assert.IsTrue(s.Trail.Gate.Locked);
                var t=route.bells[i];
                Place(t.position.x,t.position.z-1.52f);
                UseTarget(t.GetComponent<TrailAction>());
                p.ReturnToWorld();
                Assert.IsFalse(t.Find("Bell key").gameObject.activeSelf);
            }
            Assert.AreEqual(3,route.shards.Count(n=>n.isActiveAndEnabled));
            Place(1,19.5f); UseTarget(gate);
            Assert.IsFalse(s.Trail.Gate.Locked);
            Place(CaveBats.VillageStand.x,CaveBats.VillageStand.z+1);
            UseTarget(s.Trail.Bats.Lantern.GetComponent<TrailAction>());
            Assert.IsTrue(s.Trail.Bats.Packed);
            Use("beacon"); Assert.IsFalse(s.FinaleOpen);
            Use("letter"); Use("courier"); Use("gate"); Use("matches"); Use("wood"); Use("stove");
            Assert.IsTrue(s.HasEvent("stove"));
            yield return null;
            Assert.IsTrue(route.shards.First(n=>n.storyNode=="ember").isActiveAndEnabled);
            Use("ember"); Use("split-stone");
            var puzzle=(MemoryForest)Stop(15);
            Place(-13,41);
            for(int len=3;len<=5;len++)
            {
                puzzle.Tick(6);
                int[] order={2,0,3,1,2};
                for(int i=0;i<len;i++)
                {
                    Place(-13+(order[i]-1.5f)*2.3f,42.37f); puzzle.Tick(.05f);
                    Place(-13,41); puzzle.Tick(.05f);
                }
            }
            Assert.IsTrue(puzzle.Open);
            Use("fox-track");
            var center=s.Trail.Station(6);
            foreach(var print in Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude)
                .Where(t=>t.name=="Frost print" && t.position.z<center.z).OrderBy(t=>t.position.z))
            {
                Place(print.position.x,print.position.z);
                Stop(6).Tick(.3f);
            }
            Place(center.x,center.z-.9f,.43f); Stop(6).Tick(.1f);
            Use("blue-ice"); Use("hoarfrost");
            Use("archive"); Use("dial");
            Assert.IsFalse(((KeyGate)Stop(5)).Locked);
            yield return null;
            Use("old-dial");
            Place(23.85f,71.8f); UseTarget(s.Trail.Clock.Window);
            Assert.IsTrue(s.Trail.Clock.HasPhoto);
            p.ReturnToWorld();
            Place(29,85.26f); UseTarget(route.shards.Single(t=>t.storyNode=="postmark"));
            Assert.IsFalse(s.HasShard("postmark"));
            var shadow=s.Trail.Shadow;
            shadow.Tick(4);
            var witness=shadow.Runner.position;
            Place(witness.x,witness.z-.9f);
            UseTarget(shadow.Runner.GetComponent<TrailAction>());
            Assert.IsTrue(s.HasShard("postmark"));
            p.ReturnToWorld();
            Assert.AreEqual(8,s.Count);
            s.saveKey=slot; Assert.IsTrue(s.SaveCheckpoint());
            SceneManager.LoadScene("MainWorld");
            yield return null; yield return null;
            s=Object.FindAnyObjectByType<StoryCampaign>(); p=s.GetComponent<MarketAdventure>();
            s.saveKey=slot;
            Assert.IsTrue(s.LoadCheckpoint());
            Assert.AreEqual(8,s.Count);
            Assert.IsTrue(s.Trail.Route.seals.All(t=>!t.activeSelf),"A restored passage should open before the next frame");
            yield return null;
            Assert.IsTrue(((MemoryForest)Stop(15)).Open);
            Assert.IsFalse(s.Trail.Gate.Locked);
            Assert.IsTrue(s.Trail.Route.shards.Single(n=>n.storyNode=="deep-snow").isActiveAndEnabled);
            Use("moon"); Use("deep-snow");
            Assert.AreEqual(10,s.Count,"Both pass shards are available before jumping");
            Place(0,141,6); Stop(8).Tick(.1f);
            Assert.IsFalse(s.HasEvent("challenge-08.completed"),"Coming from the summit is not a jump");
            Place(0,133,6); Stop(8).Tick(.1f);
            foreach(float crest in new[]{135f,140f})
            {
                Place(0,crest-1,6); Stop(8).Tick(.1f);
                Place(0,crest-.25f,6.91f); Stop(8).Tick(.1f);
                Place(0,crest+.25f,6.93f); Stop(8).Tick(.1f);
                Place(0,crest+1,6); Stop(8).Tick(.1f);
            }
            Assert.IsTrue(s.HasEvent("challenge-08.completed"));
            Assert.IsFalse(s.Trail.Route.shards.Single(n=>n.storyNode=="deep-snow").isActiveAndEnabled);
            Place(-8,139,6); UseTarget(s.Trail.Route.crossings[1].GetComponent<TrailAction>());
            Assert.AreEqual(0,WorldRoute.Region(s.transform.position));
            UseTarget(s.Trail.Route.crossings[0].GetComponent<TrailAction>());
            Assert.AreEqual(4,WorldRoute.Region(s.transform.position));
            Place(0,160,11); Stop(12).Tick(.01f); ((SnowKeeper)Stop(12)).Answer(25);
            Assert.IsTrue(s.HasEvent("challenge-12.completed"));
            Assert.IsTrue(s.Trail.Gift.Carrying);
            Use("north");
            Assert.IsTrue(s.Trail.Bats.Packed);
            Place(0,182.5f,11); Stop(10).Tick(.04f);
            Assert.AreEqual(8,s.Trail.Bats.Charge);
            Place(0,185,11); Stop(10).Tick(.4f);
            Assert.AreEqual(11,s.Count);
            Assert.IsFalse(s.Collect("hearth"));
            Assert.IsTrue(s.Trail.Clock.HasPhoto);
            Place(-10,204,11);
            UseTarget(s.Trail.Watch.Guard);
            Assert.IsFalse(s.Trail.Watch.Peace,"The opening attack cannot be skipped.");
            s.Trail.Watch.Tick(.01f);
            for(int wave=0;wave<3;wave++)
            {
                Assert.AreEqual(wave,s.Trail.Watch.Attack);
                Place(wave%2==0?-12:-9,203,11);
                s.Trail.Watch.Tick(1.45f);
                Assert.Greater(s.transform.position.z,200,"Mist caught the traveller outside the marked radius.");
                s.Trail.Watch.Tick(2.21f);
            }
            Assert.AreEqual(3,s.Trail.Watch.Attack);
            Place(-10,204,11);
            UseTarget(s.Trail.Watch.Guard);
            s.Trail.Watch.Tick(1);
            Assert.IsTrue(s.Trail.Watch.Letter.isActiveAndEnabled);
            Use("hearth");
            Place(0,205,11);
            Stop(14).Tick(1.65f);
            var landing=GameObject.Find("H");
            Assert.IsNotNull(landing);
            Assert.AreEqual(12.05f,landing.transform.position.y,.01f,"CHA must land on the cave floor");
            Assert.AreEqual(12,s.Count);
            Assert.AreEqual(12,p.Supplies.Bag.Count("shard"));
            Use("beacon");
            Assert.IsTrue(s.HasEvent("challenge-16.completed"));
            Assert.AreEqual(JourneyState.Victory,s.State);
            // Players who missed the optional box still get the entire story.
            Assert.IsFalse(s.HasEvent(WinterStory.LetterEvent));
            Assert.AreEqual(0,p.EpiloguePage);
            Assert.IsFalse(s.Finish());
            float remaining=p.Supplies.Winter.Vitals.MinutesLeft;
            var oldSky=RenderSettings.skybox;
            var oldView=Camera.main.transform.position;
            var keyboard=InputSystem.AddDevice<Keyboard>();
            try
            {
                foreach(var (key,expected) in new[]{(Key.RightArrow,1),(Key.Enter,2),(Key.RightArrow,3),
                    (Key.LeftArrow,2),(Key.Escape,3),(Key.R,0)})
                {
                    // Deliver each transition in the player input buffer, after editor events have drained.
                    int ticks=0;
                    bool pressed=false;
                    _=keyboard[key].wasPressedThisFrame;
                    void SendKey()
                    {
                        if(InputState.currentUpdateType!=InputUpdateType.Dynamic || ticks>=2) return;
                        InputState.Change(keyboard,ticks++==0?new KeyboardState(key):new KeyboardState());
                        keyboard.MakeCurrent();
                        if(ticks==1) pressed=keyboard[key].wasPressedThisFrame;
                    }
                    InputSystem.onAfterUpdate+=SendKey;
                    try
                    {
                        float timeout=Time.realtimeSinceStartup+3;
                        while(ticks<2 && Time.realtimeSinceStartup<timeout) yield return null;
                        Assert.AreEqual(2,ticks,"Missing player input update");
                        Assert.IsTrue(pressed,$"Missing {key} transition, device enabled={keyboard.enabled}");
                        bool joined=key==Key.RightArrow && expected==WinterStory.Pages-1;
                        Assert.AreEqual(joined,p.Rekindling,key.ToString());
                        if(joined)
                        {
                            Assert.AreNotSame(oldSky,RenderSettings.skybox);
                            Assert.AreEqual(0,WorldRoute.Region(Camera.main.transform.position),"Camera must frame the village");
                            Assert.AreEqual(6,WorldRoute.Region(s.transform.position),"Keep the traveller at the cave beacon");
                        }
                        else
                        {
                            Assert.AreSame(oldSky,RenderSettings.skybox);
                            Assert.Less(Vector3.Distance(oldView,Camera.main.transform.position),.01f);
                        }
                        Assert.AreEqual(expected,p.EpiloguePage,$"{key}, active={p.isActiveAndEnabled}, keepsake={p.ReadingKeepsake}, current={Keyboard.current==keyboard}");
                    }
                    finally { InputSystem.onAfterUpdate-=SendKey; }
                }
            }
            finally { InputSystem.RemoveDevice(keyboard); }
            Assert.AreEqual(remaining,p.Supplies.Winter.Vitals.MinutesLeft);
            Assert.AreEqual(JourneyState.Victory,s.State);
        }
        finally { JourneyFiles.RemoveTestSlot(slot); }
        yield return new ExitPlayMode();
    }
}
