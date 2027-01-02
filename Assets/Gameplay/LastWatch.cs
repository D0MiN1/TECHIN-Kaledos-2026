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
    const float FogRadiusSquared=1.78f;
    Transform lid,spike,coal,ring,mount,fog,clasp,wake;
    Sprite photograph;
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
        var body=world.Group("Warden of the hollow",center+new Vector3(0,0,1.39f));
        world.Figure(body,"Winter mask");
        for(int i=0;i<2;i++)
            arms[i]=world.Figure(body,"Gauntlet",new Vector3(.691f*(i*2-1),1.632f,0));
        var barrier=body.gameObject.AddComponent<CapsuleCollider>();
        barrier.radius=.54f; barrier.height=2.65f; barrier.center=Vector3.up*1.325f;
        Guard=TrailAction.Attach(body,"Paduoti seną nuotrauką","Offer the old photograph",Offer);
        Guard.focusOffset=new Vector3(0,1.45f,-.589f);
        var chest=world.Figure(null,"Keepsake box",center+new Vector3(1.321f,.319f,-.266f));
        chest.localScale=new Vector3(.996f,.63f,.724f);
        clasp=world.Figure(null,"Keepsake lock",chest.position);
        var solid=chest.gameObject.AddComponent<BoxCollider>();
        solid.center=Vector3.zero;
        solid.size=Vector3.one;
        lid=world.Figure(null,"Walnut lid",chest.position+new Vector3(0,.32f,.362f));
        mount=world.Figure(lid,"Sepia mount",new Vector3(0,-.106f,-.361f));
        mount.localRotation=Quaternion.Euler(-90,0,0);
        var paper=world.Figure(null,"Wax seal",center+new Vector3(1.321f,.656f,-.272f));
        Letter=TrailAction.Attach(paper,"Atversti Grinčo laišką","Read the Grinch’s letter",Read);
        spike=world.Figure(null,"Vault lance",center);
        coal=world.Figure(null,"Hot coal",center);
        coal.localScale=new Vector3(.79f,.784f,.74f);
        wake=world.Figure(null,"Furnace wake",center);
        wake.localRotation=Quaternion.Euler(-90,0,0);
        ring=world.Figure(null,"Impact ring",center);
        fog=world.MistPass.Cloud(Mathf.Sqrt(FogRadiusSquared));
        for(int i=0;i<clouds.Length;i++)
        {
            clouds[i]=world.Figure(null,"Vault smoke",center);
            world.Mist(clouds[i],Color.black);
            clouds[i].localScale=new Vector3(1.28f,1.45f,1.32f);
        }
        ResetAttack();
        Sync();
    }

    void Read()
    {
        if(!Peace) return;
        Story.Record(WinterStory.LetterEvent);
        Player.OpenKeepsake(false);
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
        Hint("Grinčas nuleido rankas. Dėžutėje prie šukės guli jo laiškas.","The Grinch lowered his arms. His letter lies in the box beside the shard.");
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
            arms[i].localRotation=Quaternion.Euler((1-t)*(i==0?44:66),0,(i*2-1)*(12+(1-t)*13));
        float turn=Mathf.SmoothStep(0,1,(stance-.12f)/.88f);
        lid.localRotation=Quaternion.Euler(110*turn+8*Mathf.Sin(Mathf.PI*turn),0,0);
        Tint(clasp,Color.Lerp(Color.white,new Color(1.33f,1.65f,1.36f),t));
        Letter.transform.localPosition=center+new Vector3(1.321f,.656f+.081f*Mathf.Sin(Mathf.PI*turn),-.272f);
        Letter.gameObject.SetActive(stance>.61f);
        if(stance>.61f && !photograph) MountPhoto();
    }

    // Only the open box needs a print. Reuse the workshop panel in the existing brass frame.
    void MountPhoto()
    {
        var atlas=Resources.Load<Texture2D>("WinterMemories");
        if(!atlas) return;
        float size=atlas.width;
        var region=new Rect(size*.01f,size*.63f,size*.48f,size*.30f);
        photograph=Sprite.Create(atlas,region,new Vector2(.5f,.5f),region.width/.563f,0,SpriteMeshType.FullRect);
        var paper=world.Group("Workshop photograph",new Vector3(0,.021f,-.035f),mount);
        var print=paper.gameObject.AddComponent<SpriteRenderer>();
        print.sprite=photograph;
        print.color=new Color(.94f,.88f,.78f);
    }

    public override void Dispose()
    {
        if(photograph) Object.Destroy(photograph);
    }

    void ResetAttack()
    {
        volley=null;
        if(!Peace) Pose();
        blind=0;
        spike.gameObject.SetActive(false);
        coal.gameObject.SetActive(false);
        ring.gameObject.SetActive(false);
        ClearSmoke();
    }

    void ClearSmoke()
    {
        wake.gameObject.SetActive(false);
        fog.gameObject.SetActive(false);
        foreach(var c in clouds) c.gameObject.SetActive(false);
    }

    void ShowSmoke()
    {
        if(volley.index==2)
        {
            fog.position=volley.mark+Vector3.up*(fog.localScale.y*.5f);
            fog.gameObject.SetActive(true);
        }
        else if(volley.index==1)
        {
            for(int i=0;i<clouds.Length;i++)
            {
                clouds[i].position=volley.mark+new Vector3(.83f*Mathf.Cos(i*2.39f),
                    .61f+.23f*Mathf.Sin(volley.age*4+i),.83f*Mathf.Sin(i*2.39f));
                clouds[i].gameObject.SetActive(true);
            }
        }
    }

    void StartVolley(int index,bool resume=false)
    {
        var p=Player.transform.position;
        volley=new Volley{ index=index, mark=new Vector3(p.x,11,p.z) };
        spike.gameObject.SetActive(index==0);
        coal.gameObject.SetActive(index==1);
        ring.gameObject.SetActive(index!=3);
        MarkStrike();
        ClearSmoke();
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
        float radius=volley.index switch {1=>2,2=>Mathf.Sqrt(FogRadiusSquared),_=>1};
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
        // Wind up on the marked side, snap down on impact and recover.
        float cast=Mathf.SmoothStep(0,1,Mathf.Clamp01(age))-
            Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.05f,1.41f,age));
        for(int i=0;i<2;i++)
        {
            float lift=i==kind%2?cast:cast*.38f;
            float poise=Mathf.SmoothStep(0,1,Mathf.Clamp01(age*3))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.4f,3.65f,age)));
            arms[i].localRotation=Quaternion.Euler(Mathf.Lerp(i==0?44:66,104,poise)+49*lift+4*poise*Mathf.Sin(age*3+i),
                0,(2*i-1)*(25+24*poise-26*lift));
        }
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
            if(kind==1)
            {
                wake.gameObject.SetActive(age>=1 && age<1.4f && GameOptions.Current.toonAccents);
                wake.position=coal.position;
                wake.localScale=Vector3.one*Mathf.SmoothStep(0,1.6f,(age-1)*5);
            }
            if(age>=1.4f && !volley.attacked)
            {
                volley.attacked=true;
                ring.gameObject.SetActive(false);
                missile.gameObject.SetActive(false);
                if(kind==0 && distance<1) Player.Supplies.Winter.Vitals.TakeDamage(.23f, DamageSource.CaveSpike);
                if(kind==1 && distance<4) blind=2.6f;
            }
            if(volley.attacked && kind>0)
            {
                ShowSmoke();
                if(kind==2 && distance<FogRadiusSquared)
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
            ShowSmoke();
        }
    }
}
