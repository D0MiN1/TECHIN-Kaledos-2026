using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

public sealed class CourierTests
{
    const string Scene="Assets/Scenes/MainWorld.unity";

    // Editor input updates can drain queued events before the player sees them.
    sealed class PlayerKeys : System.IDisposable
    {
        readonly Keyboard device=InputSystem.AddDevice<Keyboard>();
        public Key Held;
        public int Updates { get; private set; }

        public PlayerKeys()
        {
            _=device.enterKey.wasPressedThisFrame;
            _=device.upArrowKey.wasPressedThisFrame;
            _=device.downArrowKey.wasPressedThisFrame;
            _=device.spaceKey.wasPressedThisFrame;
            InputSystem.onAfterUpdate+=Apply;
        }

        void Apply()
        {
            if(InputState.currentUpdateType!=InputUpdateType.Dynamic) return;
            InputState.Change(device,Held==Key.None ? new KeyboardState() : new KeyboardState(Held));
            device.MakeCurrent();
            Updates++;
        }

        public void Dispose()
        {
            InputSystem.onAfterUpdate-=Apply;
            InputSystem.RemoveDevice(device);
        }
    }

    [Test]
    public void ArticulatedClipsKeepTheControllerRootFixed()
    {
        EditorSceneManager.OpenScene(Scene);
        var actor=Object.FindAnyObjectByType<ExplorerController>().animator;
        var clips=actor.runtimeAnimatorController.animationClips;
        foreach(string name in new[]{"Idle","Walk","Run","Sprint","Crouch","Sneak","Jump","Fall","Land","Gather","Interact","Death"})
        {
            var clip=clips.Single(c=>c.name==name);
            var bindings=UnityEditor.AnimationUtility.GetCurveBindings(clip);
            Assert.IsFalse(bindings.Any(b=>b.path.Length==0),name);
            if(clip.isLooping)
            {
                foreach(var binding in bindings)
                {
                    var curve=UnityEditor.AnimationUtility.GetEditorCurve(clip,binding);
                    Assert.AreEqual(curve[0].value,curve[curve.length-1].value,.0001f,name+" "+binding.path);
                    Assert.AreEqual(curve[0].outTangent,curve[curve.length-1].inTangent,.001f,name+" "+binding.path);
                }
            }
            foreach(var binding in bindings) Assert.IsNotNull(actor.transform.Find(binding.path),binding.path);
            Assert.IsTrue(bindings.Any(b=>b.path.EndsWith("Knee L")),name);
            Assert.IsTrue(bindings.Any(b=>b.path.EndsWith("Elbow R")),name);
        }
        Assert.IsFalse(clips.Single(c=>c.name=="Death").isLooping);
    }

