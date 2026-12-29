using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static StorybookMesh;
using static UnityEngine.Mathf;

internal static partial class Atlas
{
    const string FishingLt="Nuo pietinio arba šiaurinio kranto sek žaliais pėdsakais iki salos. Vakaruose varpą saugo pingvinai. Pasilik taškų dovanai.";
    const string FishingEn="Follow the green tracks from either the north or south shore to the island. Penguins guard the west bell. Save points for a gift.";
    const float Landing=.43f;

    [MenuItem("TECHIN/World/Shape Mirror Lake")]
    static void RefreshIslet()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
            throw new System.InvalidOperationException("Save edits and exit Play mode first.");
        using(var scope=new PrefabUtility.EditPrefabContentsScope(Dir+"03 Mirror Lake.prefab"))
            ShapeIslet(scope.prefabContentsRoot.transform);
        AssetDatabase.SaveAssets();
    }

    static void ShapeIslet(Transform lake)
    {
        const string label="Starling Isle";
        var center=lake.Find("Challenge 6").localPosition;
        lake.Find("Thin ice").localScale=P(FrostTracks.FordWidth/5.7f,1,FrostTracks.FordLength/5.45f);
        lake.Find("blue-ice").localPosition=center+Vector3.up*Landing;
        var board=lake.Find("fishing").GetComponent<SupplyTarget>();
        board.letterLt=FishingLt;
        board.letterEn=FishingEn;

        var old=lake.Find(label);
        if(old) Object.DestroyImmediate(old.gameObject);
        var island=new GameObject(label).transform;
        island.SetParent(lake,false);
        island.localPosition=center;
        var b=new StorybookMesh();
        var powder=Cel("Snow");
        var slate=Cel("Rock");
        var brass=Cel("Metal");

        // Match the ice boundary at both landings. Keep a flat crown for the existing reward.
        Vector3[] Shore(float r,float y)
        {
            var edge=Ring(P(0,y,0),r*FrostTracks.IslandWidth,r*FrostTracks.IslandLength,32);
            for(int i=0;i<edge.Length;i++)
                edge[i].y+=.038f*Cos(i*1.35f)*Abs(edge[i].x)/FrostTracks.IslandWidth;
            return edge;
        }
        b.Shell(powder,new[]{
            (Shore(1.02f,-.05f),Hex("81accd")),
            (Shore(.963f,.092f),Hex("b6d9fc")),
            (Shore(.79f,.286f),Hex("e4f2ff")),
            (Shore(.62f,.397f),White),
            (Ring(P(0,Landing,0),1.24f,1.18f,32),White)},top:P(0,Landing,0));
        void Tor(float x,float z,float r,float h)
        {
            Vector3[] Layer(float y,float scale)
            {
                var rim=Ring(P(x+.1f*y,y*h,z),r*scale,r*scale*.86f,9,x);
                for(int j=0;j<rim.Length;j++)
                    rim[j].y+=.084f*r*Sin(j*2.4f+x);
                return rim;
            }
            var lip=Layer(.85f,.82f);
            b.Shell(slate,new[]{(Layer(-.16f,1.06f),Hex("6174a3")),
                (Layer(.47f,.97f),Hex("a6abde")),(lip,White)});
            b.Shell(powder,new[]{(lip,Hex("96c4e7")),(Layer(.93f,.87f),White),
                (Layer(1,.55f),White)},top:P(x,h*1.05f,z));
        }
        Tor(-2.16f,.32f,.92f,.86f);
        Tor(-2.53f,-.58f,.52f,.42f);
        Tor(-1.72f,-.59f,.42f,.52f);
        Tor(2.18f,-.04f,.78f,.59f);
        Tor(2.75f,.36f,.42f,.4f);
        Tor(1.76f,.72f,.42f,.48f);

        // A compass rose remains in the snow when the star has been recovered.
        Vector3 Point(float a,float r)=>P(Cos(a)*r,Landing+.008f,Sin(a)*r);
        for(int i=0;i<8;i++)
        {
            float a=PI*i/4;
            var inner=Point(a,.19f);
            var tip=Point(a,i%2==0?1.06f:.72f);
            b.Face(brass,Vector3.up,White,inner,Point(a-.22f,.415f),tip);
            b.Face(brass,Vector3.up,Hex("eb985a"),inner,Point(a+.22f,.415f),tip);
        }
        Surface(island,b,label);
        island.gameObject.AddComponent<MeshCollider>().sharedMesh=island.GetComponent<MeshFilter>().sharedMesh;

        void Accent(string path,string name,Vector3 p,float scale,float yaw)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var t=((GameObject)PrefabUtility.InstantiatePrefab(prefab,island)).transform;
            t.name=name;
            t.localPosition=p;
            t.localScale=Vector3.one*scale;
            t.localRotation=Quaternion.Euler(0,yaw,0);
        }
        Accent("Assets/Storybook/Quill spruce.prefab","Island pine",P(-2.16f,.79f,.32f),.68f,26);
        Accent(Dir+"Rime quartz.prefab","Glacial vein",P(2.18f,.515f,-.04f),.69f,-31);
    }
}
