using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using static StorybookMesh;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;

internal static partial class Atlas
{
    const string Dir="Assets/World/Atlas/";
    const string Scene="Assets/Scenes/MainWorld.unity";
    static Transform root;
    static readonly Dictionary<string,Material> palette=new();
    static Material Ink(string name)
    {
        if(!palette.TryGetValue(name,out var mat))
            palette[name]=mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Storybook/"+name+".mat");
        return mat?mat:throw new Exception(name);
    }
    static Material snow=>Ink("Blue porcelain snow");
    static Material rock=>Ink("Amethyst slate");
    static Material ice=>Ink("Glacier ink");
    static Material bark=>Ink("Ink bark");
    static Material wood=>Ink("Honey larch");
    static Material gold=>Ink("Old gold");
    static Material red=>Ink("Madder lacquer");
    static Material glow=>Ink("Amber lamplight");
    static Material pine=>Ink("Midnight needles");
    static Material magic=>Ink("Grinch phosphor");
    static Vector3 P(float x,float y,float z)=>new(x,y,z);
    static float Height(float z)=>Clamp01((z-112)/16)*6+Clamp01((z-144)/12)*5;
    static Vector3 At(float x,float z,float y=0)=>P(x,Height(z)+y,z);
    static Transform Group(string name,float x=0,float z=0,float y=0)
    {
        var t=new GameObject(name).transform;
        t.SetParent(root,false); t.position=At(x,z,y);
        return t;
    }
    static T Asset<T>(T obj,string path) where T:UnityEngine.Object
    {
        var old=AssetDatabase.LoadAssetAtPath<T>(path);
        if(!old) { AssetDatabase.CreateAsset(obj,path); return obj; }
        EditorUtility.CopySerialized(obj,old);
        EditorUtility.SetDirty(old);
        Object.DestroyImmediate(obj);
        return old;
    }
    static Mesh AtlasMesh(string name,StorybookMesh source)
    {
        string path=Dir+name+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(!mesh) return Asset(source.Bake(name),path);
        source.Bake(name,mesh);
        EditorUtility.SetDirty(mesh);
        return mesh;
    }

