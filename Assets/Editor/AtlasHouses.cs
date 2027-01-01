using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class Atlas
{
    enum Trade { Toymaker, Scribe, Ranger, Sailor, Clockmaker, Astronomer }
    static readonly Dictionary<Trade,StorybookMesh> suites=new();

    static Transform Part(Transform parent,string name)
    {
        if(parent.Find(name) is Transform existing) return existing;
        var child=new GameObject(name).transform;
        child.SetParent(parent,false);
        return child;
    }

    static T Fit<T>(Transform parent) where T:Component =>
        parent.TryGetComponent<T>(out var existing)?existing:parent.gameObject.AddComponent<T>();

    static void Carving(Transform parent,string name,StorybookMesh model)
    {
        Fit<MeshFilter>(parent).sharedMesh=AtlasMesh(name,model);
        Fit<MeshRenderer>(parent).sharedMaterials=model.materials.ToArray();
    }

    static void FitBoxes(Transform parent,params (Vector3 center,Vector3 size)[] shapes)
    {
        var existing=parent.GetComponents<BoxCollider>();
        for(int i=0;i<shapes.Length;i++)
        {
            var box=i<existing.Length?existing[i]:parent.gameObject.AddComponent<BoxCollider>();
            box.center=shapes[i].center;
            box.size=shapes[i].size;
        }
    }

    static void UpdateBuilding(string name,Action<Transform> update)
    {
        var path=Dir+name+".prefab";
        var go=PrefabUtility.LoadPrefabContents(path);
        try
        {
            update(go.transform);
            PrefabUtility.SaveAsPrefabAsset(go,path,out bool ok);
            if(!ok) throw new InvalidOperationException(path);
        }
        finally { PrefabUtility.UnloadPrefabContents(go); }
    }

    static void FurnishChalet()
    {
        Palette();
        UpdateBuilding("Hearth room",room=>{
            // Retain the five original material slots and their village overrides.
            var floor=new StorybookMesh();
            for(int i=0;i<12;i++)
                floor.Box(i%3==0?bark:wood,P((i-5.5f)*.32f,.242f,0),P(.316f,.025f,3.04f));
            floor.Box(red,P(0,.27f,-.2f),P(1.6f,.03f,1.9f));
            foreach(int s in new[]{-1,1})
            {
                floor.Box(bark,P(1.93f*s,.65f,0),P(.16f,1.3f,3));
                floor.Box(gold,P(.72f*s,.29f,-.2f),P(.042f,.01f,1.8f));
                floor.Box(snow,P(0,.288f,s*.83f-.2f),P(1.46f,.012f,.026f));
            }
            floor.Box(bark,P(0,.65f,1.45f),P(4,1.3f,.14f));
            Carving(room,"Hearth room",floor);
            Carving(Part(room,"Winter tracery"),"Winter tracery",Frontispiece());
            var hearth=Part(room,"Hearth and joinery");
            Carving(hearth,"Hearth and joinery",Hearthside());
            FitBoxes(hearth,(P(0,1.31f,1.18f),P(3.65f,2.13f,.56f)),
                (P(0,.54f,.847f),P(1.26f,.58f,.18f)));
            var light=Part(room,"Hearth glow");
            light.localPosition=P(0,1.64f,.29f);
            var point=Fit<Light>(light);
            point.type=LightType.Point;
            point.color=Hex("FFBE82");
            point.intensity=2.65f;
            point.range=3.65f;
            point.shadows=LightShadows.None;
            var frame=Part(room,"Pocket doors");
            frame.localPosition=P(0,.24f,-1.52f);
            var target=Fit<SupplyTarget>(frame);
            target.kind=SupplyKind.Door;
            target.interactionOffset=P(0,.93f,0);
            var door=Fit<ChaletDoor>(frame);
            foreach(int side in new[]{-1,1})
            {
                var panel=Part(frame,side<0?"West leaf":"East leaf");
                panel.localPosition=Vector3.right*(side*ChaletDoor.HalfWidth*.5f);
                Carving(panel,panel.name,Panel(side));
                FitBoxes(panel,(P(0,.88f,0),P(ChaletDoor.HalfWidth,1.76f,.108f)));
                if(side<0) door.left=panel; else door.right=panel;
            }
        });
        suites.Clear();
        foreach(Trade trade in Enum.GetValues(typeof(Trade)))
        {
            var mesh=WorkshopSuite(trade);
            suites[trade]=mesh;
            AtlasMesh(trade+" suite",mesh);
        }
        AssetDatabase.SaveAssets();
    }

    // IDs stay independent of room names, furniture and the order of the region list.
    static void DressRoom(Transform room)
    {
        (string id,Trade trade,int side) = (RoundToInt(room.position.x),RoundToInt(room.position.z)) switch {
            (-11,5)=>("presents",Trade.Toymaker,1),
            (8,5)=>("post",Trade.Scribe,-1),
            (15,-3)=>("nursery",Trade.Toymaker,-1),
            (-13,-6)=>("ledger",Trade.Scribe,1),
            (-11,28)=>("warden",Trade.Ranger,-1),
            (12,31)=>("trapper",Trade.Ranger,1),
            (-40,68)=>("boathouse",Trade.Sailor,1),
            (-12,89)=>("ferry",Trade.Sailor,-1),
            (36,71)=>("horologist",Trade.Clockmaker,1),
            (40,81)=>("chimes",Trade.Clockmaker,-1),
            (13,86)=>("almanac",Trade.Astronomer,1),
            (12,174)=>("summit",Trade.Astronomer,-1),
            _=>throw new InvalidOperationException("Assign a permanent chalet ID at "+room.position)
        };
        var door=room.GetComponentInChildren<ChaletDoor>().GetComponent<SupplyTarget>();
        door.storyNode="chalet."+id;
        PrefabUtility.RecordPrefabInstancePropertyModifications(door);
        var furniture=Part(room,"Furniture");
        var art=Part(furniture,"Trade and textiles");
        art.localScale=P(side,1,1);
        Fit<MeshFilter>(art).sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>(Dir+trade+" suite.asset");
        Fit<MeshRenderer>(art).sharedMaterials=suites[trade].materials.ToArray();
        FitBoxes(furniture,(P(1.47f*side,.59f,-.14f),P(.69f,.68f,1.64f)),
            (P(.96f*side,.53f,-.23f),P(.36f,.56f,.41f)),
            (P(-1.41f*side,.54f,-.17f),P(.79f,.58f,1.81f)),
            (P(1.47f*side,1.124f,-.162f),P(.396f,.46f,1.131f)));
    }

    static void ClearChalet(Transform t)
    {
        var p=t.position;
        // Turn the post office lantern parallel to the steps, keeping the roadside approach clear.
        if(t.name=="Wayfarer lantern" && Vector3.Distance(p,P(7.14945f,0,1.30482f))<.035f)
            t.rotation=Quaternion.Euler(0,-90,0);
        // Leave the full width of the clockmaker's stair approach free.
        else if(t.name=="Clockwork" && Vector3.Distance(p,P(39,0,76))<.035f)
            t.position=P(37.25f,0,76.35f);
        else if(t.name=="Snowcap boulder" && Vector3.Distance(p,P(12.485f,0,88.558f))<.035f)
            t.position=P(10.24f,0,88.62f);
        else if(t.name=="Candle reed" && Vector3.Distance(p,P(-42.21f,0,66.84f))<.035f)
            t.position=P(-43.26f,0,66.51f);
        else if(t.name=="Candle reed" && Vector3.Distance(p,P(10.66f,11,173.29f))<.035f)
            t.position=P(9,11,173.1f);
        else return;
        PrefabUtility.RecordPrefabInstancePropertyModifications(t);
    }

    [MenuItem("TECHIN/World/Furnish all chalets")]
    static void UpdateChalets()
    {
        if(EditorApplication.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Save edits and leave Play mode first.");
        FurnishChalet();
        foreach(string area in new[]{"01 Starlight Square","02 Frostwood","03 Mirror Lake",
            "04 Clockmakers Court","06 Observatory"})
            UpdateBuilding(area,region=>{
                foreach(Transform room in region)
                    if(room.name=="Hearth room") DressRoom(room);
            });
        AssetDatabase.SaveAssets();
    }
}
