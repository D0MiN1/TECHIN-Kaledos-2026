using UnityEngine;
using static ChallengeTrail;

// The cave warden cannot take damage. Giving the keepsake back ends every attack.
public sealed class LastWatch : TrailStop
{
    public override int Number=>21;
    protected override Vector3 Location=>new(-10,11,204);
    public bool Peace=>Story.HasEvent("challenge-21.completed");
    public bool Ready=>Story.Count-(Story.HasShard("hearth")?1:0)==11 && Story.HasEvent("challenge-10.completed");
    public TrailAction Guard {get;private set;}
    public TrailAction Letter {get;private set;}
    readonly Transform[] arms=new Transform[2],clouds=new Transform[7];
    Transform lid,spike,coal,ring;
    float stance,blind;
    [System.Serializable] class Volley
    {
        public int index;
        public float age,soot;
        public Vector3 mark;
        public bool attacked;
    }
    Volley volley;
    public int Attack=>volley?.index??-1;
    public float Soot=>blind;

    protected override void Build()
    {
        var teal=new Color(.067f,.349f,.304f);
        var violet=new Color(.205f,.159f,.385f);
        var body=world.Group("Warden of the hollow",center+new Vector3(0,0,1.39f));
        Transform Shape(string name,float x,float y,float z,float w,float h,float d,Color tint)=>
            world.Detail(body,name,new Vector3(x,y,z),new Vector3(w,h,d),tint);
        Shape("Cloak",0,1,0,1.27f,2.1f,1.05f,violet);
        Shape("Mantle",0,1.57f,0,1.59f,.821f,1.16f,teal);
        Shape("Winter hood",0,2.085f,0,1.12f,1.275f,1.01f,Dark);
        Shape("Mask",0,2.101f,-.41f,.802f,.967f,.39f,Gold);
        Shape("Visor",0,2.088f,-.484f,.69f,.794f,.31f,Slate);
        Shape("Clasp",0,1.504f,-.588f,.239f,.32f,.111f,Gold);
        Shape("Jade",0,1.516f,-.647f,.142f,.217f,.055f,Green);
        for(int i=0;i<2;i++)
        {
            int s=i*2-1;
            Shape("Glow",.143f*s,2.141f,-.618f,.18f,.064f,.044f,Green).localRotation=Quaternion.Euler(0,0,16*s);
            Shape("Crown",s*.377f,2.642f,-.139f,.139f,.828f,.159f,Gold).localRotation=Quaternion.Euler(0,0,-s*19);
            Shape("Horn",s*.523f,2.782f,-.139f,.084f,.332f,.115f,Gold).localRotation=Quaternion.Euler(0,0,-s*53);
            var arm=arms[i]=world.Group("Shoulder",new Vector3(.691f*s,1.632f,0),body);
            world.Detail(arm,"Sleeve",Vector3.down*.378f,new Vector3(.389f,1.023f,.425f),teal);
            world.Detail(arm,"Cuff",Vector3.down*.785f,new Vector3(.423f,.148f,.456f),Gold);
            world.Detail(arm,"Glove",Vector3.down*.981f,new Vector3(.316f,.42f,.311f),Dark);
        }
        var barrier=body.gameObject.AddComponent<CapsuleCollider>();
        barrier.radius=.54f; barrier.height=2.65f; barrier.center=Vector3.up*1.325f;
        Guard=TrailAction.Attach(body,"Paduoti seną nuotrauką","Offer the old photograph",Offer);
        Guard.focusOffset=new Vector3(0,1.45f,-.589f);
        var chest=Part("Keepsake box",1.321f,.319f,-.266f,.996f,.63f,.724f,teal,true);
        lid=world.Group("Hinged lid",chest.position+new Vector3(0,.32f,.362f));
        world.Detail(lid,"Walnut",Vector3.back*.361f,new Vector3(1.05f,.159f,.769f),Dark,PrimitiveType.Cube);
        for(int s=-1;s<=1;s+=2)
            world.Detail(lid,"Strap",new Vector3(.342f*s,0,-.361f),new Vector3(.089f,.173f,.78f),Gold,PrimitiveType.Cube);
        var paper=Part("Sealed letter",1.321f,.714f,-.272f,.621f,.062f,.4f,Snow);
        world.Detail(paper,"Seal",Vector3.up*.63f,new Vector3(.186f,.83f,.262f),Red);
        Letter=TrailAction.Attach(paper,"Skaityti laišką Seneliui","Read the letter to Santa",Read);
        spike=world.Group("Shaking icicle",center);
        for(int j=0;j<4;j++)
            world.Detail(spike,"Ice",Vector3.up*(j*.384f),new Vector3(.092f+j*.14f,.644f,.092f+j*.14f),
                new Color(.37f,.817f,1),PrimitiveType.Cube).localRotation=Quaternion.Euler(0,j*21,0);
        coal=Part("Coal",0,0,0,.79f,.784f,.74f,Dark,false,PrimitiveType.Sphere);
        ring=Part("Strike warning",0,0,0,2,.042f,2,Gold,false,PrimitiveType.Sphere);
        for(int i=0;i<clouds.Length;i++)
            clouds[i]=Part("Smoke",0,0,0,1.28f,1.45f,1.32f,Green,false,PrimitiveType.Sphere);
        ResetAttack();
        Sync();
    }

