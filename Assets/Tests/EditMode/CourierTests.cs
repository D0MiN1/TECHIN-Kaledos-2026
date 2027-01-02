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
            Assert.AreEqual(JourneyState.NewGame,fresh.Story.State);
            Assert.Less(fresh.DefeatAge,0);
            Assert.IsNull(fresh.LossHint);
        }
        finally { keyboard.Dispose(); }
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
