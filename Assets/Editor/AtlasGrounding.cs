using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static UnityEngine.Mathf;

internal static partial class Atlas
{
    // Refit existing instances without regenerating the world or changing quest references.
    [MenuItem("TECHIN/World/Ground trail scenery")]
    public static void GroundScenery()=>GroundAreas("01 Starlight Square","02 Frostwood","05 Shattered Pass");

    [MenuItem("TECHIN/World/Refit Shattered Pass")]
    static void GroundPass()=>GroundAreas("05 Shattered Pass");

    static void GroundAreas(params string[] areas)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Save edits and exit Play mode first.");
        foreach(string area in areas)
        {
            if(area=="05 Shattered Pass")
            {
                AtlasMesh("Basalt rift",RiftMesh(false));
                WinterFinish.FinishRift();
            }
            using var scope=new PrefabUtility.EditPrefabContentsScope(Dir+area+".prefab");
            SeatScenery(scope.prefabContentsRoot.transform);
        }
    }

    // A tall shaft needs a wider foot and a shallower snow cap than the short bank rocks.
    // The two submeshes keep the existing rock and snow materials on every instance.
    static Mesh GorgeSpire()
    {
        var b=new StorybookMesh();
        Vector3[] Stratum(float y,float radius,float shift)
        {
            var ring=StorybookMesh.Ring(P(shift,y,0),radius,.93f*radius,11,.24f);
            for(int i=0;i<ring.Length;i++)
            {
                float ridge=.103f*Sin(i*4.4f+y*.63f)+.04f*Cos(i*2.7f);
                ring[i]+=P(ridge,.029f*Sin(i*2.34f+y*2),ridge*.67f);
            }
            return ring;
        }
        var ledge=Stratum(.91f,.86f,.087f);
        b.Shell(rock,new[]{
            (Stratum(-.08f,1.35f,0),new Color(.39f,.46f,.68f)),
            (Stratum(.22f,1.14f,-.08f),new Color(.55f,.61f,.83f)),
            (Stratum(.36f,.98f,-.04f),new Color(.71f,.73f,.92f)),
            (Stratum(.58f,.91f,.02f),new Color(.64f,.69f,.92f)),
            (Stratum(.61f,.98f,.04f),new Color(.82f,.86f,1)),
            (ledge,new Color(.93f,.94f,.99f))});
        b.Shell(snow,new[]{(ledge,new Color(.59f,.73f,.88f)),
            (Stratum(.934f,.89f,.092f),new Color(.9f,.955f,1)),
            (Stratum(.98f,.61f,.113f),Color.white)},top:P(.21f,1.024f,.06f));
        var mesh=AtlasMesh("Gorge spire",b);
        AssetDatabase.SaveAssetIfDirty(mesh);
        return mesh;
    }

    // The finished moraine recedes at the north arch. Keep the spruce on its western shoulder.
    static void SeatArchSpruce(Transform tree)
    {
        var p=tree.localPosition;
        if(p.y>1 && Abs(p.z-57.4f)<1 && p.x is >-36.8f and <-34)
            tree.localPosition=P(-36.8f,p.y,p.z);
    }

    static void SeatScenery(Transform region)
    {
        if(region.name=="02 Frostwood")
        {
            foreach(Transform t in region.Find("Foxglove hollow"))
                if(t.name=="Quill spruce") SeatArchSpruce(t);
            return;
        }
        bool village=region.name=="01 Starlight Square";
        if(!village && region.name!="05 Shattered Pass") return;
        if(!village) ClearBridgeApproaches(region);
        Mesh spire=null,wall=null;
        foreach(Transform t in region)
        {
            if(!t.gameObject.activeSelf || t.TryGetComponent<StickySnowdrift>(out _) ||
                t.TryGetComponent<SupplyTarget>(out _)) continue;
            var p=t.localPosition;
            if(village)
            {
                if(t.name is not ("Quill spruce" or "Wind pillow" or "Rose hip spray")) continue;
                // The distant grove is on the lower shelf, one metre below the square.
                if(p.z < -18) p.y=-1;
                if(t.name=="Wind pillow") p.x=Clamp(p.x,-54,54);
                t.localPosition=p;
                continue;
            }

            // The cliff caps are on solid ground at their pivots, but their fronts
            // overhang the gap. Extend those faces, not just the mid-channel stacks.
            if(t.name=="Basalt crown" && Abs(p.z-120) is >=8 and <10)
            {
                if(!wall)
                {
                    wall=AtlasMesh("Rift escarpment",CliffMesh(false,true));
                    AssetDatabase.SaveAssetIfDirty(wall);
                }
                FitEscarpment(t,wall);
                continue;
            }

            // Only the two decks follow Height(z). The gorge floor is ten metres below the south bank.
            if(p.z<112 || p.z>=128) continue;
            switch(t.name)
            {
                case "Basalt crown" when p.z>115 && p.z<124:
                    // Keep the summit at the authored elevation and bury the open foot in the riverbed.
                    var scale=t.localScale;
                    if(!spire) spire=GorgeSpire();
                    FitEscarpment(t,spire);
                    scale.y+=p.y-RiftFloor;
                    t.localScale=scale;
                    t.localPosition=P(p.x,RiftFloor,p.z);
                    break;
                case "Rime quartz":
                    // Each crystal starts on a seam of the sloping rock mesh. Tilt the tips into the ravine.
                    int side=p.z<120?-1:1;
                    float lip=120+side*8;
                    float depth=InverseLerp((side<0?0:6)-.03f,RiftFloor-1,p.y);
                    float faceZ=lip-side*depth*RiftInset(p.x/3);
                    t.localPosition=P(p.x,p.y,faceZ+side*.28f*t.localScale.x);
                    t.localRotation=Quaternion.AngleAxis(-side*24,Vector3.right)*Quaternion.Euler(0,p.x*19,0);
                    break;
                case "Wind pillow":
                case "Snowcap boulder":
                    // Scatter from the north rim belongs on snow. No detached debris in open water.
                    if(p.z>125) t.localPosition=P(p.x,6,128.65f+.35f*Sin(p.x));
                    else t.gameObject.SetActive(false);
                    break;
                case "Split rail":
                    t.gameObject.SetActive(false);
                    break;
            }
        }
    }
}
