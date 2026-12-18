using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

// Rigid parts use the same local pivots as the prototype, now authored in the scene.
static class TravellerMotion
{
    const string Path="Assets/Gameplay/Traveller.controller";
    static readonly string[] joints={"Hip L","Hip R","Shoulder L","Shoulder R"};

    public static void Bind(Animator actor)
    {
        if(!actor) throw new System.InvalidOperationException("Missing Traveller");
        var root=actor.transform;
        for(int i=0;i<4;i++)
        {
            if(root.Find(joints[i])) continue;
            bool leg=i<2;
            int side=i%2==0?-1:1;
            var pivot=new GameObject(joints[i]).transform;
            pivot.SetParent(root,false);
            pivot.localPosition=new Vector3(side*(leg ? .13f:.29f),leg ? .82f:1.41f,0);
            for(int j=root.childCount-1;j>=0;j--)
            {
                var part=root.GetChild(j);
                bool match=leg ? part.name is "Trouser leg" or "Boot" : part.name is "Sleeve" or "Mitten";
                if(match && Mathf.Sign(part.localPosition.x)==side) part.SetParent(pivot,true);
            }
        }
        actor.applyRootMotion=false;
        actor.runtimeAnimatorController=AssetDatabase.LoadAssetAtPath<AnimatorController>(Path) ?? Build();
    }

    static AnimatorController Build()
    {
        var controller=AnimatorController.CreateAnimatorControllerAtPath(Path);
        var graph=controller.layers[0].stateMachine;
        controller.AddParameter("Speed",AnimatorControllerParameterType.Float);
        controller.AddParameter("Vertical",AnimatorControllerParameterType.Float);
        controller.AddParameter("Grounded",AnimatorControllerParameterType.Bool);
        controller.AddParameter("Crouched",AnimatorControllerParameterType.Bool);
        foreach(string action in new[]{"Interact","Gather"})
            controller.AddParameter(action,AnimatorControllerParameterType.Trigger);

        AnimationClip Clip(string name,float seconds,bool loop,float stride,params float[] pose)
        {
            var clip=new AnimationClip{name=name,frameRate=30};
            AssetDatabase.AddObjectToAsset(clip,controller);
            for(int i=0;i<4;i++)
            {
                float swing=stride*(i%2==0?1:-1)*(i<2?1:-.76f);
                float rest=pose.Length==0?0:pose[i];
                float Sample(int k)=>loop ? rest+swing*Mathf.Cos(k*Mathf.PI/2) :
                    rest*(k==0 || k==4 ? .35f : k==2?1:.8f);
                var keys=new Keyframe[5];
                for(int k=0;k<5;k++) keys[k]=new Keyframe(seconds*k/4,Sample(k));
                var curve=new AnimationCurve(keys);
                for(int k=0;k<5;k++) curve.SmoothTangents(k,0);
                AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(joints[i],typeof(Transform),"localEulerAnglesRaw.x"),curve);
            }
            var settings=AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime=loop;
            AnimationUtility.SetAnimationClipSettings(clip,settings);
            return clip;
        }
        AnimatorState State(string name,Motion motion,int x,int y)
        {
            var state=graph.AddState(name,new Vector3(x,y,0));
            state.motion=motion;
            return state;
        }
        BlendTree Tree(string name)
        {
            var tree=new BlendTree{name=name,blendParameter="Speed",blendType=BlendTreeType.Simple1D,useAutomaticThresholds=false};
            AssetDatabase.AddObjectToAsset(tree,controller);
            return tree;
        }
        var gait=Tree("Stride");
        gait.AddChild(Clip("Idle",3,true,1.4f),0);
        gait.AddChild(Clip("Walk",.88f,true,24),2);
        gait.AddChild(Clip("Run",.58f,true,36),5);
        gait.AddChild(Clip("Sprint",.45f,true,48),7.25f);
        var low=Tree("Crouched stride");
        low.AddChild(Clip("Crouch",2,true,1,18,18,-22,-22),0);
        low.AddChild(Clip("Sneak",.78f,true,22,12,12,-20,-20),2.3f);
        var move=State("Locomotion",gait,260,50);
        var crouch=State("Crouched",low,260,160);
        var jump=State("Jump",Clip("Jump",.34f,false,0,45,-25,-60,32),530,50);
        var fall=State("Fall",Clip("Fall",.74f,true,4,-14,19,-42,-37),530,160);
        var land=State("Land",Clip("Land",.22f,false,0,20,20,-28,-28),530,270);
        graph.defaultState=move;
        void Link(AnimatorState from,AnimatorState to,string condition=null,AnimatorConditionMode mode=AnimatorConditionMode.If,float value=0)
        {
            var edge=from.AddTransition(to);
            edge.hasExitTime=condition==null;
            edge.exitTime=.76f;
            edge.hasFixedDuration=true;
            edge.duration=.09f;
            if(condition!=null) edge.AddCondition(mode,value,condition);
        }
        foreach(var state in new[]{move,crouch})
        {
            Link(state,jump,"Vertical",AnimatorConditionMode.Greater,.1f);
            Link(state,fall,"Grounded",AnimatorConditionMode.IfNot);
        }
        Link(move,crouch,"Crouched");
        Link(crouch,move,"Crouched",AnimatorConditionMode.IfNot);
        Link(jump,land,"Grounded");
        Link(jump,fall,"Vertical",AnimatorConditionMode.Less,0);
        Link(fall,land,"Grounded");
        Link(land,move);
        foreach(var action in new[]{"Interact","Gather"})
        {
            bool gather=action=="Gather";
            var reach=State(action,gather?Clip(action,.55f,false,0,20,16,56,56):Clip(action,.4f,false,0,0,0,5,85),0,gather?260:160);
            Link(move,reach,action);
            Link(crouch,reach,action);
            Link(reach,move);
        }
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return controller;
    }
}
