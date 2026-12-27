using UnityEngine;
using static ChallengeTrail;

public sealed class FalseStar : TrailStop
{
    public override int Number => 7;
    Transform fake,coal,note;
    protected override void Build()
    {
        fake=world.Group("False star",center);
        if(world.Route)
        {
            // Borrow only the real shard's art, never its pickup or persistent ID.
            var source=world.Route.shards[0];
            fake.gameObject.AddComponent<MeshFilter>().sharedMesh=source.GetComponent<MeshFilter>().sharedMesh;
            fake.gameObject.AddComponent<MeshRenderer>().sharedMaterials=source.GetComponent<MeshRenderer>().sharedMaterials;
            fake.localScale=source.transform.localScale;
        }
        else world.Detail(fake,"Sliver",Vector3.up*.71f,new Vector3(.3f,.68f,.3f),Green,PrimitiveType.Cube)
            .localRotation=Quaternion.Euler(35,0,45);
        coal=world.Group("Coal",center);
        for(int i=0;i<5;i++)
        {
            var lump=world.Figure(coal,"Cold cinder",new Vector3(Mathf.Sin(i*2.4f)*.136f,.12f,Mathf.Cos(i*2.4f)*.11f));
            lump.localScale=new Vector3(.25f,.2f,.21f);
            lump.localRotation=Quaternion.Euler(i*4,i*51,11);
        }
        note=world.Figure(null,"Old parchment",center+new Vector3(.87f,.055f,0));
        note.name="Old paper";
        note.localRotation=Quaternion.Euler(0,-16,0);
        var take=TrailAction.Attach(fake,"Paimti šukę","Take shard",()=>{
            Enter(); Sync(); Hint("Anglis! Šalia guli raštelis.","Coal! A note lies beside it.");
        });
        take.focusOffset=Vector3.up*.73f;
        TrailAction.Attach(note,"Skaityti raštelį","Read note",()=>{
            Complete();
            Player.ReadLetter(Player.T("Prieš 50 metų, tą pačią naktį, kelrodžio meistras grąžino raktą. Žurnale jo parašas ištrintas. Paraštėje liko piešinys – į rytus nuo archyvo stovintis laikrodis. Jo langelyje matyti du siluetai.",
                "Fifty years ago on this night the beacon keeper returned the key. His signature was erased from the ledger. A sketch in the margin shows the clock east of the archive. Two silhouettes fill its little window."));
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
