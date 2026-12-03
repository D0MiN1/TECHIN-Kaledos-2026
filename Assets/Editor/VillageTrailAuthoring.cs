using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Coordinates are local to the trail module. Author other territories independently.
public static class VillageTrailAuthoring
{
    const string ScenePath = "Assets/Scenes/VillageTrail.unity";
    const string ModulePath = "Assets/World/VillageTrail.prefab";
    const string Art = "Assets/Storybook/";

    static Transform Group(string name, Transform parent, float x = 0, float z = 0)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = new Vector3(x, 0, z);
        return t;
    }

    static GameObject Prop(Transform parent, string name, float x, float z, float size = 1, float yaw = 0)
    {
        var source = AssetDatabase.LoadAssetAtPath<GameObject>(Art + name + ".prefab");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(source, parent);
        go.transform.localPosition = new Vector3(x, 0, z);
        go.transform.localScale = Vector3.one * size;
        go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
        return go;
    }

    static GameObject Shape(Transform p, string name, PrimitiveType type, string pigment,
        Vector3 position, Vector3 size, bool solid = false)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(p, false);
        go.transform.localPosition = position;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Art + pigment + ".mat");
        if (!solid) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    static SupplyTarget Target(Transform parent, string name, SupplyKind kind, float x, float z)
    {
        var target = Group(name, parent, x, z).gameObject.AddComponent<SupplyTarget>();
        target.kind = kind;
        target.interactionOffset = Vector3.up * .55f;
        return target;
    }

    static void Trail(Transform p, params Vector2[] knots)
    {
        for (int i = 1; i < knots.Length; i++)
        {
            var a = knots[i-1];
            var d = knots[i] - a;
            var center = a + d * .5f;
            var path = Shape(p, "Packed snow", PrimitiveType.Cube, "Glacier ink",
                new Vector3(center.x, .006f, center.y), new Vector3(1.7f,.012f,d.magnitude));
            path.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/World/Packed snow.mat");
            path.transform.localRotation = Quaternion.LookRotation(new Vector3(d.x,0,d.y));
        }
    }

    static void Landscape(Transform module)
    {
        var p = Group("Snowfield and ridges", module);
        Shape(p,"Snowfield",PrimitiveType.Cube,"Blue porcelain snow",new Vector3(0,-.35f,0),new Vector3(30,.7f,30),true);
        // Unbroken outer ridges keep the playable routes inside the scene.
        foreach (int side in new[]{-1,1})
        {
            Shape(p,"Eastern or western bluff",PrimitiveType.Cube,"Amethyst slate",new Vector3(side*14,1,0),new Vector3(2,3,30),true);
            Shape(p,"Northern or southern bank",PrimitiveType.Cube,"Blue porcelain snow",new Vector3(0,1,side*14),new Vector3(27,3,2),true);
        }
        var beyond = Group("Distant snowy foothills",module);
        Shape(beyond,"Valley snow",PrimitiveType.Cube,"Blue porcelain snow",new Vector3(0,-1.2f,0),new Vector3(120,1,120));
        foreach (var wall in p.GetComponentsInChildren<MeshRenderer>())
            if (wall.gameObject.name != "Snowfield") wall.enabled = false;
        for (int i = 0; i < 10; i++)
        {
            float along = -14 + i*3.1f;
            foreach (int side in new[]{-1,1})
            {
                var north = Prop(beyond,"Wind pillow",along,side*14.1f,1,12*i);
                north.transform.localScale = new Vector3(3.2f,1.65f,2.4f);
                var west = Prop(beyond,"Wind pillow",side*14.1f,along,1,18*i);
                west.transform.localScale = new Vector3(2.4f,1.65f,3.2f);
                if (i%2 == 0)
                {
                    Prop(beyond,"Quill spruce",along,side*(16+i%3),1.2f,29*i);
                    Prop(beyond,"Quill spruce",side*(17+i%3),along,1.3f,57*i);
                }
            }
        }
        var roads = Group("Courier tracks", module);
        Trail(roads,new(0,-11),new(0,-6),new(0,3),new(0,8));
        Trail(roads,new(0,-6),new(-6,-4),new(-7,1),new(-5,5),new(0,6));
        var forest = Group("Spruce wood",module);
        foreach (var xy in new Vector2[]{new(-10,-8),new(-9,-5),new(-11,0),new(-10,5),new(-8,8),new(-5,10),
            new(-3,1),new(-3,-2),new(3,-2),new(4,2),new(7,3),new(10,4),new(11,7),new(9,11),new(4,12)})
            Prop(forest,"Quill spruce",xy.x,xy.y,1 + .16f*Mathf.Sin(xy.x),xy.y*31);
        var drift = Group("Grinch shortcut snow",module,0,-1);
        drift.localScale = new Vector3(2.4f,1,2.1f);
        drift.gameObject.AddComponent<StickySnowdrift>();
        Shape(drift,"Wind-packed drift",PrimitiveType.Sphere,"Blue porcelain snow",Vector3.zero,new Vector3(2,.68f,2));
        for (int i = 0; i < 3; i++)
            Prop(module,"Wayfarer lantern",i==1?-8:1.75f,new[]{-9,1,6}[i]);
        for(int i=0;i<4;i++) Prop(module,"Split rail",4.4f,-11+i*2,1,90);
    }

    static void Supplies(Transform module)
    {
        var yard = Group("Village gate and dispatch",module);
        Prop(yard,"Gilt gable refuge",-4,-10,.9f,90);
        Prop(yard,"Wayfarer lantern",2,-10).AddComponent<WinterHeat>();
        var note=Target(yard,"Courier directions",SupplyKind.Letter,1.3f,-9);
        Shape(note.transform,"Dispatch stand",PrimitiveType.Cube,"Honey larch",Vector3.up*.51f,new Vector3(.82f,1,.48f),true);
        Shape(note.transform,"Folded letter",PrimitiveType.Cube,"Blue porcelain snow",Vector3.up*1.04f,new Vector3(.59f,.04f,.36f));
        note.letterLt="Trumpasis kelias užpustytas. Vakarinėje miško kilpoje rasi malkų. Pasiimk degtukų nuo vartų ir užkurk krosnelę šiaurinėje trobelėje. Šukės ieškok į rytus nuo jos, už perskilusio akmens.";
        note.letterEn="The shortcut is snowed in. Find firewood on the western forest loop. Take matches from the gate and light the stove in the northern cabin. Look east of it, behind the split stone.";
        var matches=Target(yard,"Courier matches",SupplyKind.Pickup,-1,-8.6f);
        matches.itemId="matches"; matches.quantity=3;
        Shape(matches.transform,"Parcel",PrimitiveType.Cube,"Madder lacquer",Vector3.up*.28f,new Vector3(.7f,.5f,.5f));
        Shape(matches.transform,"Parcel ribbon",PrimitiveType.Cube,"Old gold",Vector3.up*.29f,new Vector3(.12f,.51f,.51f));

        var logs=Target(module,"Forest woodpile",SupplyKind.Resource,-8.4f,1.8f);
        logs.itemId="wood"; logs.quantity=18;
        logs.firstGatherLt="Nešk malkas į trobelę šiauriniame tako gale.";
        logs.firstGatherEn="Take the wood to the cabin at the north end of the trail.";
        for(int i=0;i<3;i++)
        {
            var log=Shape(logs.transform,"Split larch",PrimitiveType.Cylinder,"Honey larch",
                new Vector3(0,i==2?.48f:.19f,i==2?0:i*.39f-.2f),new Vector3(.42f,.72f,.42f));
            log.transform.localRotation=Quaternion.Euler(0,0,90);
        }
        var home = Group("North refuge",module,0,8);
        Prop(home,"Gilt gable refuge",0,0,1.5f);
        var fire=Target(home,"Refuge stove",SupplyKind.Fire,1.35f,.2f);
        var flame=Shape(fire.transform,"Flame",PrimitiveType.Sphere,"Amber lamplight",Vector3.up*.55f,new Vector3(.47f,.68f,.47f));
        flame.SetActive(false);
        Shape(fire.transform,"Brazier",PrimitiveType.Cylinder,"Amethyst slate",Vector3.up*.22f,new Vector3(.88f,.22f,.88f),true);

        var hollow=Group("Split stone hollow",module,7,8);
        Prop(hollow,"Snowcap boulder",-1,-.8f,1.6f,37);
        Prop(hollow,"Snowcap boulder",1.3f,-.5f,1.3f,-23);
        Prop(hollow,"Waystar splinter",0,1);
    }

    [MenuItem("TECHIN/World/Bake village trail")]
    public static void Bake()
    {
        if(EditorApplication.isPlaying || EditorSceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Save scene edits and exit Play Mode before baking.");
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/LanternGrove.unity");
        if(!EditorSceneManager.SaveScene(scene,ScenePath,true)) throw new InvalidOperationException(ScenePath);
        scene=EditorSceneManager.OpenScene(ScenePath);
        Object.DestroyImmediate(GameObject.Find("Lantern Grove"));
        if(!AssetDatabase.IsValidFolder("Assets/World")) AssetDatabase.CreateFolder("Assets","World");
        var module=Group("Village Trail",null);
        Landscape(module);
        Supplies(module);
        IcicleAuthoring.Install(module);
        if(!PrefabUtility.SaveAsPrefabAssetAndConnect(module.gameObject,ModulePath,InteractionMode.AutomatedAction))
            throw new InvalidOperationException(ModulePath);
        var player=Object.FindAnyObjectByType<ExplorerController>();
        player.transform.position=new Vector3(0,.1f,-9.6f);
        var rig=Object.FindAnyObjectByType<IsometricCamera>();
        rig.transform.position=player.transform.position+Vector3.up-rig.transform.forward*rig.distance;
        if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException(ScenePath);
    }
}