    void Read()
    {
        if(!Peace) return;
        Story.Record("warden.letter");
        Player.ReadLetter(Player.T("Seneli,\n\nPenkiasdešimt žiemų nešiojausi antrą nuotraukos pusę. Šiemet paliksiu duris praviras. Ateik vienas, kol dar neužgeso paskutinė šviesa.\n\nG.",
            "Dear Santa,\n\nFor fifty winters I carried the other half of the photograph. This year I will leave the door ajar. Come alone, before the last light fades.\n\nG."));
    }

    void Offer()
    {
        if(Peace) return;
        if(!Ready) { Hint("Pirma surink 11 šukių ir nubaidyk šikšnosparnius.","Collect 11 shards and drive off the bats first."); return; }
        if(!world.Clock.HasPhoto)
        {
            Hint("Reikia nuotraukos iš senojo dirbtuvių laikrodžio.","Find the photograph in the workshop clock.");
            return;
        }
        if(!Story.HasEvent("warden.opening"))
        {
            Hint("Jis nesiklauso. Kai pašauks šunį, parodyk nuotrauką.",
                "He cannot hear you. Show him the photo when he calls the hound.");
            return;
        }
        Enter();
        Complete();
        ResetAttack();
        world.Hound.StandDown();
        Guard.enabled=false;
        Hint("Jis nuleido rankas. Prie šukės atsivėrė dėžutė.","He lowered his arms. A box opened beside the shard.");
    }

    void Sync()
    {
        Guard.enabled=!Peace;
        stance=Peace?1:0;
        Pose();
    }

    void Pose()
    {
        float t=Mathf.SmoothStep(0,1,stance);
        for(int i=0;i<2;i++)
            arms[i].localRotation=Quaternion.Euler((1-t)*108,0,(i*2-1)*(12+(1-t)*38));
        lid.localRotation=Quaternion.Euler(110*t,0,0);
        Letter.gameObject.SetActive(stance>.61f);
    }

    void ResetAttack()
    {
        volley=null;
        blind=0;
        spike.gameObject.SetActive(false);
        coal.gameObject.SetActive(false);
        ring.gameObject.SetActive(false);
        foreach(var c in clouds) c.gameObject.SetActive(false);
    }

    void StartVolley(int index,bool resume=false)
    {
        var p=Player.transform.position;
        volley=new Volley{ index=index, mark=new Vector3(p.x,11,p.z) };
        spike.gameObject.SetActive(index==0);
        coal.gameObject.SetActive(index==1);
        ring.gameObject.SetActive(index!=3);
        MarkStrike();
        foreach(var c in clouds)
        {
            c.gameObject.SetActive(false);
            world.Mist(c,index==2?Green:Color.black);
        }
        if(index==3)
        {
            if(!resume) world.Hound.Summon(3.6f);
            Story.Record("warden.opening");
            if(!resume && world.Clock.HasPhoto)
                Hint("Jis šaukia šunį. Dabar parodyk nuotrauką!","He is calling the hound. Show him the photo now!");
        }
        else if(!resume)
        {
            if(index==0) Hint("Varveklis virš galvos! Judėk aplink dėžutę.","Icicle overhead! Keep circling the box.");
            if(index==1) Hint("Žarijos! Traukis iš oranžinio rato.","Hot coals! Leave the orange circle.");
            if(index==2) Hint("Rūkas! Laikykis atokiau nuo žalio rato.","Mist! Stay clear of the green circle.");
        }
    }

