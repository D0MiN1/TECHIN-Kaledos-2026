using UnityEngine;
using static ChallengeTrail;

public sealed class FalseStar : TrailStop
{
    public override int Number => 7;
    Transform fake,coal,note;
    protected override void Build()
    {
        fake=Part("False star",0,.86f,0,.47f,.84f,.47f,Green);
        fake.localRotation=Quaternion.Euler(35,0,45);
        coal=Part("Coal",0,.22f,0,.57f,.44f,.56f,Dark,false,PrimitiveType.Sphere);
        note=Part("Old paper",1,.24f,0,.7f,.08f,.52f,Gold);
        TrailAction.Attach(fake,"Paimti šukę","Take shard",()=>{
            Enter(); Sync(); Hint("Anglis! Šalia guli raštelis.","Coal! A note lies beside it.");
        });
        TrailAction.Attach(note,"Skaityti raštelį","Read note",()=>{
            Complete();
            Player.ReadLetter(Player.T("Prieš 50 metų, tą pačią naktį, kelrodžio meistras grąžino raktą. Žurnale jo parašas ištrintas.",
                "Fifty years ago on this night the beacon keeper returned the key. His signature was erased from the ledger."));
        });
        Sync();
    }
    void Sync()
    {
        bool found=Story.HasEvent("challenge-07.encountered");
        fake.gameObject.SetActive(!found); coal.gameObject.SetActive(found); note.gameObject.SetActive(found);
    }
    public override void Restore(string json) => Sync();
    public override void Tick(float dt) { }
}
