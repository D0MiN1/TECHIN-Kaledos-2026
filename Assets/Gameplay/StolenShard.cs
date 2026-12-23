using UnityEngine;
using static ChallengeTrail;

public sealed class StolenShard : TrailStop
{
    public const string Id="postmark";
    public override int Number=>20;
    protected override Vector3 Location=>new(29,0,86);
    public bool Chasing=>Story.HasEvent("challenge-20.encountered") && !Story.HasEvent("challenge-20.completed");
    public Transform Runner {get; private set;}
    Transform veil,elf,prize;
    TrailAction catchUp;
    SupplyTarget shard;
    float elapsed;
    readonly Transform[] sparks=new Transform[10];
    static readonly Vector3[] Route={new(29,0,86),new(28.6f,0,89.5f),new(25.1f,0,91.7f),new(24.4f,0,96.2f)};

    protected override void Build()
    {
        shard=System.Array.Find(world.Route.shards,n=>n.storyNode==Id);
        Runner=world.Group("Fleeing witness",center);
        catchUp=TrailAction.Attach(Runner,"Pasivyti šešėlį","Catch the shadow",Catch);
        catchUp.focusOffset=Vector3.up;
        veil=world.Group("Veil",Vector3.zero,Runner);
        elf=world.Group("Witness",Vector3.zero,Runner);
        void Shape(Transform root,string name,float x,float y,float z,float w,float h,float d,Color tint)=>
            world.Detail(root,name,new Vector3(x,y,z),new Vector3(w,h,d),tint);
        Shape(veil,"Cloak",0,.66f,0,.722f,1.254f,.582f,Dark);
        Shape(veil,"Hood",0,1.286f,0,.682f,.692f,.65f,Dark);
        Shape(elf,"Coat",0,.679f,0,.59f,.864f,.45f,new Color(.054f,.37f,.34f));
        Shape(elf,"Face",0,1.206f,0,.578f,.569f,.537f,new Color(1,.674f,.437f));
        Shape(elf,"Beanie",0,1.457f,-.062f,.666f,.34f,.661f,Red);
        Shape(elf,"Trim",0,1.372f,-.03f,.658f,.137f,.626f,Snow);
        Shape(elf,"Tassel",0,1.58f,-.292f,.19f,.203f,.19f,Snow);
        Shape(elf,"Scarf",0,.971f,0,.642f,.18f,.542f,Red);
        for(int s=-1;s<=1;s+=2)
        {
            Shape(veil,"Glint",s*.129f,1.31f,-.3f,.079f,.052f,.05f,Gold);
            Shape(elf,"Eye",s*.116f,1.211f,.239f,.054f,.084f,.045f,Dark);
            Shape(elf,"Boot",s*.137f,.191f,0,.212f,.392f,.319f,Dark);
            Shape(elf,"Mittens",s*.267f,.655f,.114f,.172f,.391f,.195f,Red);
            world.Detail(elf,"Ear",new Vector3(s*.317f,1.236f,0),new Vector3(.105f,.256f,.1f),
                new Color(1,.62f,.42f)).localRotation=Quaternion.Euler(0,0,-s*57);
        }
        prize=world.Group("Borrowed light",new Vector3(.434f,1.024f,0),Runner);
        var mesh=prize.gameObject.AddComponent<MeshFilter>();
        mesh.sharedMesh=shard.GetComponent<MeshFilter>().sharedMesh;
        prize.gameObject.AddComponent<MeshRenderer>().sharedMaterials=shard.GetComponent<MeshRenderer>().sharedMaterials;
        prize.localScale=Vector3.one*.64f;
        for(int i=0;i<sparks.Length;i++)
        {
            float phase=(i+.5f)*3/sparks.Length;
            int k=(int)phase;
            var at=Vector3.Lerp(Route[k],Route[k+1],phase-k);
            sparks[i]=world.Box("Stardust",at,Vector3.one*.092f,Gold);
            sparks[i].gameObject.SetActive(false);
        }
        Runner.gameObject.SetActive(false);
    }

    public bool Intercept()
    {
        if(Story.HasEvent("challenge-20.completed")) return false;
        if(!Chasing)
        {
            Enter();
            Pose();
            Hint("Šešėlis pagriebė šukę! Sek kibirkštimis į šiaurę.","A shadow took the shard! Follow the sparks north.");
        }
        return true;
    }

    void Pose()
    {
        bool revealed=Story.HasEvent("challenge-20.completed");
        Runner.gameObject.SetActive(revealed || Chasing);
        veil.gameObject.SetActive(!revealed);
        elf.gameObject.SetActive(revealed);
        prize.gameObject.SetActive(!revealed);
        catchUp.enabled=!revealed && elapsed>=.55f;
        float phase=Mathf.Min(elapsed/1.26f,3);
        for(int j=0;j<sparks.Length;j++)
        {
            var spark=sparks[j];
            bool visible=Chasing && phase>(j+.5f)*3/sparks.Length;
            if(spark.gameObject.activeSelf!=visible) spark.gameObject.SetActive(visible);
            if(!visible) continue;
            var p=spark.position;
            p.y=.29f+.12f*Mathf.Sin(Time.time*3-j*.9f);
            spark.position=p;
            spark.rotation=Quaternion.Euler(45,Time.time*87+j*21,45);
        }
        int i=Mathf.Min(2,(int)phase);
        Runner.position=Vector3.Lerp(Route[i],Route[i+1],phase-i)+Vector3.up*(.08f+.075f*Mathf.Sin(13*elapsed));
        Runner.forward=revealed?Vector3.back:Route[i+1]-Route[i];
        prize.localRotation=Quaternion.Euler(0,elapsed*132,0);
    }

    void Catch()
    {
        if(!Chasing || elapsed<.55f) return;
        Complete();
        Pose();
        if(!Story.Collect(Id))
        {
            // With a full pack the original pickup stays available after the reveal.
            world.Route.RevealRewards();
            if(Story.State!=JourneyState.Playing) return;
        }
        Player.ReadLetter(Player.T("Šešėlis nusimeta apsiaustą. Tai elfas. Jis ištiesia šukę ir sušnabžda: „Kalėdų Senelis liepė jos neatiduoti.“",
            "The cloak slips off. An elf holds out the shard and whispers, “Santa told me not to give it back.”"));
    }
    public override void Tick(float dt)
    {
        if(!Chasing || Player.BlocksMovement) return;
        elapsed=Mathf.Min(3.78f,elapsed+dt);
        Pose();
    }
    public override string Capture()=>elapsed.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
    public override void Restore(string json)
    {
        if(float.TryParse(json,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out float age)
            && float.IsFinite(age)) elapsed=Mathf.Clamp(age,0,3.78f);
        Pose();
    }
}