    void MarkStrike()
    {
        ring.position=volley.mark+Vector3.up*.075f;
        float radius=volley.index switch {1=>2,2=>Mathf.Sqrt(1.78f),_=>1};
        ring.localScale=new Vector3(radius*2,.048f,radius*2);
        Tint(ring,volley.index switch {1=>new Color(1,.34f,.06f),2=>Green,_=>new Color(.44f,.9f,1)});
    }

    public override void Tick(float dt)
    {
        if(Player.BlocksMovement) return;
        if(Peace)
        {
            if(stance<1) { stance=Mathf.Min(1,stance+dt*1.64f); Pose(); }
            return;
        }
        if(!Ready || !Near)
        {
            if(volley!=null) ResetAttack();
            return;
        }
        if(volley==null)
        {
            Enter();
            StartVolley(0);
        }
        blind=Mathf.Max(0,blind-dt);
        volley.age+=dt;
        float age=volley.age;
        int kind=volley.index;
        var pos=volley.mark;
        var diff=Player.transform.position-pos;
        float distance=diff.x*diff.x+diff.z*diff.z;
        if(kind<3)
        {
            var missile=kind==0?spike:coal;
            if(kind<2)
            {
                missile.position=pos+Vector3.up*Mathf.Max(.32f,5-29*Mathf.Pow(Mathf.Max(0,age-1),2));
                missile.localRotation=Quaternion.Euler(0,0,Mathf.Sin(age*48)*9);
            }
            if(age>=1.4f && !volley.attacked)
            {
                volley.attacked=true;
                ring.gameObject.SetActive(false);
                missile.gameObject.SetActive(false);
                if(kind==0 && distance<1) Player.Supplies.Winter.Vitals.TakeDamage(.23f);
                if(kind==1 && distance<4) blind=2.6f;
                if(kind!=0) foreach(var c in clouds) c.gameObject.SetActive(true);
            }
            if(volley.attacked && kind>0)
            {
                for(int i=0;i<clouds.Length;i++)
                    clouds[i].position=pos+new Vector3(.83f*Mathf.Cos(i*2.39f),.61f+.23f*Mathf.Sin(age*4+i),.83f*Mathf.Sin(i*2.39f));
                if(kind==2 && distance<1.78f)
                {
                    world.Move(world.StartPoint);
                    ResetAttack();
                    Hint("Rūkas grąžino į pradžią.","The mist sent you back to the start.");
                    return;
                }
            }
        }
        if(age>=3.65f) StartVolley((kind+1)%4);
    }

    public override void Draw()
    {
        if(blind>0) WinterUI.Fill(new Rect(0,0,Screen.width,Screen.height),
            new Color(.029f,.017f,.046f,.791f*Mathf.Clamp01(blind)));
    }

    public override string Capture()
    {
        if(volley==null) return "";
        volley.soot=blind;
        return JsonUtility.ToJson(volley);
    }
    public override void Restore(string json)
    {
        ResetAttack();
        Sync();
        if(Peace || string.IsNullOrEmpty(json)) return;
        var v=JsonUtility.FromJson<Volley>(json);
        if(v==null || v.index<0 || v.index>3 || !float.IsFinite(v.age)) return;
        StartVolley(v.index,true);
        volley=v;
        MarkStrike();
        blind=Mathf.Clamp(v.soot,0,2.6f);
        if(v.index==3) world.Hound.Summon(Mathf.Max(0,3.6f-v.age));
        if(v.attacked)
        {
            spike.gameObject.SetActive(false);
            coal.gameObject.SetActive(false);
            ring.gameObject.SetActive(false);
            if(v.index==1 || v.index==2) foreach(var c in clouds) c.gameObject.SetActive(true);
        }
    }
}
