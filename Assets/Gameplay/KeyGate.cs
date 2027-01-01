using UnityEngine;
using static ChallengeTrail;

public sealed class KeyGate : TrailStop
{
    public override int Number => 5;
    readonly Transform[] pieces=new Transform[3];
    Transform gate;
    readonly Transform[] wheels=new Transform[3];
    float opening;
    public bool Locked => gate.gameObject.activeSelf && opening<=0;
    public bool HasPiece(int i) => Story.HasEvent(ids[i]) ||
        (world.Route && Story.HasEvent(WorldRoute.BellEvents[i]));
    public int Count => (HasPiece(0)?1:0)+(HasPiece(1)?1:0)+(HasPiece(2)?1:0);
    readonly string[] ids={"key.west","key.mid","key.east"};
    protected override void Build()
    {
        if(world.Route)
        {
            gate=world.Route.stations[Number];
            for(int i=0;i<3;i++)
            {
                pieces[i]=world.Route.bells[i].Find("Bell key");
                wheels[i]=world.Figure(gate.GetChild(i),"Seal escapement",Vector3.forward*.078f);
            }
            var latch=TrailAction.Attach(gate,"Atrakinti miestelį","Unlock village",Unlock);
            latch.focusOffset=new Vector3(0,1.42f,.48f);
            Sync();
            return;
        }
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
    }

    public void Unlock()
    {
        if(!Locked || Player.BlocksMovement) return;
        Enter();
        if(Count<3)
        {
            Hint($"Raktas {Count}/3 · Skambink varpais žemėlapyje (M).",$"Key {Count}/3 · Ring the bells marked on M.");
            return;
        }
        Complete();
        if(world.Route)
        {
            opening=.001f;
            gate.GetComponent<TrailAction>().enabled=false;
            world.Player.GetComponent<WinterSound>()?.TreeNote(0);
        }
        else Sync();
        Hint("Miestelis atsivėrė. Laiško ieškok raudonoje dėžutėje pietuose.",
            "The village is open. Find the red postbox to the south.");
    }

    public void BellRang()
    {
        Enter();
        Sync();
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
            bool taken=HasPiece(i);
            pieces[i].gameObject.SetActive(!taken);
            Tint(gate.GetChild(i),taken?Green:Gold);
            if(wheels[i]) Tint(wheels[i],taken?new Color(.72f,1.3f,.93f):new Color(.65f,.58f,.57f));
        }
        gate.gameObject.SetActive(world.Route ? !Story.HasEvent("challenge-05.completed") : Count<3);
    }
    public override void Restore(string json) => Sync();
    public override void Tick(float dt)
    {
        if(opening<=0) return;
        float before=opening;
        opening+=dt;
        for(int i=1;i<3;i++)
            if(before<i*.17f && opening>=i*.17f) world.Player.GetComponent<WinterSound>()?.TreeNote(i);
        for(int i=0;i<3;i++)
        {
            float turn=Mathf.SmoothStep(0,1,(opening-.17f*i)*2.28f);
            wheels[i].localRotation=Quaternion.Euler(0,0,(i==1?-1:1)*180*turn);
            wheels[i].localPosition=Vector3.forward*(.078f+.112f*Mathf.Sin(Mathf.PI*turn));
        }
        gate.localPosition=Vector3.up*(4.1f*Mathf.SmoothStep(0,1,opening/1.12f));
        if(opening<1.12f) return;
        gate.gameObject.SetActive(false);
        opening=0;
    }
}
