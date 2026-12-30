using UnityEngine;
using UnityEditor;
using System.Linq;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class Atlas
{
    internal static void HangKey(Transform key)
    {
        key.localPosition=P(.746f,1.752f,-.235f);
        key.localRotation=Quaternion.Euler(0,0,-7.5f);
        key.localScale=Vector3.one*.67f;
    }

    internal static StorybookMesh Rampart()
    {
        var wall=new StorybookMesh();
        var stone=Cel("Rock"); var snowCap=Cel("Snow"); var frame=Cel("Bark");
        var trim=Cel("Metal"); var paint=Cel("Crimson"); var amber=Cel("Amber");

        foreach(int s in new[]{-1,1})
        {
            for(int j=0;j<55;j++)
            {
                float x=(3+j)*s;
                float h=3.38f+.21f*Cos(j*17)+.25f*Cos(.58f*j);
                wall.Box(stone,P(x,h/2,0),P(1.002f,h,.74f));
                wall.Box(snowCap,P(x,h+.085f,0),P(1.02f,.19f,.99f));
                if(j%4!=0) continue;
                wall.Box(frame,P(x,1.9f,0),P(.55f,3.8f,1.01f));
                wall.Box(trim,P(x,3.58f,0),P(.6f,.11f,1.05f));
                wall.Box(snowCap,P(x,3.9f,0),P(.71f,.21f,1.1f));
                wall.Box(trim,P(x,.32f,0),P(.565f,.065f,1.04f));
            }

            // Inset courses of slate, staggered between the timber posts. Leave the gate opening clear.
            for(int bay=0;bay<14;bay++)
            {
                float span=bay==13?2.45f:4;
                float left=3+bay*4;
                Vector3 Point(float u,float v,float z)=>P(s*(left+u),v,z);
                foreach(int face in new[]{-1,1})
                {
                    Vector3 normal=Vector3.forward*face;
                    float z=.38f*face;
                    for(int row=0;row<5;row++)
                    {
                        float bottom=.062f+row*.53f, top=bottom+.514f;
                        float next=.20f;
                        for(int i=0;next<span-.04f;i++)
                        {
                            float u=next;
                            next=Min(span-.02f,next+(i==0 && row%2==0?.58f:1.26f)+.174f*Sin(7*bay+row*2+i*11));
                            float r=next-.016f;
                            float light=.95f+.046f*Cos(i*7+row*2+bay*2.7f);
                            var slate=new Color(1.32f,1.53f,1.17f)*light;
                            wall.Face(stone,normal,White,Point(u,bottom,z),Point(r,bottom,z),
                                Point(r,top,z),Point(u,top,z));
                            wall.PaintLast(slate*.82f,slate*.85f,slate,slate*.98f);
                        }
                    }
                    // Snow gathers against the base, and on the upper timber lintel.
                    wall.Box(frame,Point(span*.5f,2.77f,.401f*face),P(span,.22f,.13f));
                    wall.Box(snowCap,Point(span*.5f,2.906f,.437f*face),P(span,.069f,.16f));
                    for(int i=0;i<5;i++)
                    {
                        Vector3 Bank(int k,bool foot)
                        {
                            float offset=Sin((k+bay*5)*1.72f);
                            return Point(k*span/5,foot?-.019f:.203f+.105f*offset,
                                face*(foot?.83f+.16f*offset:.372f));
                        }
                        wall.Face(snowCap,normal+Vector3.up,White,Bank(i,true),Bank(i+1,true),Bank(i+1,false),Bank(i,false));
                        var blue=new Color(.805f,.858f,.96f);
                        wall.PaintLast(White,White,blue,blue);
                    }
                }
            }

            float post=2.88f*s;
            wall.Box(paint,P(post,2.24f,0),P(.8f,4.48f,1.1f));
            wall.Box(frame,P(post,.38f,0),P(.92f,.76f,1.2f));
            wall.Box(trim,P(post,.77f,0),P(.95f,.11f,1.23f));
            wall.Beam(frame,P(post,4.25f,0),P(0,5.51f,0),.48f,.42f,8);
            wall.Beam(snowCap,P(post,4.59f,0),P(0,5.85f,0),.39f,.35f,8);
            wall.Box(amber,P(post,2.52f,.58f),P(.4f,.78f,.28f));
        }
        wall.Box(frame,P(0,4.01f,0),P(5.45f,.42f,.69f));
        for(int j=0;j<8;j++)
        {
            var a=j*PI/4;
            wall.Beam(j%2==0?amber:trim,P(0,4.74f,.46f),P(Sin(a)*.73f,4.74f+Cos(a)*.73f,.46f),.15f,.01f,4);
        }
        return wall;
    }

    internal static void InstallGate(WorldRoute route)
    {
        var story=route.GetComponent<StoryCampaign>();
        story.saveKey="TECHIN.MainWorld.v1";
        var book=story.book;
        foreach(var shard in book.shards)
        {
            shard.requiredEvent=shard.id switch {
                "split-stone"=>"echo.wood", "hoarfrost"=>"echo.lake", "postmark"=>"echo.brass",
                "gate"=>"letter", "ember"=>"stove", "blue-ice"=>"challenge-06.completed",
                "fox-track"=>"challenge-15.completed", "deep-snow"=>"challenge-19.completed",
                "north"=>"challenge-12.completed", "hearth"=>"challenge-10.completed",
                "moon"=>"archive", "old-dial"=>"dial", _=>throw new System.ArgumentException(shard.id)
            };
        }
        // Keep the old internal ID so existing collections survive the new reward condition.
        var clockShard=book.Find("deep-snow");
        clockShard.lt="Laikrodžio šukė";
        clockShard.en="Clockwork shard";
        book.quests.Single(q=>q.events.Contains("challenge-08.completed")).optional=true;
        MarkShardRequirements(book);
        var quest=book.quests.Single(q=>q.events.Contains("challenge-05.completed"));
        quest.lt="Surink tris rakto dalis prie varpų ir atrakink miestelį";
        quest.en="Collect three bell keys and unlock the village";
        quest.optional=false;
        EditorUtility.SetDirty(book);
        route.transform.SetPositionAndRotation(P(-15.3f,.12f,23.2f),Quaternion.identity);
        Camera.main.GetComponent<ThirdPersonCamera>().yaw=0;
        foreach(var shard in route.shards)
        {
            shard.gameObject.SetActive(false);
            PrefabUtility.RecordPrefabInstancePropertyModifications(shard.gameObject);
        }
        var sign=GameObject.Find("hunter").GetComponent<SupplyTarget>();
        sign.transform.position=P(-17.9f,0,26.8f);
        sign.letterLt="Grinčas užrakino miestelį. Priešais stovyklą skamba pirmas varpas. Kitų ieškok už ežero salos ir už dirbtuvių. Su trimis dalimis grįžk prie vartų į pietryčius nuo stovyklos.";
        sign.letterEn="The village is sealed. Ring the bell ahead, then find two more beyond the lake island and behind the workshop. Bring all three pieces to the gate southeast of camp.";
        PrefabUtility.RecordPrefabInstancePropertyModifications(sign.transform);
        PrefabUtility.RecordPrefabInstancePropertyModifications(sign);
        var entrance=new GameObject("North village gate").transform;
        entrance.position=P(1,0,18);
        var door=new GameObject("Three seals").transform;
        door.SetParent(entrance,false);
        route.stations[5]=door;
        Solid(door,P(0,2,0),P(5,4,.55f));
        var plank=Cel("Wood"); var frame=Cel("Bark"); var trim=Cel("Metal"); var light=Cel("Amber");
        void Paint(Transform t,StorybookMesh model,string id)
        {
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=Asset(model.Bake(id),ToonDir+id+".asset");
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=model.materials.ToArray();
        }
        var doors=new StorybookMesh();
        foreach(int s in new[]{-1,1})
        {
            Solid(entrance,P(s*30,2.4f,0),P(55,4.8f,.74f));
            for(int j=0;j<8;j++)
                doors.Box(plank,P(s*(j+.5f)*.3125f,1.92f,0),P(.304f,3.84f,.44f));
            foreach(float y in new[]{.22f,1.49f,3.52f})
            {
                doors.Box(frame,P(s*1.25f,y,.23f),P(2.5f,.28f,.13f));
                for(int j=0;j<4;j++) doors.Beam(trim,P(s*(j+.5f)*.62f,y,.28f),P(s*(j+.5f)*.62f,y,.35f),.048f,.028f);
            }
            doors.Beam(frame,P(s*2.35f,3.46f,.23f),P(s*.17f,1.55f,.23f),.11f,.11f);
        }
        Paint(door,doors,"Star lock");
        Paint(entrance,Rampart(),"Village rampart");
        for(int i=0;i<3;i++)
        {
            var seal=new GameObject("Seal "+i).transform;
            seal.SetParent(door,false); seal.localPosition=P(i-1,1.55f,.4f);
            var boss=new StorybookMesh();
            boss.Beam(trim,P(0,0,-.06f),P(0,0,.05f),.29f,.22f,4);
            Paint(seal,boss,"Lock diamond");
            var key=new GameObject("Bell key").transform;
            key.SetParent(route.bells[i],false);
            HangKey(key);
            var keyMesh=new StorybookMesh();
            Vector3 Loop(int j)=>P(.18f*Cos(j*PI/6),.21f+.18f*Sin(j*PI/6),0);
            for(int j=0;j<12;j++) keyMesh.Beam(light,Loop(j),Loop(j+1),.053f,.053f);
            keyMesh.Box(trim,P(0,-.25f,0),P(.127f,.59f,.115f));
            for(int j=0;j<=i;j++) keyMesh.Box(light,P(.095f,-.48f+.135f*j,0),P(.175f,.078f,.11f));
            Paint(key,keyMesh,"Bell key "+i);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
    }
}
