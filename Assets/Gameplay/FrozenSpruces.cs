using UnityEngine;
using static ChallengeTrail;

public sealed class FrozenSpruces : TrailStop
{
    public override int Number => 11;
    readonly Transform[] needles=new Transform[6];
    readonly Transform[] branches=new Transform[6];
    public float Age { get; private set; }=-1;
    bool struck;
    protected override void Build()
    {
        for(int i=0;i<6;i++)
        {
            float x=i%2==0?-3.8f:3.8f;
            float z=i/2*2-2;
            branches[i]=world.Spruce(center+new Vector3(x,0,z),.82f);
            needles[i]=Part("Ice needle",x,1,z,.82f,.12f,.13f,Color.cyan);
            needles[i].gameObject.SetActive(false);
        }
    }
    public override void Tick(float dt)
    {
        if(Age>=2) return;
        if(Age<0)
        {
            if(!Near || Mathf.Abs(Local.z)>5.5f || Mathf.Abs(Local.x)>4.1f) return;
            Enter(); Age=0; Hint("Eglės stingsta! Peršok adatas.","Frost! Jump over the needles.");
            foreach(var tree in branches) Tint(tree,Color.cyan);
        }
        float from=Age;
        Age=Mathf.Min(2,Age+dt);
        for(int i=0;i<6;i++)
        {
            float side=i%2==0?-1:1;
            var spike=needles[i];
            spike.gameObject.SetActive(Age>=.7f && Age<2);
            float x=side*(3.8f-6*(Age-.7f));
            var pos=new Vector3(x,.66f,i/2*2-2);
            spike.position=center+pos;
            if(!struck && Age>=.7f && Local.y<.8f && Mathf.Abs(Local.z-pos.z)<.43f &&
                (Local.x-x)*side>=-.5f && Local.x*side<=4.3f-6*Mathf.Max(0,from-.7f))
            {
                struck=true;
                var vitals=Player.Supplies.Winter.Vitals;
                vitals.Health=Mathf.Max(0,vitals.Health-.09f);
            }
        }
        if(Age>=2) Complete();
    }
    public override string Capture() => JsonUtility.ToJson(new State{elapsed=Age,hit=struck});
    [System.Serializable] class State { public float elapsed; public bool hit; }
    public override void Restore(string json)
    {
        var state=JsonUtility.FromJson<State>(json);
        Age=state.elapsed; struck=state.hit;
        if(Age>=0) foreach(var tree in branches) Tint(tree,Color.cyan);
    }
}
