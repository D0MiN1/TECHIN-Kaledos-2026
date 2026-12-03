using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

public static class StoryTrialAuthoring
{
    const string Destination = "Assets/Scenes/StoryTrial.unity";
    [MenuItem("TECHIN/World/Bake story trial")]
    public static void Build()
    {
        if(EditorApplication.isPlaying || EditorSceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Save scene edits and exit Play Mode first.");
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/VillageTrail.unity");
        if(!EditorSceneManager.SaveScene(scene,Destination,true)) throw new InvalidOperationException(Destination);
        scene=EditorSceneManager.OpenScene(Destination);
        var player=Object.FindAnyObjectByType<ExplorerController>();
        var story=player.gameObject.AddComponent<StoryCampaign>();
        story.book=Resources.Load<StoryBook>("WaystarStory");
        var root=new GameObject("Courier trial stations").transform;
        var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Storybook/Waystar splinter.prefab");
        void Bind(SupplyTarget target,string id)
        {
            target.storyNode=id;
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        }
        foreach(var n in Object.FindObjectsByType<SupplyTarget>(FindObjectsInactive.Exclude))
        {
            string id = n.kind switch { SupplyKind.Letter=>"letter", SupplyKind.Fire=>"stove", SupplyKind.Resource=>"wood",
                _ when n.itemId=="shard"=>"split-stone", _=>n.itemId };
            if(n.kind==SupplyKind.Letter)
            {
                n.letterLt+=" Senasis diskas priima nakties ženklą. Laiškanešys laukia prie vakarinio kelio.";
                n.letterEn+=" The old dial takes the sign of night. The courier waits by the western trail.";
            }
            Bind(n,id);
        }
        void Shard(string id,float x,float z)
        {
            var go=(GameObject)PrefabUtility.InstantiatePrefab(source,root);
            go.name=id; go.transform.position=new Vector3(x,0,z);
            Bind(go.GetComponent<SupplyTarget>(),id);
        }
        Shard("hoarfrost",-2,-7); Shard("gate",3,-7); Shard("blue-ice",-5,-4);
        Shard("fox-track",-9,3); Shard("deep-snow",.8f,-1); Shard("postmark",-5,6);
        Shard("ember",1,7); Shard("north",-5,8); Shard("moon",5,6);
        Shard("old-dial",8,5); Shard("hearth",2.5f,5);

        SupplyTarget Station(string id,SupplyKind kind,PrimitiveType shape,string material,Vector3 position,Vector3 size)
        {
            var go=GameObject.CreatePrimitive(shape); go.name=id; go.transform.SetParent(root);
            go.transform.position=position; go.transform.localScale=size;
            go.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Storybook/"+material+".mat");
            var target=go.AddComponent<SupplyTarget>(); target.storyNode=id; target.kind=kind;
            return target;
        }
        var courier=Station("courier",SupplyKind.Witness,PrimitiveType.Capsule,"Madder lacquer",new Vector3(-6,1,-1),new Vector3(.65f,1,.65f));
        courier.letterLt="„Prieš penkiasdešimt metų nešiau tokį patį antspauduotą laišką“, – sako laiškanešys. „Senelis prašė apie tą naktį nekalbėti.“";
        courier.letterEn="“Fifty years ago I carried a letter with that same seal,” says the courier. “Santa asked me to keep quiet about that night.”";
        var archive=Station("archive",SupplyKind.Letter,PrimitiveType.Cube,"Honey larch",new Vector3(9,.45f,-3),new Vector3(.9f,.9f,.55f));
        archive.letterLt="Dirbtuvių žurnalas. Ties įrašu prieš 50 metų liko tik apvalus įspaudas. Parašo nėra.";
        archive.letterEn="Workshop ledger. Beside an entry from fifty years ago there is a round impression. No signature.";
        Station("dial",SupplyKind.Mechanism,PrimitiveType.Cylinder,"Glacier ink",new Vector3(3,.5f,3.8f),new Vector3(.8f,.5f,.8f));
        Station("sun-dial",SupplyKind.Mechanism,PrimitiveType.Cylinder,"Old gold",new Vector3(5,.5f,3.8f),new Vector3(.8f,.5f,.8f));
        Station("beacon",SupplyKind.Beacon,PrimitiveType.Cylinder,"Amber lamplight",new Vector3(2,.8f,-6),new Vector3(.7f,.8f,.7f));
        Station("wait",SupplyKind.Wait,PrimitiveType.Cylinder,"Ink bark",new Vector3(-1,.5f,8.7f),new Vector3(.7f,.5f,.7f));
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException(Destination);
    }
}
