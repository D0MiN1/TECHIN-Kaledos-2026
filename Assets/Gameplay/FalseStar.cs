using UnityEngine;
using static ChallengeTrail;

public sealed class FalseStar : TrailStop
{
    public override int Number => 7;
    Transform fake,coal,note,leaf;
    float reveal;
    readonly Transform[] cinders=new Transform[5];
    readonly Vector3[] landings=new Vector3[5];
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
            cinders[i]=lump;
            landings[i]=lump.localPosition;
            lump.localScale=new Vector3(.25f,.2f,.21f);
            lump.localRotation=Quaternion.Euler(i*4,i*51,11);
        }
        note=world.Group("Archive letter",center+new Vector3(.87f,.055f,0));
        leaf=world.Figure(note,"Old parchment");
        world.Figure(leaf,"Archive quill",new Vector3(-.14f,.011f,-.2f));
        note.name="Old paper";
        note.localRotation=Quaternion.Euler(0,-16,0);
        var take=TrailAction.Attach(fake,"Paimti šukę","Take shard",()=>{
            Enter(); Sync(); reveal=.74f; Unfold(0); Hint("Anglis! Šalia guli raštelis.","Coal! A note lies beside it.");
        });
        take.focusOffset=Vector3.up*.73f;
        TrailAction.Attach(note,"Skaityti raštelį","Read note",()=>{
            Complete();
            Player.ReadLetter(Player.T("Prieš 50 metų Kūčių vakarą vietoj dovanos berniukui išsiuntė anglį. Prie jo vardo sąraše liko anglies dėmė. Paraštėje nupieštas laikrodis į rytus nuo archyvo. Pažvelk į jo langelį.",
                "On Christmas Eve fifty years ago, a boy was sent coal instead of a present. A black smudge still marks his name on the list. A sketch in the margin shows the clock east of the archive. Look behind its little door."));
        });
        Sync();
    }
    void Sync()
    {
        bool found=Story.HasEvent("challenge-07.encountered");
        fake.gameObject.SetActive(!found); coal.gameObject.SetActive(found); note.gameObject.SetActive(found);
    }
    public override void Restore(string json) => Sync();
    // Animate the visual only, so the note stays readable throughout the fall.
    void Unfold(float u)
    {
        float unroll=Mathf.SmoothStep(0,1,u);
        leaf.localPosition=Vector3.Lerp(new Vector3(-.82f,.62f,.22f),Vector3.zero,unroll)+
            Vector3.up*(1.9f*u*(1-u));
        leaf.localRotation=Quaternion.Euler(47*Mathf.Sin(2*Mathf.PI*u),130*(1-unroll),-37*(1-unroll));
        float drop=Mathf.Clamp01(u*1.6f);
        for(int i=0;i<cinders.Length;i++)
        {
            cinders[i].localPosition=Vector3.Lerp(Vector3.up*.62f,landings[i],drop)+
                Vector3.up*(drop*(1-drop)*(1+i*.25f));
            cinders[i].localRotation=Quaternion.Euler(i*4+drop*360,i*51,11);
        }
    }
    public override void Tick(float dt)
    {
        if(reveal<=0) return;
        reveal=Mathf.Max(0,reveal-dt);
        Unfold(1-reveal/.74f);
    }
}
