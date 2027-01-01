using UnityEngine;
using static ChallengeTrail;

public sealed class EmeraldMist : TrailStop
{
    public override int Number => 9;
    const float RadiusSquared=4.6f;
    static readonly float Radius=Mathf.Sqrt(RadiusSquared);
    Material vapor;
    Texture3D grain;
    Transform plume;
    internal Vector3 FogBase=>center+Drift;
    const float Edge=2.4f;
    readonly Transform[] motes=new Transform[9];
    float lane;
    public const float OuterBend=8.67f;
    public float LitSide=>shining?lane:0;
    internal int LightCount=>shining?motes.Length:0;
    internal Vector3 LightPoint(int index)=>motes[index].position;
    const float BankLimit=10;
    bool shining;
    float clock;
    bool crossing;
    Vector3 previous;

    [System.Serializable] class Passage
    {
        public float clock,lane;
        public bool crossing;
        public Vector3 previous;
    }

    public override string Capture()=>JsonUtility.ToJson(new Passage{
        clock=clock,lane=lane,crossing=crossing,previous=previous
    });

    public override void Restore(string json)
    {
        if(string.IsNullOrEmpty(json)) return;
        var saved=JsonUtility.FromJson<Passage>(json);
        if(saved==null || !float.IsFinite(saved.clock)) return;
        clock=saved.clock;
        lane=saved.lane is 1 or -1?saved.lane:0;
        crossing=saved.crossing;
        previous=saved.previous;
        Pose();
    }
    // The moving core and visible clouds share the same centre.
    Vector3 Drift=>world.Route ? Vector3.right*(3.25f*Mathf.Sin(clock*1.12f)) : Vector3.zero;
    protected override void Build()
    {
        // A shared, repeating 32 KiB density field for the passage and the final volley.
        // Generate once without disturbing the encounter RNG.
        const int size=32;
        var pixels=new byte[size*size*size];
        new System.Random(934).NextBytes(pixels);
        grain=new Texture3D(size,size,size,TextureFormat.R8,false)
        {
            name="Mist turbulence",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear
        };
        grain.SetPixelData(pixels,0);
        grain.Apply(false,true);
        vapor=new Material(Resources.Load<Shader>("EmeraldVapor"));
        vapor.SetTexture("_Grain",grain);
        plume=Cloud(Radius);
        if(world.Route)
            for(int i=0;i<motes.Length;i++)
            {
                motes[i]=world.Group("Lamplight on ice",center);
                motes[i].gameObject.SetActive(false);
            }
        Pose();
    }
    internal Transform Cloud(float radius)
    {
        // Use the unit bevel as a ray volume. The shader maps its middle
        // 1 / 1.14 to the collision disc, leaving an apron for the feather.
        var volume=world.Figure(null,"TrailSculptures",center);
        volume.name="Emerald vapor";
        volume.localScale=new Vector3(2.28f,1.19f,2.28f)*radius;
        var renderer=volume.GetComponent<Renderer>();
        renderer.sharedMaterial=vapor;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        return volume;
    }
    public override void Dispose()
    {
        if(vapor) Object.Destroy(vapor);
        if(grain) Object.Destroy(grain);
    }
    void Pose()=>plume.position=FogBase+Vector3.up*(plume.localScale.y*.5f);
    void LanternPath(Vector3 p)
    {
        if(!world.Route) return;
        bool lit=world.Bats.Charge>0 && Mathf.Abs(p.z)<=7 && Mathf.Abs(p.x)<=BankLimit && Mathf.Abs(p.y)<3;
        if(lit!=shining)
        {
            shining=lit;
            foreach(var m in motes) m.gameObject.SetActive(lit);
        }
        if(!lit) return;
        // Hold one bank throughout the crossing. Even at full drift the cloud
        // cannot reach the outside of the bend.
        if(lane==0) lane=Mathf.Sin((clock+1.3f)*1.12f)>0?-1:1;
        for(int i=0;i<motes.Length;i++)
        {
            float t=i/8f;
            float x=lane*Mathf.Lerp(1,OuterBend,Mathf.Clamp01(t*2));
            motes[i].position=center+new Vector3(x,.26f+.087f*Mathf.Sin(6*clock-i),-5+t*7.55f);
        }
    }
    public override void Tick(float dt)
    {
        if(Player.BlocksMovement) return;
        var p=Local;
        LanternPath(p);
        // Both marked cave paths bend outside the original 5.5 m interaction area.
        if(Mathf.Abs(p.z)>7 || Mathf.Abs(p.x)>(world.Route?BankLimit:5.5f) || Mathf.Abs(p.y)>3)
        {
            crossing=false;
            lane=0;
            return;
        }
        clock+=dt; Pose();
        var offset=p-Drift;
        if(offset.x*offset.x+offset.z*offset.z<=RadiusSquared)
        {
            crossing=false;
            Enter();
            world.Move(world.StartPoint);
            Hint("Rūkas grąžino į pradžią. Palauk, kol praslinks.","Back at the start. Wait for the fog to pass.");
            return;
        }
        if(Story.HasEvent("challenge-09.completed")) return;
        if(crossing && (p-previous).sqrMagnitude>9) crossing=false;
        if(!crossing && p.z<=-Edge)
        {
            Enter();
            crossing=true;
        }
        if(crossing && p.z>=Edge)
        {
            crossing=false;
            Complete();
            Hint("Žalias rūkas liko už nugaros.","You made it past the green mist.");
        }
        previous=p;
    }
}
