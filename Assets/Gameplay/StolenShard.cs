using UnityEngine;
using static ChallengeTrail;

public sealed class StolenShard : TrailStop
{
    public const string Id="postmark";
    public override int Number=>20;
    protected override Vector3 Location=>new(29,0,86);
    public bool Chasing=>Story.HasEvent("challenge-20.encountered") && !Story.HasEvent("challenge-20.completed");
    public Transform Runner {get; private set;}
    Transform veil,elf,prize,left,right;
    readonly Transform[] ribbons=new Transform[2];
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
        veil=world.Figure(Runner,"Veil");
        for(int i=0;i<ribbons.Length;i++)
            ribbons[i]=world.Figure(veil,"Twilight ribbon",new Vector3((2*i-1)*.177f,1.086f,-.314f));
        world.Figure(veil,"Shadow gauntlet");
        elf=world.Figure(Runner,"Witness");
        left=world.Figure(Runner,"Riding boot",new Vector3(-.14f,.443f,0));
        right=world.Figure(Runner,"Riding boot",new Vector3(.14f,.443f,0));
        prize=world.Group("Borrowed light",new Vector3(.434f,.84f,.28f),veil);
        var mesh=prize.gameObject.AddComponent<MeshFilter>();
        mesh.sharedMesh=shard.GetComponent<MeshFilter>().sharedMesh;
        prize.gameObject.AddComponent<MeshRenderer>().sharedMaterials=shard.GetComponent<MeshRenderer>().sharedMaterials;
        prize.localScale=Vector3.one*.64f;
        for(int i=0;i<sparks.Length;i++)
        {
            float phase=(i+.5f)*3/sparks.Length;
            int k=(int)phase;
            var at=Vector3.Lerp(Route[k],Route[k+1],phase-k);
            sparks[i]=world.Figure(null,"Star spark",at);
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
        float stride=revealed || phase>=3?0:Mathf.Sin(13*elapsed);
        left.localRotation=Quaternion.Euler(45*stride,0,0);
        right.localRotation=Quaternion.Euler(-45*stride,0,0);
        veil.localRotation=Quaternion.Euler(8+3*stride,0,5*stride);
        for(int j=0;j<ribbons.Length;j++)
        {
            float flutter=Mathf.Sin(elapsed*17+j*1.6f);
            ribbons[j].localRotation=Quaternion.Euler(phase<3?48+16*flutter:23,0,(2*j-1)*17+8*stride);
        }
        prize.localPosition=new Vector3(.434f,.84f+.03f*stride,.28f);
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
        float before=elapsed;
        elapsed=Mathf.Min(3.78f,elapsed+dt);
        if(Mathf.FloorToInt(before*4.15f)!=Mathf.FloorToInt(elapsed*4.15f) && GameOptions.Current.toonAccents)
            Player.Supplies.Winter.BlowPowder(Runner.position);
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
