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

    [MenuItem("TECHIN/Art/Refresh traveller motion")]
    static void RefreshMotion()
    {
        foreach(var clip in AssetDatabase.LoadAllAssetsAtPath(Path).OfType<AnimationClip>()) Animate(clip);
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
        int steps=dead?48:24;
        for(int i=0;i<=steps;i++)
        {
            float t=(float)i/steps;
            float a=t*PI*2;
            float Wave(float start,float end)=>SmoothStep(0,1,InverseLerp(start,end,t));
            void Key(string bone,float value,string property="localEulerAnglesRaw.x")
            {
                if(!curves.TryGetValue((bone,property),out var curve))
                    curves[(bone,property)]=curve=new AnimationCurve();
                curve.AddKey(duration*t,value);
            }
            if(dead)
            {
                // A short recoil, one knee giving way, then a late brace with the other arm.
                float recoil=Sin(PI*Wave(0,.235f));
                float kneel=Wave(.105f,.474f);
                float sink=Wave(.47f,.815f);
                float brace=Wave(.345f,.685f);
                float hit=Sin(PI*Wave(.79f,.95f));
                float relax=Wave(.8f,1);
                float pitch=3-12*recoil+25*kneel+62*sink-4*hit-1*relax;
                float hips=.807f-.027f*recoil-.365f*kneel-.207f*sink+.036f*hit+.019f*relax;
                Key("Waist",hips,"m_LocalPosition.y");
                Key("Waist",.064f*kneel-.105f*sink,"m_LocalPosition.x");
                Key("Waist",.026f*recoil-.15f*kneel-.18f*sink,"m_LocalPosition.z");
                Key("Waist",-pitch);
                Key("Waist",-10*recoil+8*kneel-13*sink,"localEulerAnglesRaw.y");
                Key("Waist",6*recoil-9*kneel+15*sink,"localEulerAnglesRaw.z");
                Key("Waist/Head",3+12*recoil-24*kneel+27*brace-6*hit);
                Key("Waist/Head",8*recoil-9*kneel+59*Wave(.59f,.88f)+6*relax,"localEulerAnglesRaw.y");
                Key("Waist/Head",5*kneel+3*hit+4*relax,"localEulerAnglesRaw.z");
                Key("Waist/Ribbon",pitch-25*Wave(.2f,.47f)-48*Wave(.56f,.82f)+31*relax);
                Key("Waist/Ribbon",-16*kneel+39*sink-14*relax,"localEulerAnglesRaw.z");
                for(int s=-1;s<=1;s+=2)
                {
                    string tag=s<0?" L":" R";
                    string leg="Waist/Hip"+tag, shinPath=leg+"/Knee"+tag, sleeve="Waist/Shoulder"+tag;
                    float stagger=s*Sin(PI*Wave(.1f,.56f));
                    float upper=13+10*recoil+16*stagger-4*kneel-(74+s*3)*sink;
                    float lower=-13-11*recoil-95*kneel-4*sink-6*hit;
                    Key(leg,pitch+upper);
                    Key(shinPath,lower-upper);
                    Key(shinPath+"/Foot"+tag,-lower-65*kneel-8*hit+5*relax);
                    float reachOut=Wave(.28f+s*.055f,.63f+s*.055f);
                    float raise=-6+14*recoil+12*kneel+54*reachOut+(s*10-5)*relax;
                    Key(sleeve,pitch+raise);
                    Key(sleeve,s*(9+21*recoil+9*kneel+12*brace+11*relax),"localEulerAnglesRaw.z");
                    Key(sleeve+"/Elbow"+tag,12+29*recoil+25*kneel-21*reachOut+12*hit+7*relax);
                }
                continue;
            }
            // Reach early, hold long enough to read the contact, then release.
            float reach=name is "Gather" or "Interact"?Wave(.045f,.46f)-Wave(.59f,.975f):0;
            float gather=name=="Gather"?reach:0;
            float land=name=="Land"?Wave(0,.27f)-Wave(.27f,.92f):0;
            float leap=name=="Jump"?Wave(0,.4f)-.6f*Wave(.42f,1):0;
            float air=name=="Fall"?1:0;
            float breathing=loop && stride==0 ? Sin(a)*.9f+.1f*Sin(2*a):0;
            float glance=name=="Idle"?Wave(.2f,.4f)-Wave(.56f,.92f):0;
            float sway=Sin(a-.55f)*drive;
            float lift=drive*drive*(.5f+.5f*Cos(2*a+.52f));
            float height=(low ? .4f:.807f)+.008f*breathing-.084f*drive+.077f*lift-.145f*land-.21f*gather;
            float lean=(low?66:3)+12*drive+18*land+31*gather+8*reach+8*leap+4*air+1.6f*breathing;
            Key("Waist",height,"m_LocalPosition.y");
            Key("Waist",.035f*sway+.01f*glance,"m_LocalPosition.x");
            Key("Waist",-lean);
            Key("Waist",7*drive*Cos(a)+8*reach,"localEulerAnglesRaw.y");
            Key("Waist",2.4f*sway,"localEulerAnglesRaw.z");
            Key("Waist/Head",lean*(low ? .53f:.77f)-15*gather-4*land);
            Key("Waist/Head",-5*drive*Cos(a-.15f)+2*breathing+11*glance-5*reach,"localEulerAnglesRaw.y");
            Key("Waist/Head",-1.7f*sway-3*glance,"localEulerAnglesRaw.z");
            float flutter=loop?Sin(a-.8f)*(3+drive*4)+drive*5*Sin(2*a-1.6f):0;
            Key("Waist/Ribbon",lean-42*drive-flutter-25*air-19*leap+15*land);
            Key("Waist/Ribbon",10*sway+4*breathing,"localEulerAnglesRaw.z");
            for(int side=-1;side<=1;side+=2)
            {
                string suffix=side<0?" L":" R";
                string hip="Waist/Hip"+suffix, knee=hip+"/Knee"+suffix;
                string arm="Waist/Shoulder"+suffix;
                float phase=a+(side<0?PI:0);
                // Nearly linear stance phase keeps the planted shoe travelling backwards at steady speed.
                float forward=stride*Lerp(Cos(phase),Asin(Clamp(Cos(phase),-1,1))*2/PI,.69f);
                float swing=Max(0,-Sin(phase));
                // The heel leaves first. Lift peaks before the knee passes under the body.
                float up=swing*swing*(low ? .12f:.245f)*drive*(1-.36f*Cos(phase));
                float down=height-.134f-up;
                float flex=Acos(Clamp(Sqrt(down*down+forward*forward)/.696f,0,1))*Rad2Deg;
                float thigh=Atan2(forward,down)*Rad2Deg+flex+leap*(side>0?60:4)+air*(side>0?25:5);
                float shin=-2*flex-58*leap-26*air;
                float toe=drive*(11*Pow(Max(0,Cos(phase)),5)-swing*(22-19*Cos(phase)))
                    -18*leap-(16+side*7)*air-7*land;
                Key(hip,thigh+lean);
                Key(knee,shin);
                Key(knee+"/Foot"+suffix,toe-thigh-shin);
                float elbow=12+drive*(51-12*Cos(phase-.48f))+13*leap+12*air+8*land-6*reach;
                float shoulder=-elbow*.48f-drive*43*Cos(phase-.17f)+2*breathing;
                shoulder+=side>0?reach*54:gather*47;
                shoulder+=side*leap*35+land*22+air*(15+side*9+5*breathing);
                Key(arm,shoulder+lean);
                Key(arm,side*(9+6*drive+37*air),"localEulerAnglesRaw.z");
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
            // Match both derivatives at the wrap. Avoid a one-frame hitch on every footfall.
            if(loop && curve.length>2)
            {
                var first=curve[0]; var last=curve[curve.length-1];
                float slope=(first.outTangent+last.inTangent)*.5f;
                first.inTangent=first.outTangent=last.inTangent=last.outTangent=slope;
                last.value=first.value;
                curve.MoveKey(0,first);
                curve.MoveKey(curve.length-1,last);
            }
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