    static void Render(Transform t,StorybookMesh b,string name)
    {
        var mesh=Asset(b.Bake(name),Dir+name+".asset");
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=b.materials.ToArray();
    }
    static BoxCollider Solid(Transform t,Vector3 center,Vector3 size)
    {
        var box=t.gameObject.AddComponent<BoxCollider>(); box.center=center; box.size=size;
        return box;
    }
    static Transform Prop(string name,float x,float z,float scale=1,float yaw=0,float y=0)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Dir+name+".prefab");
        if(!prefab) prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Storybook/"+name+".prefab");
        var t=((GameObject)PrefabUtility.InstantiatePrefab(prefab,root)).transform;
        t.position=At(x,z,y); t.localScale=Vector3.one*scale; t.rotation=Quaternion.Euler(0,yaw,0);
        return t;
    }
    static void Begin(string name)=>root=new GameObject(name).transform;
    static void End()
    {
        SpaceScenery(root);
        if(root.name=="02 Frostwood") CarveGrove(root);
        EditTrail(root);
        SeatScenery(root);
        PrefabUtility.SaveAsPrefabAssetAndConnect(root.gameObject,Dir+root.name+".prefab",InteractionMode.AutomatedAction,out bool ok);
        if(!ok) throw new Exception(root.name);
    }
    static void Model(string name,Action<StorybookMesh> build,Vector3 size=default)
    {
        var b=new StorybookMesh(); build(b);
        Model(name,b,size);
    }
    static void Model(string name,StorybookMesh b,Vector3 size)
    {
        var t=new GameObject(name).transform;
        Render(t,b,name);
        if(size!=default) Solid(t,Vector3.up*size.y/2,size);
        else FitPropCollision(t);
        PrefabUtility.SaveAsPrefabAsset(t.gameObject,Dir+name+".prefab");
        Object.DestroyImmediate(t.gameObject);
    }
    internal static void FitPropCollision(Transform t)
    {
        if(t.name is "Basalt crown" or "Cavern basalt" or "Snowcap boulder" or "Rime quartz" or "Aurora quartz")
        {
            FitTerrain(t);
            return;
        }
        if(t.name=="Split rail")
        {
            FitBoxes(t,(P(.04f,.59f,0),P(2.31f,1.2f,.256f)));
            return;
        }
        if(t.name=="Wayfarer lantern")
        {
            FitBoxes(t,(P(-.06f,1.22f,0),P(.28f,2.44f,.27f)),
                (P(.5f,1.85f,0),P(.37f,.59f,.37f)),(P(.25f,2.45f,0),P(.88f,.18f,.18f)));
            return;
        }
        if(t.GetComponent<Collider>()) return;
        switch(t.name)
        {
            case "Wind pillow":
                var drift=t.gameObject.AddComponent<MeshCollider>();
                drift.sharedMesh=t.GetComponent<MeshFilter>().sharedMesh;
                drift.convex=true;
                break;
            case "Log cache": Solid(t,P(0,.42f,0),P(1,.84f,1.08f)); break;
            case "Ribbon parcel": Solid(t,P(0,.27f,0),P(.76f,.54f,.68f)); break;
            case "Post": Solid(t,P(0,.75f,0),P(.27f,1.5f,.28f)); break;
            case "Trail vane": Solid(t,P(0,1.15f,0),P(.22f,2.3f,.22f)); break;
            case "Clockwork": Solid(t,P(0,.89f,0),P(.77f,1.78f,.51f)); break;
            case "Post rider":
                var body=t.gameObject.AddComponent<CapsuleCollider>();
                body.center=Vector3.up*.92f;
                body.radius=.36f;
                body.height=1.84f;
                break;
        }
    }

    [MenuItem("TECHIN/World/Fit prop colliders")]
    static void FitColliders()
    {
        foreach(string name in new[]{"Wind pillow","Log cache","Ribbon parcel","Post","Trail vane","Clockwork","Rime quartz","Aurora quartz"})
        {
            string path=(name=="Wind pillow"?"Assets/Storybook/":Dir)+name+".prefab";
            using var prefab=new PrefabUtility.EditPrefabContentsScope(path);
            FitPropCollision(prefab.prefabContentsRoot.transform);
        }
    }

    [MenuItem("TECHIN/World/Update final challenge journal")]
    static void UpdateJournal()
    {
        var book=AssetDatabase.LoadAssetAtPath<StoryBook>(Dir+"Northern Star.asset");
        AddFinalQuests(book);
        EditorUtility.SetDirty(book);
        AssetDatabase.SaveAssetIfDirty(book);
    }

    static void AddFinalQuests(StoryBook book)
    {
        var quests=new List<StoryBook.Quest>(book.quests);
        int letter=quests.FindIndex(q=>q.events!=null && Array.IndexOf(q.events,"letter")>=0);
        if(letter>=0 && Array.IndexOf(quests[letter].events,"courier")>=0)
        {
            quests[letter]=new StoryBook.Quest {
                lt="Perskaityk laišką miestelio pietuose", en="Read the letter in the south of the village",
                events=new[]{"letter"} };
            quests.Insert(letter+1,new StoryBook.Quest {
                lt="Išklausyk laiškanešį prie varpinės", en="Speak to the courier by the bell tower",
                events=new[]{"courier"}, optional=true });
        }
        var tracks=quests.Find(q=>q.events!=null && Array.IndexOf(q.events,"challenge-06.completed")>=0);
        if(tracks!=null)
        {
            tracks.lt="Žaliais pėdsakais pasiek salą";
            tracks.en="Follow the green tracks to the island";
        }
        var mist=quests.Find(q=>q.events!=null && Array.IndexOf(q.events,"challenge-09.completed")>=0);
        if(mist!=null)
        {
            mist.lt="Praeik pro žalią rūką jo nepalietęs";
            mist.en="Get past the green mist without touching it";
        }

        void Register(int number,string lt,string en,bool optional=false)
        {
            string key=$"challenge-{number}.completed";
            quests.RemoveAll(q=>q.events!=null && Array.IndexOf(q.events,key)>=0);
            quests.Add(new StoryBook.Quest{lt=lt,en=en,events=new[]{key},optional=optional});
        }
        Register(17,"Įveik žaisliukų laviną kalno šlaite","Dodge the ornaments on the summit slope",true);
        Register(18,"Atsiimk batą iš tave sekančio šuns","Recover your boot from the tracking hound",true);
        Register(19,"Atverk laikrodžio langelį į rytus nuo archyvo","Open the clock east of the archive");
        Register(20,"Pasivyk šešėlį už dirbtuvių arkos","Catch the shadow beyond the workshop arch");
        Register(21,"Surink 11 šukių ir paduok nuotrauką olos sargui","Find 11 shards and offer the photo to the cave warden");
        book.quests=quests.ToArray();
        MarkShardRequirements(book);
    }

    static void MarkShardRequirements(StoryBook book)
    {
        foreach(var quest in book.quests)
            if(quest.events!=null && Array.Exists(book.shards,shard=>
                !string.IsNullOrEmpty(shard.requiredEvent) && Array.IndexOf(quest.events,shard.requiredEvent)>=0))
                quest.optional=false;
    }

    [MenuItem("TECHIN/World/Rebuild MainWorld from atlas")]
    public static void Bake()
    {
        if(EditorApplication.isPlaying || EditorSceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Save edits and leave Play mode before rebuilding.");
        if(!AssetDatabase.IsValidFolder("Assets/World/Atlas")) AssetDatabase.CreateFolder("Assets/World","Atlas");
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/StoryTrial.unity");
        foreach(var go in scene.GetRootGameObjects())
            if(!go.GetComponent<ExplorerController>() && !go.GetComponent<Camera>() && !go.GetComponent<Light>() && go.name!="Global Volume")
                Object.DestroyImmediate(go);
        var player=Object.FindAnyObjectByType<ExplorerController>();
        player.transform.position=P(0,.12f,-9);
        var story=player.GetComponent<StoryCampaign>();
        story.saveKey="TECHIN.MainWorld.v1";
        var book=Object.Instantiate(Resources.Load<StoryBook>("WaystarStory"));
        book.name="Northern Star"; book.trialMinutes=240;
        book.quests[1].lt="Įžiebk kelrodį olos gilumoje"; book.quests[1].en="Light the beacon in the cave";
        Array.Resize(ref book.quests,book.quests.Length+1);
        book.quests[book.quests.Length-1]=new StoryBook.Quest {
            lt="Nunešk sargo dovaną iki kelrodžio oloje", en="Carry the keeper’s gift to the cave beacon",
            events=new[]{"challenge-16.completed"} };
        AddFinalQuests(book);
        story.book=Asset(book,Dir+"Northern Star.asset");
        var route=player.gameObject.AddComponent<WorldRoute>();
        route.paint=snow;
        route.spruce=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Storybook/Quill spruce.prefab").transform;
        Models();
        route.boulder=AssetDatabase.LoadAssetAtPath<GameObject>(Dir+"Basalt crown.prefab").transform;
        Village(); Forest(); Lake(); Workshop(); Pass(); Summit(); Lair(); Decorate(route);
        for(int i=3;i<=15;i++) if(i!=5) route.stations[i]=GameObject.Find("Challenge "+i).transform;
        route.huts=Array.ConvertAll(Object.FindObjectsByType<WinterShelter>(FindObjectsInactive.Exclude),s=>s.transform.parent);
        route.shards=Array.FindAll(Object.FindObjectsByType<SupplyTarget>(FindObjectsInactive.Exclude),s=>s.itemId=="shard");
        if(route.shards.Length!=12) throw new Exception("Expected twelve shards");
        route.seals=new[]{GameObject.Find("Archive hatch"),GameObject.Find("Pass shutter")};
        route.keys=new[]{"dial","challenge-05.completed"};
        route.crossings=new[]{GameObject.Find("Lower lift").transform,GameObject.Find("Upper lift").transform};
        Vista(route);
        ThirdPersonAuthoring.Install(player);
        ApplyToon();
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene,Scene,true)) throw new Exception(Scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(Scene);
    }
}