    [UnityTest]
    public IEnumerator DefeatFollowsSummitSlopeWithoutTurningTheRigAround()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var actor=Object.FindAnyObjectByType<ExplorerController>();
        var story=actor.GetComponent<StoryCampaign>();
        story.Begin();
        story.Trail.Move(new Vector3(0,8.5f,150));
        var rig=actor.animator.transform;
        var facing=rig.forward;
        yield return new WaitForSeconds(.16f);
        actor.GetComponent<MarketAdventure>().Supplies.Winter.Vitals.Health=0;
        yield return new WaitForSecondsRealtime(1.95f);
        Assert.IsTrue(Physics.Raycast(actor.transform.position+Vector3.up*.2f,Vector3.down,out var hit,1));
        Assert.Greater(Vector3.Angle(hit.normal,Vector3.up),15);
        Assert.Less(Vector3.Angle(hit.normal,rig.up),1);
        Assert.Greater(Vector3.Dot(facing,rig.forward),.85f);
        foreach(var side in new[]{" L"," R"})
        {
            var foot=rig.Find($"Waist/Hip{side}/Knee{side}/Foot{side}");
            Assert.Greater(Vector3.Dot(foot.position-hit.point,hit.normal),.075f);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator FatalIcicleFadesToBlackBeforeRetry()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var menu=Object.FindAnyObjectByType<MarketAdventure>();
        var story=menu.Story;
        story.saveKey="TECHIN.test.retry."+System.Guid.NewGuid();
        story.Begin();
        var keyboard=new PlayerKeys();
        try
        {
            var v=menu.Supplies.Winter.Vitals;
            v.TakeDamage(.7f,DamageSource.Penguin);
            v.TakeDamage(.5f,DamageSource.Icicle);
            Assert.AreEqual(DamageSource.Icicle,v.FatalHit);
            float timeout=Time.realtimeSinceStartup+4;
            while(menu.DefeatAge<0 && Time.realtimeSinceStartup<timeout) yield return null;
            Assert.IsNotNull(menu.LossHint,$"No defeat after {keyboard.Updates} input updates, state {story.State}");
            Assert.Zero(menu.DefeatBlackout);
            StringAssert.Contains(menu.T("varveklis","icicle"),menu.LossHint);
            int frame=keyboard.Updates;
            keyboard.Held=Key.Enter;
            while(keyboard.Updates<=frame && Time.realtimeSinceStartup<timeout) yield return null;
            Assert.Greater(keyboard.Updates,frame);
            keyboard.Held=Key.None;
            Assert.IsTrue(story && story.State==JourneyState.GameOver);
            timeout=Time.realtimeSinceStartup+6;
            float previous=0;
            bool fading=false;
            while(menu.DefeatAge<3.8f && Time.realtimeSinceStartup<timeout)
            {
                float shade=menu.DefeatBlackout;
                Assert.GreaterOrEqual(shade,previous);
                if(shade>0 && shade<1) fading=true;
                previous=shade;
                yield return null;
            }
            Assert.IsTrue(fading);
            Assert.AreEqual(1,menu.DefeatBlackout);
            keyboard.Held=Key.Enter;
            timeout=Time.realtimeSinceStartup+6;
            while(story && Time.realtimeSinceStartup<timeout) yield return null;
            keyboard.Held=Key.None;
            Assert.IsFalse(story);
            yield return null;
            var fresh=Object.FindAnyObjectByType<MarketAdventure>();
            timeout=Time.realtimeSinceStartup+3;
            while(fresh.Story.State==JourneyState.NewGame && Time.realtimeSinceStartup<timeout) yield return null;
            Assert.AreEqual(JourneyState.Playing,fresh.Story.State);
            Assert.Less(fresh.DefeatAge,0);
            Assert.IsNull(fresh.LossHint);
        }
        finally { keyboard.Dispose(); }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator TitleCanSelectOlderAutosave() => ChooseOnTitle(true);

    [UnityTest]
    public IEnumerator TitleCanSelectManualSaveInsteadOfNewerAutosave() => ChooseOnTitle(false);

    static IEnumerator ChooseOnTitle(bool automatic)
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var menu=Object.FindAnyObjectByType<MarketAdventure>();
        var story=menu.Story;
        string slot=story.saveKey;
        StringAssert.StartsWith("TECHIN.test.",slot);
        story.Begin();
        var vitals=menu.Supplies.Winter.Vitals;
        vitals.MinutesLeft=137;
        var camp=story.Trail.StartPoint+Vector3.forward;
        story.Trail.Move(camp);
        Assert.IsTrue(story.SaveCheckpoint());
        story.Trail.Move(RacingClock.Site+Vector3.back*1.52f);
        story.Record("echo.wood");
        Assert.IsTrue(story.Collect("split-stone"));
        vitals.MinutesLeft=47.5f;
        story.Pause(true);
        string autoFile=JourneyFiles.TestPath(slot,true);
        float until=Time.realtimeSinceStartup+3;
        while(!System.IO.File.Exists(autoFile) && Time.realtimeSinceStartup<until) yield return null;
        Assert.IsTrue(System.IO.File.Exists(autoFile),"Wait for the milestone to flush in LateUpdate.");
        var preview=story.Preview(JourneySlot.Automatic);
        Assert.IsTrue(preview.HasValue);
        var entry=preview.Value;
        Assert.AreEqual(48,entry.minutes);
        Assert.AreEqual(1,entry.shards);
        Assert.AreEqual(3,WorldRoute.Region(entry.position));
        if(automatic)
            System.IO.File.SetLastWriteTimeUtc(JourneyFiles.TestPath(slot),entry.written.AddSeconds(5));

        yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainWorld");
        yield return null;
        menu=Object.FindAnyObjectByType<MarketAdventure>();
        story=menu.Story;
        Assert.AreEqual(slot,story.saveKey);
        Assert.AreEqual(JourneyState.NewGame,story.State);
        Assert.AreEqual(0,story.Count);
        Assert.AreEqual(0,menu.Supplies.Bag.Count("shard"));
        using(var keyboard=new PlayerKeys())
        {
            foreach(var key in automatic ? new[]{Key.DownArrow,Key.Enter} : new[]{Key.DownArrow,Key.DownArrow,Key.Enter})
            {
                int frame=keyboard.Updates;
                float deadline=Time.realtimeSinceStartup+2;
                keyboard.Held=key;
                while(keyboard.Updates<=frame && Time.realtimeSinceStartup<deadline) yield return null;
                keyboard.Held=Key.None;
                while(keyboard.Updates<=frame+1 && Time.realtimeSinceStartup<deadline) yield return null;
                Assert.Greater(keyboard.Updates,frame+1);
            }
        }
        Assert.AreEqual(JourneyState.Playing,story.State);
        Assert.AreEqual(automatic ? 1 : 0,story.Count);
        Assert.AreEqual(story.Count,menu.Supplies.Bag.Count("shard"));
        Assert.AreEqual(automatic ? 3 : WorldRoute.Region(camp),WorldRoute.Region(story.transform.position));
        if(!automatic) Assert.AreEqual(camp.z,story.transform.position.z,.08f);
        Assert.AreEqual(automatic ? 47.5f : 137,menu.Supplies.Winter.Vitals.MinutesLeft,2);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator ChooseOlderManualSaveAfterDeath() =>
        ChooseOnDefeat(Key.DownArrow,true,milestone:"split-stone");

    [UnityTest]
    public IEnumerator ContinueAfterDefeatRestoresTheLastManualSave() => ChooseOnDefeat(Key.None,true);

    [UnityTest]
    public IEnumerator RestartAfterDefeatKeepsTheSaveAndCurrentDifficulty() => ChooseOnDefeat(Key.DownArrow,true);

    [UnityTest]
    public IEnumerator MenuAfterDefeatSkipsUnavailableContinue() => ChooseOnDefeat(Key.UpArrow,false);

    [UnityTest]
    public IEnumerator UnreadableJourneyAfterDefeatReturnsToTitle() => ChooseOnDefeat(Key.None,true,true);

    [UnityTest]
    public IEnumerator ContinueAfterDeathRestoresShardAndBag() =>
        ChooseOnDefeat(Key.None,true,milestone:"split-stone");

    [UnityTest]
    public IEnumerator ContinueAfterDeathRestoresTheRepairedClockAndPhoto() =>
        ChooseOnDefeat(Key.None,true,milestone:"challenge-19.completed");

    static IEnumerator ChooseOnDefeat(Key direction,bool save,bool corrupt=false,string milestone=null)
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var menu=Object.FindAnyObjectByType<MarketAdventure>();
        var story=menu.Story;
        string slot="TECHIN.test.retry."+System.Guid.NewGuid();
        story.saveKey=slot;
        story.Begin();
        var keyboard=new PlayerKeys();
        try
        {
            var winter=menu.Supplies.Winter;
            var manualPosition=story.Trail.StartPoint+Vector3.forward*1.6f;
            var at=manualPosition;
            string file=JourneyFiles.TestPath(slot);
            string original=null;
            if(save)
            {
                story.Trail.Move(at);
                story.Record("letter");
                winter.Mode=WinterMode.Adventure;
                winter.Vitals.Health=.64f;
                winter.Vitals.MinutesLeft=73;
                Assert.IsTrue(story.SaveCheckpoint());
                // Both copies are expendable test files. Never touch the real slot.
                if(corrupt)
                {
                    System.IO.File.WriteAllText(file,"broken");
                    System.IO.File.WriteAllText(file+".bak","broken");
                }
                original=System.IO.File.ReadAllText(file);
            }
            if(milestone!=null)
            {
                if(milestone=="split-stone")
                {
                    story.Record("echo.wood");
                    var pickup=story.Trail.Route.shards.Single(n=>n.storyNode==milestone);
                    at=pickup.transform.position+Vector3.back*.74f;
                    story.Trail.Move(at);
                    Physics.SyncTransforms();
                    pickup.Interact(menu);
                    Assert.IsTrue(story.HasShard(milestone));
                }
                else
                {
                    at=RacingClock.Site+Vector3.back*1.52f;
                    story.Trail.Move(at);
                    Physics.SyncTransforms();
                    story.Trail.Clock.Window.Interact(menu);
                    Assert.IsTrue(story.HasEvent(milestone));
                    Assert.AreEqual(JourneyState.Paused,story.State);
                }
                string automatic=JourneyFiles.TestPath(slot,true);
                float until=Time.realtimeSinceStartup+3;
                while(!System.IO.File.Exists(automatic) && Time.realtimeSinceStartup<until) yield return null;
                Assert.IsTrue(System.IO.File.Exists(automatic));
                menu.ReturnToWorld();
                story.Trail.Move(story.Trail.StartPoint);
            }
            story.Record("after-save");
            winter.Mode=WinterMode.Hardcore;
            winter.Vitals.TakeDamage(1,DamageSource.RollingOrnament);
            float timeout=Time.realtimeSinceStartup+9;
            while(menu.DefeatAge<3.8f && Time.realtimeSinceStartup<timeout) yield return null;
            Assert.GreaterOrEqual(menu.DefeatAge,3.8f);
            if(direction!=Key.None)
            {
                int frame=keyboard.Updates;
                keyboard.Held=direction;
                while(keyboard.Updates<=frame && Time.realtimeSinceStartup<timeout) yield return null;
                keyboard.Held=Key.None;
                while(keyboard.Updates<=frame+1 && Time.realtimeSinceStartup<timeout) yield return null;
            }
            keyboard.Held=Key.Enter;
            timeout=Time.realtimeSinceStartup+8;
            while(story && Time.realtimeSinceStartup<timeout) yield return null;
            keyboard.Held=Key.None;
            Assert.IsFalse(story,"Selection did not trigger a scene change.");
            yield return null;
            var fresh=Object.FindAnyObjectByType<MarketAdventure>();
            while(fresh.Story.saveKey!=slot && Time.realtimeSinceStartup<timeout) yield return null;
            Assert.AreEqual(slot,fresh.Story.saveKey);
            Assert.Less(fresh.DefeatAge,0);
            Assert.IsFalse(fresh.Story.HasEvent("after-save"));
            if(save) Assert.AreEqual(original,System.IO.File.ReadAllText(file));
            else Assert.IsFalse(JourneyFiles.Exists(slot));
            if(corrupt || direction==Key.UpArrow)
            {
                Assert.AreEqual(JourneyState.NewGame,fresh.Story.State);
                Assert.IsTrue(fresh.BlocksMovement);
            }
            else
            {
                bool manualInstead=direction==Key.DownArrow && milestone!=null;
                bool resumed=direction==Key.None || manualInstead;
                if(manualInstead)
                {
                    at=manualPosition;
                    Assert.IsFalse(fresh.Story.HasShard(milestone));
                    Assert.AreEqual(0,fresh.Story.Count);
                    Assert.AreEqual(0,fresh.Supplies.Bag.Count("shard"));
                    milestone=null;
                }
                Assert.AreEqual(JourneyState.Playing,fresh.Story.State);
                Assert.IsFalse(fresh.BlocksMovement);
                Assert.AreEqual(resumed,fresh.Story.HasEvent("letter"));
                var restored=fresh.Supplies.Winter;
                Assert.AreEqual(resumed?WinterMode.Adventure:WinterMode.Hardcore,restored.Mode);
                Assert.AreEqual(resumed ? .64f : 1f,restored.Vitals.Health,.001f);
                Assert.AreEqual(resumed?at.z:fresh.Story.Trail.StartPoint.z,fresh.transform.position.z,.08f);
                if(resumed) Assert.AreEqual(73,restored.Vitals.MinutesLeft,2);
                if(milestone=="split-stone")
                {
                    Assert.IsTrue(fresh.Story.HasShard(milestone));
                    Assert.AreEqual(1,fresh.Story.Count);
                    Assert.AreEqual(1,fresh.Supplies.Bag.Count("shard"));
                    Assert.IsFalse(fresh.Story.Trail.Route.shards.Single(n=>n.storyNode==milestone).gameObject.activeSelf);
                    Assert.IsFalse(fresh.Story.Collect(milestone));
                }
                else if(milestone!=null)
                {
                    Assert.IsTrue(fresh.Story.HasEvent(milestone));
                    Assert.IsTrue(fresh.Story.Trail.Clock.HasPhoto);
                    Assert.IsFalse(fresh.Story.Trail.Clock.Window.enabled);
                    Assert.AreEqual(1,restored.ClockScale);
                }
            }
        }
        finally { keyboard.Dispose(); JourneyFiles.RemoveTestSlot(slot); }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator CrouchJumpThenCollapseAndHoldFinalPose()
    {
        EditorSceneManager.OpenScene(Scene);
        yield return new EnterPlayMode();
        yield return null;
        var actor=Object.FindAnyObjectByType<ExplorerController>();
        var story=actor.GetComponent<StoryCampaign>();
        var menu=actor.GetComponent<MarketAdventure>();
        var keyboard=new PlayerKeys();
        story.Begin();
        try
        {
            var model=actor.animator.transform;
            var head=model.Find("Waist/Head");
            keyboard.Held=Key.LeftCtrl;
            float deadline=Time.unscaledTime+2;
            while((!actor.IsCrouched || head.position.y-actor.transform.position.y>1) && Time.unscaledTime<deadline)
                yield return null;
            Assert.IsTrue(actor.IsCrouched,$"Updates {keyboard.Updates}, input blocked {menu.BlocksInput}, state {story.State}");
            Assert.Less(head.position.y-actor.transform.position.y,1);
            Assert.AreEqual(Vector3.one,model.localScale);
            keyboard.Held=Key.None;
            yield return new WaitForSeconds(.35f);
            float floor=actor.transform.position.y;
            keyboard.Held=Key.Space;
            deadline=Time.unscaledTime+1;
            while(actor.transform.position.y<floor+.45f && Time.unscaledTime<deadline) yield return null;
            Assert.Greater(actor.transform.position.y,floor+.4f);
            menu.Supplies.Winter.Vitals.Health=0;
            yield return new WaitForSecondsRealtime(2.4f);
            Assert.AreEqual(JourneyState.GameOver,story.State);
            Assert.AreEqual(floor,actor.transform.position.y,.1f);
            Assert.IsTrue(actor.animator.GetCurrentAnimatorStateInfo(0).IsName("Death"));
            Assert.Less(head.position.y-actor.transform.position.y,.48f);
            Assert.Greater(menu.DefeatAge,2);
            Assert.IsTrue(menu.BlocksMovement);
            Assert.IsFalse(Cursor.lockState==CursorLockMode.Locked);
        }
        finally { keyboard.Dispose(); }
        yield return new ExitPlayMode();
    }
}
