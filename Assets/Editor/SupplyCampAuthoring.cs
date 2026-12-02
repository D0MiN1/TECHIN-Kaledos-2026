using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SupplyCampAuthoring
{
    [MenuItem("TECHIN/Add supply camp to market")]
    private static void Build()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/SampleScene.unity" || GameObject.Find("Winter supply camp")) return;
        var camp = new GameObject("Winter supply camp").transform;
        camp.position = new Vector3(0, .08f, -12);
        GameObject Model(string name, Transform parent, PrimitiveType shape, Vector3 pos, Vector3 scale, string material)
        {
            var obj = GameObject.CreatePrimitive(shape);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = pos;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/WinterTownArt/" + material + ".mat");
            return obj;
        }
        SupplyTarget Target(string name, SupplyKind kind, float x, float y, float z)
        {
            var go = new GameObject(name);
            go.transform.SetParent(camp, false);
            go.transform.localPosition = new Vector3(x,y,z);
            var target = go.AddComponent<SupplyTarget>();
            target.kind = kind;
            return target;
        }

        var chest = Target("Provision chest", SupplyKind.Container, -1.65f,.4f,1);
        Model("Oak chest", chest.transform, PrimitiveType.Cube, Vector3.zero, new Vector3(1.2f,.75f,.7f),"Oiled oak");
        Model("Brass latch", chest.transform, PrimitiveType.Cube, new Vector3(0,.15f,-.36f),Vector3.one*.16f,"Brass");
        chest.contents = new[] { new ItemStack("food",3), new ItemStack("water",2), new ItemStack("medkit",1),
            new ItemStack("lantern",1), new ItemStack("battery",3), new ItemStack("axe",1), new ItemStack("coat",1) };
        var matches = Target("Matchbox", SupplyKind.Pickup, .7f,.17f,1.4f);
        matches.itemId = "matches"; matches.quantity = 5;
        Model("Box", matches.transform, PrimitiveType.Cube,Vector3.zero,new Vector3(.38f,.25f,.28f),"Oxblood paint");
        var wood = Target("Firewood pile", SupplyKind.Resource, 2.5f,.3f,1.8f);
        wood.itemId = "wood"; wood.quantity = 6;
        for (int i = 0; i < 3; i++)
            Model("Split log", wood.transform, PrimitiveType.Cylinder, new Vector3(0,i==2?.27f:0,i==2?0:i*.3f-.15f),
                new Vector3(.3f,.6f,.3f),"Oiled oak").transform.localRotation = Quaternion.Euler(0,0,90);

        var fire = Target("Campfire", SupplyKind.Fire, 3.2f,.2f,4);
        var flame = Model("Flame",fire.transform,PrimitiveType.Sphere,Vector3.up*.27f,new Vector3(.5f,.65f,.5f),"Amber glass");
        var light = flame.AddComponent<Light>();
        light.color = new Color(1,.55f,.15f); light.range = 5; light.intensity = 3;
        flame.SetActive(false);
        Model("Hearth",fire.transform,PrimitiveType.Cylinder,Vector3.zero,new Vector3(.96f,.15f,.96f),"Cast iron");

        var door = Target("Camp gate hinge",SupplyKind.Door,-3.6f,1,4.5f);
        Model("Gate",door.transform,PrimitiveType.Cube,new Vector3(.7f,0,0),new Vector3(1.4f,2,.15f),"Oiled oak");
        Model("Hinge post",camp,PrimitiveType.Cube,new Vector3(-3.85f,1,4.5f),new Vector3(.22f,2.1f,.22f),"Cast iron");
        var lever = Target("Gate lever",SupplyKind.Mechanism,-4.5f,.7f,3.8f);
        Model("Handle",lever.transform,PrimitiveType.Cylinder,Vector3.zero,new Vector3(.16f,.6f,.16f),"Brass");
        lever.linkedDoor = door;
        var letter = Target("Sealed letter",SupplyKind.Letter,-2.8f,.55f,-1.7f);
        Model("Parcel",letter.transform,PrimitiveType.Cube,Vector3.down*.25f,new Vector3(.8f,.55f,.65f),"Oiled oak");
        Model("Envelope",letter.transform,PrimitiveType.Cube,Vector3.up*.06f,new Vector3(.42f,.04f,.3f),"Powder snow");
        letter.letterLt = "Prieš 50 metų žvaigždė jau buvo užgesusi. Pirmojo pėdsako ieškok užšalusio ežero pakrantėje. — Kalėdų Senelis";
        letter.letterEn = "Fifty years ago the star went dark. Look for the first trace on the frozen lakeshore. — Santa";
        var shard = Target("Star fragment",SupplyKind.Pickup,1.8f,.4f,-2.8f);
        shard.itemId = "shard";
        Model("Crystal",shard.transform,PrimitiveType.Cube,Vector3.zero,new Vector3(.27f,.58f,.27f),"Clouded ice")
            .transform.localRotation = Quaternion.Euler(15,35,28);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new System.IO.IOException("Camp scene save failed.");
    }
}
