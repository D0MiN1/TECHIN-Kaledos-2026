using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

using System.Linq;
using static UnityEngine.Mathf;
static class TravellerMotion
{
    const string Path="Assets/Gameplay/Traveller.controller";
    public static void Bind(Animator actor)
    {
        Atlas.Tailor(actor.transform);
        actor.applyRootMotion=false;
        var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(Path) ?? Build();
        var graph=controller.layers[0].stateMachine;
        if(!graph.states.Any(c=>c.state.name=="Death"))
        {
            var death=new AnimationClip{name="Death"};
            AssetDatabase.AddObjectToAsset(death,controller);
            graph.AddState("Death",new Vector3(250,380,0)).motion=death;
        }
        foreach(var clip in AssetDatabase.LoadAllAssetsAtPath(Path).OfType<AnimationClip>()) Animate(clip);
        actor.runtimeAnimatorController=controller;
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
    }

    // Sample a sagittal two-link leg solve in the editor. No per-frame IK or allocations.
    static void Animate(AnimationClip clip)
    {
        string name=clip.name;
        float duration=name switch {
            "Walk"=>.85f,"Run"=>.55f,"Sprint"=>.44f,"Sneak"=>.72f,"Idle"=>3.4f,
            "Jump"=>.38f,"Fall"=>.9f,"Land"=>.27f,"Gather"=>.69f,"Interact"=>.5f,"Death"=>1.85f,_=>2.7f};
        bool loop=name is "Walk" or "Run" or "Sprint" or "Idle" or "Crouch" or "Sneak" or "Fall";
        bool low=name is "Crouch" or "Sneak";
        bool dead=name=="Death";
        float stride=name switch {"Walk"=>.34f,"Run"=>.45f,"Sprint"=>.5f,"Sneak"=>.225f,_=>0};
        float drive=stride*2;
        clip.ClearCurves();
        var curves=new System.Collections.Generic.Dictionary<(string,string),AnimationCurve>();
        const int steps=24;
        for(int i=0;i<=steps;i++)
        {
            float t=(float)i/steps;
            float a=t*PI*2;
            float Wave(float start,float end)=>SmoothStep(0,1,InverseLerp(start,end,t));
            float bend=dead?Wave(.12f,.5f):0;
            float drop=dead?Wave(.49f,.85f):0;
            float impact=dead?Sin(PI*Wave(.82f,1)):0;
            float reach=name is "Gather" or "Interact"?Sin(PI*t):0;
            float gather=name=="Gather"?reach:0;
            float land=name=="Land"?Sin(PI*Wave(0,1)):0;
            float leap=name=="Jump"?Sin(PI*t*.84f):0;
            float air=name=="Fall"?1:0;
            float breathing=loop?Sin(a):0;
            float sway=Sin(a-.55f)*drive;
            float lift=drive*drive*(.5f+.5f*Cos(2*a));
            float height=(low ? .4f:.807f)+.008f*breathing-.084f*drive+.087f*lift-.15f*land-.21f*gather;
            if(dead) height=.807f-.373f*bend-.177f*drop+.039f*impact;
            float lean=(low?66:3)+12*drive+18*land+31*gather+8*reach+8*leap+4*air+1.6f*breathing;
            if(dead) lean=4+24*bend+59*drop-5*impact;
            void Key(string bone,float value,string property="localEulerAnglesRaw.x")
            {
                if(!curves.TryGetValue((bone,property),out var curve))
                    curves[(bone,property)]=curve=new AnimationCurve();
                curve.AddKey(duration*t,value);
            }
            Key("Waist",height,"m_LocalPosition.y");
            Key("Waist",.026f*sway,"m_LocalPosition.x");
            Key("Waist",-lean);
            Key("Waist",7*drive*Cos(a)+8*reach,"localEulerAnglesRaw.y");
            Key("Waist",2.4f*sway+7*drop,"localEulerAnglesRaw.z");
            Key("Waist/Head",dead?-12*bend+10*drop:lean*(low ? .53f:.77f)-15*gather-4*land);
            Key("Waist/Head",-5*drive*Cos(a)+2*breathing,"localEulerAnglesRaw.y");
            Key("Waist/Ribbon",lean-37*drive-8*Sin(a-.8f)-16*air);
            Key("Waist/Ribbon",8*sway,"localEulerAnglesRaw.z");
            for(int side=-1;side<=1;side+=2)
            {
                string suffix=side<0?" L":" R";
                string hip="Waist/Hip"+suffix, knee=hip+"/Knee"+suffix;
                string arm="Waist/Shoulder"+suffix;
                float phase=a+(side<0?PI:0);
                // Nearly linear stance phase keeps the planted shoe travelling backwards at steady speed.
                float forward=stride*Lerp(Cos(phase),Asin(Cos(phase))*2/PI,.59f);
                float swing=Max(0,-Sin(phase));
                float up=swing*swing*(low ? .085f:.21f)*drive;
                float down=height-.134f-up;
                float flex=Acos(Clamp(Sqrt(down*down+forward*forward)/.696f,0,1))*Rad2Deg;
                float thigh=Atan2(forward,down)*Rad2Deg+flex+leap*(side>0?60:4)+air*(side>0?25:5);
                float shin=-2*flex-58*leap-26*air;
                float toe=-12*drive*Sin(phase)-21*swing-20*leap-18*air;
                if(dead) { thigh=13-10*bend-70*drop; shin=-26-66*bend+64*drop; toe=-72*bend; }
                Key(hip,thigh+lean);
                Key(knee,shin);
                Key(knee+"/Foot"+suffix,toe-thigh-shin);
                float elbow=12+drive*48+13*leap+12*air;
                float shoulder=-elbow*.48f-drive*43*Cos(phase-.17f)+2*breathing;
                shoulder+=side>0?reach*54:gather*47;
                shoulder+=side*leap*35+land*22+air*15;
                if(dead) { shoulder=-5+27*bend+38*drop; elbow=10+24*bend-19*drop; }
                Key(arm,shoulder+lean);
                Key(arm,side*(9+6*drive+37*air+17*drop),"localEulerAnglesRaw.z");
                Key(arm+"/Elbow"+suffix,elbow);
            }
        }
        foreach(var pair in curves)
        {
            var curve=pair.Value;
            for(int i=curve.length-2;i>0;i--)
                if(Abs(curve[i].value-curve[i-1].value)<.00001f && Abs(curve[i].value-curve[i+1].value)<.00001f)
                    curve.RemoveKey(i);
            for(int i=0;i<curve.length;i++) curve.SmoothTangents(i,0);
            AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(pair.Key.Item1,typeof(Transform),pair.Key.Item2),curve);
        }
        var settings=AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime=loop;
        settings.stopTime=duration;
        AnimationUtility.SetAnimationClipSettings(clip,settings);
        EditorUtility.SetDirty(clip);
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

        AnimationClip Clip(string name)
        {
            var clip=new AnimationClip{name=name,frameRate=30};
            AssetDatabase.AddObjectToAsset(clip,controller);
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
        gait.AddChild(Clip("Idle"),0);
        gait.AddChild(Clip("Walk"),2);
        gait.AddChild(Clip("Run"),5);
        gait.AddChild(Clip("Sprint"),7.25f);
        var low=Tree("Crouched stride");
        low.AddChild(Clip("Crouch"),0);
        low.AddChild(Clip("Sneak"),2.3f);
        var move=State("Locomotion",gait,260,50);
        var crouch=State("Crouched",low,260,160);
        var jump=State("Jump",Clip("Jump"),530,50);
        var fall=State("Fall",Clip("Fall"),530,160);
        var land=State("Land",Clip("Land"),530,270);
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
            var reach=State(action,Clip(action),0,gather?260:160);
            Link(move,reach,action);
            Link(crouch,reach,action);
            Link(reach,move);
        }
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return controller;
    }
}
