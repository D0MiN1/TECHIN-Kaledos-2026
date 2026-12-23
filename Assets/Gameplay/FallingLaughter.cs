using UnityEngine;
using static ChallengeTrail;

public sealed class FallingLaughter : TrailStop
{
    public override int Number => 14;
    readonly Transform[] letters=new Transform[9];
    readonly Transform[] warnings=new Transform[9];
    AudioSource laugh;
    public float Age { get; private set; }=-1;
    int hits;
    protected override void Build()
    {
        for(int i=0;i<9;i++)
        {
            float x=(i%3-1)*2.65f+(i/3-1)*.7f;
            float z=(i/3-1)*3;
            var root=letters[i]=Part("CHA"[i%3].ToString(),x,8,z,1.7f,2.1f,.75f,Red,true);
            root.GetComponent<Renderer>().enabled=false;
            void Bar(float dx,float dy,float w,float h,float angle=0)
            {
                var bar=Part("Glyph",x+dx,8+dy,z,w,h,.58f,Red);
                bar.localRotation=Quaternion.Euler(0,0,angle);
                bar.SetParent(root,true);
            }
            if(i%3==0) { Bar(-.66f,0,.33f,2); Bar(0,.84f,1.55f,.34f); Bar(0,-.84f,1.55f,.34f); }
            else
            {
                bool a=i%3==2;
                Bar(a?-.36f:-.62f,0,.32f,2,a?-19:0);
                Bar(a?.36f:.62f,0,.32f,2,a?19:0);
                Bar(0,-.12f,1.28f,.3f);
            }
            warnings[i]=Part("Landing mark",x,.055f,z,1.9f,.06f,1.25f,Gold,false,PrimitiveType.Sphere);
            root.gameObject.SetActive(false); warnings[i].gameObject.SetActive(false);
        }
        laugh=world.gameObject.AddComponent<AudioSource>();
        var samples=new float[22050];
        var breath=new System.Random(14);
        for(int i=0;i<samples.Length;i++)
        {
            float t=i/22050f;
            float phase=2*Mathf.PI*(175*t-55*t*t);
            float hiss=(float)breath.NextDouble()*2-1;
            float voice=Mathf.Sin(phase)+.7f*Mathf.Sin(phase*4)+.42f*Mathf.Sin(phase*7);
            float envelope=Mathf.Min(1,t*32)*Mathf.Exp(-6*t);
            samples[i]=.4f*envelope*Mathf.Lerp(hiss,voice,Mathf.Clamp01(t*14));
        }
        laugh.clip=AudioClip.Create("Cave echo",samples.Length,1,22050,false);
        laugh.clip.SetData(samples,0);
    }
    public override void Tick(float dt)
    {
        if(Age>=8) return;
        if(Age<0)
        {
            if(!Near) return;
            Enter(); Age=0;
            Hint(world.Watch?.Peace==true?"Oloje dar aidi juokas. Stebėk sniegą!":"Žiūrėk po kojomis! Venk auksinių dėmių.",
                world.Watch?.Peace==true?"Laughter still echoes in the cave. Watch the snow!":"Watch your step! Dodge the gold marks.");
        }
        float old=Age;
        Age=Mathf.Min(8,Age+dt);
        for(int i=0;i<9;i++)
        {
            float delay=i/3*1.02f;
            float t=Age-delay;
            if(i%3==0 && old<=delay && Age>delay)
            {
                laugh.pitch=1.09f-.09f*(i/3);
                laugh.PlayOneShot(laugh.clip,GameOptions.Current.effects);
            }
            var part=letters[i];
            warnings[i].gameObject.SetActive(t>=0 && t<1.6f);
            if(t>=0 && t<1.6f)
            {
                float u=Mathf.Clamp01(t/1.55f);
                warnings[i].localScale=new Vector3(2.3f,.065f,1.4f)*(1.28f-.28f*u);
                Tint(warnings[i],Color.Lerp(Gold,Red,u*u));
            }
            part.gameObject.SetActive(t>=0 && t<5);
            var pos=part.position;
            pos.y=center.y+Mathf.Max(1.05f,8-11*Mathf.Pow(Mathf.Max(0,t-.8f),2));
            part.position=pos;
            var d=Player.transform.position-pos;
            if(t>=1.55f && old-delay<1.55f && Mathf.Abs(d.y)<1.9f && Mathf.Abs(d.x)<1.15f && Mathf.Abs(d.z)<.7f)
            {
                hits++;
                var v=Player.Supplies.Winter.Vitals;
                v.TakeDamage(.07f);
            }
        }
        // The last impact decides the dodge. Leave the obstacles standing as cover
        // without asking a successful runner to wait for them to disappear.
        const float lastImpact=2*1.02f+1.55f;
        if(hits==0 && Age>=lastImpact && !Story.HasEvent("challenge-14.completed")) Complete();
        if(Age>=8 && hits!=0)
        {
            hits=0; Age=-1;
            if(Near) Hint("Aidas grįžta. Pasitrauk iš raudonų žymių.","Another echo. Step off the red marks.");
        }
    }
    public override string Capture() => JsonUtility.ToJson(new State{elapsed=Age,collisions=hits});
    [System.Serializable] class State { public float elapsed; public int collisions; }
    public override void Restore(string json)
    {
        var state=JsonUtility.FromJson<State>(json); Age=state.elapsed; hits=state.collisions;
    }
    public override void Dispose() { if(laugh) Object.Destroy(laugh.clip); }
}
