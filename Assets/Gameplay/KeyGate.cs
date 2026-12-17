using UnityEngine;
using static ChallengeTrail;

public sealed class KeyGate : TrailStop
{
    public override int Number => 5;
    readonly Transform[] pieces=new Transform[3];
    Transform gate;
    public bool Locked => gate.gameObject.activeSelf;
    readonly string[] ids={"key.west","key.mid","key.east"};
    protected override void Build()
    {
        gate=Part("Three seals",0,1.6f,4,10,3.2f,.45f,Slate,true);
        for(int i=0;i<3;i++)
        {
            int index=i;
            var seal=Part("Seal",(i-1)*2,1.48f,3.75f,.8f,.8f,.12f,Gold);
            seal.localRotation=Quaternion.Euler(0,0,45);
            seal.SetParent(gate,true);
            var piece=pieces[i]=Part("Key tooth",(i-1)*3,.55f,i==1?1:-2,.32f,.92f,.27f,Gold);
            var bow=Part("Key bow",(i-1)*3,.97f,i==1?1:-2,.55f,.55f,.31f,Gold,false,PrimitiveType.Sphere);
            bow.SetParent(piece,true);
            Part("Key ward",(i-1)*3+.2f,.25f,i==1?1:-2,.4f,.17f,.27f,Gold).SetParent(piece,true);
            piece.localRotation=Quaternion.Euler(0,0,35);
            TrailAction.Attach(piece,"Paimti rakto dalį","Take key piece",()=>Take(index));
        }
        if(world.Route)
        {
            foreach(int s in new[]{-1,1})
            {
                var panel=Object.Instantiate(world.Route.shutter,center+new Vector3(s*2.5f,0,4),Quaternion.identity);
                panel.SetParent(gate,true);
            }
            for(int i=0;i<3;i++) gate.GetChild(i).localPosition+=Vector3.back*.72f;
        }
    }
    void Take(int index)
    {
        Enter(); Story.Record(ids[index]); Sync();
        int count=System.Array.FindAll(ids,Story.HasEvent).Length;
        Hint($"Rakto dalys · {count}/3",$"Key pieces · {count}/3");
        if(!Locked) Complete();
    }
    void Sync()
    {
        for(int i=0;i<3;i++)
        {
            bool taken=Story.HasEvent(ids[i]);
            pieces[i].gameObject.SetActive(!taken);
            Tint(gate.GetChild(i),taken?Green:Gold);
        }
        gate.gameObject.SetActive(!System.Array.TrueForAll(ids,Story.HasEvent));
    }
    public override void Restore(string json) => Sync();
    public override void Tick(float dt) { }
}
