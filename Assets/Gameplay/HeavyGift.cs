using UnityEngine;
using System.Globalization;

// The keeper hands over the parcel. It is a single quest object, not a removable inventory stack.
public sealed class HeavyGift : TrailStop
{
    public override int Number=>16;
    protected override int Anchor=>12;
    GiftChallenge rules;
    Transform parcel;
    SupplyTarget beacon;
    float elapsed, pulse;
    string statusLt,statusEn;
    public int Stage=>rules.Stage(elapsed);
    public bool Carrying {get; private set;}
    public bool Delivered {get; private set;}
    bool lit;
    public float SpeedFactor=>Carrying ? Mathf.Lerp(rules.Factor(Stage),1,lit?.45f:0) : 1;
    public int Kg=>rules.initialKg+rules.addedKg*Stage;

    protected override void Build()
    {
        rules=Resources.Load<GiftChallenge>("HeavyGift");
        foreach(var n in Object.FindObjectsByType<SupplyTarget>(FindObjectsInactive.Exclude))
            if(n.kind==SupplyKind.Beacon) {beacon=n; break;}
        var actor=Player.GetComponent<ExplorerController>().animator.transform;
        var waist=actor.Find("Waist");
        parcel=Object.Instantiate(rules.parcel,waist ? waist : actor,false);
        parcel.name="Keeper's parcel";
        parcel.gameObject.SetActive(false);
    }
    public void Handoff()
    {
        if(Carrying || Delivered || Story.State!=JourneyState.Playing || !rules.Available(Story.HasEvent)) return;
        Enter();
        Carrying=true;
        parcel.gameObject.SetActive(true);
        UpdateWeight();
        Hint("Sargo dovana sunkėja! Nunešk ją prie kelrodžio oloje.","The keeper’s gift grows heavier! Carry it to the cave beacon.");
    }
    void UpdateWeight()
    {
        lit=world.Bats.Charge>0;
        float load=Stage/(float)rules.steps;
        // The traveller mesh faces local -Z; use the controller's back in model space.
        parcel.localPosition=parcel.parent.name=="Waist"
            ? new Vector3(0,.15f-.07f*load,.58f+.09f*load)
            : Vector3.up*(.92f-.14f*load)+parcel.parent.InverseTransformDirection(-Player.transform.forward)*(.4f+.09f*load);
        parcel.localScale=Vector3.one*(.77f+.37f*load);
        pulse=.45f;
        int speed=Mathf.RoundToInt(SpeedFactor*100);
        statusLt=lit?$"Žibintas  ·  {Kg} kg  ·  {speed}%":$"Dovana   {Kg} kg    ·    Greitis   {speed}%";
        statusEn=lit?$"Lamplight  ·  {Kg} kg  ·  {speed}%":$"Gift   {Kg} kg    ·    Speed   {speed}%";
    }
    public override void Tick(float dt)
    {
        if(!Carrying || Player.BlocksMovement || dt<=0) return;
        if(lit!=(world.Bats.Charge>0)) UpdateWeight();
        if(Stage<rules.steps)
        {
            int before=Stage;
            elapsed=Mathf.Min(elapsed+dt,rules.interval*rules.steps);
            if(Stage!=before) UpdateWeight();
        }
        if(pulse>0)
        {
            pulse=Mathf.Max(0,pulse-dt);
            parcel.localRotation=Quaternion.Euler(0,0,Mathf.Sin(pulse*28)*pulse*26);
        }
    }
    public bool Deliver(SupplyTarget target)
    {
        if(!Carrying || Player.BlocksMovement || target!=beacon ||
            !ProximityTarget.Reachable(Player.transform,target,target.Range)) return false;
        Complete();
        SetDown();
        return true;
    }
    void SetDown()
    {
        Carrying=false;
        Delivered=true;
        parcel.SetParent(beacon.transform,false);
        parcel.localPosition=new Vector3(.69f,.04f,0);
        parcel.localRotation=Quaternion.Euler(0,22,0);
        parcel.localScale=Vector3.one*.64f;
        parcel.gameObject.SetActive(true);
    }
    public override void Draw()
    {
        if(!Carrying || Event.current.type!=EventType.Repaint) return;
        Folio.Prepare();
        var box=new Rect(Screen.width-286,Mathf.Min(180,Screen.height*.25f),262,56);
        Folio.Card(box);
        Folio.Text(box.x+10,box.y+6,242,22,Player.T(statusLt,statusEn),Folio.Middle,pulse>0?Folio.Snow:Folio.Gold);
        float width=238f/rules.steps;
        for(int i=0;i<rules.steps;i++)
        {
            float fill=Mathf.Clamp01(elapsed/rules.interval-i);
            var track=new Rect(box.x+13+i*width,box.y+36,width-4,6);
            WinterUI.Fill(track,new Color(.19f,.28f,.37f));
            track.width*=fill;
            WinterUI.Fill(track,i<Stage?Folio.Gold:Folio.Mint);
        }
    }
    public override string Capture()=>elapsed.ToString("R",CultureInfo.InvariantCulture);
    public override void Restore(string json)
    {
        if(Story.HasEvent("challenge-16.completed")) { SetDown(); return; }
        if(float.TryParse(json,NumberStyles.Float,CultureInfo.InvariantCulture,out float value) && float.IsFinite(value))
            elapsed=Mathf.Clamp(value,0,rules.interval*rules.steps);
        // Handoff runs after the campaign returns to Playing, also covering pre-challenge saves.
    }
    public override void Dispose() { if(parcel) Object.Destroy(parcel.gameObject); }
}
