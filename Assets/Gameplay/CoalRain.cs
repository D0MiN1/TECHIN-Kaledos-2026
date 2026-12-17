using UnityEngine;
using static ChallengeTrail;

public sealed class CoalRain : TrailStop
{
    public override int Number => 3;
    readonly Transform[] coal=new Transform[3], smoke=new Transform[9], chips=new Transform[9];
    public float Age { get; private set; } = -1;
    protected override void Build()
    {
        for(int i=0;i<3;i++) coal[i]=Part("Coal",i-1,8,0,.65f,.7f,.55f,Dark,false,PrimitiveType.Sphere);
        for(int i=0;i<9;i++)
        {
            smoke[i]=Part("Soot",0,0,0,1,1,1,Dark,false,PrimitiveType.Sphere);
            world.Mist(smoke[i],Color.black);
            chips[i]=Part("Splinter",0,0,0,.18f,.15f,.2f,Dark);
        }
        Pose();
    }
    public override void Tick(float dt)
    {
        if(Age>=4) return;
        if(Age<0)
        {
            if(!Near || Mathf.Abs(Local.z)>2.5f) return;
            Enter(); Age=0;
        }
        Age=Mathf.Min(4,Age+dt);
        Pose();
        if(Age>=4) Complete();
    }
    void Pose()
    {
        for(int i=0;i<3;i++)
        {
            coal[i].gameObject.SetActive(Age>=0 && Age<1);
            coal[i].position=center+new Vector3(i-1,8-7.7f*Age*Age,i%2);
        }
        float t=Mathf.Max(0,Age-1);
        for(int i=0;i<9;i++)
        {
            var dir=new Vector3(Mathf.Cos(i*2.4f),0,Mathf.Sin(i*2.4f));
            var origin=center+Vector3.right*(i%3-1)+Vector3.forward*(i%3%2);
            smoke[i].gameObject.SetActive(t>0 && Age<4);
            chips[i].gameObject.SetActive(t>0 && Age<4);
            chips[i].position=origin+dir*Mathf.Min(1,t*3)+Vector3.up*(.1f+Mathf.Max(0,4*t-8*t*t));
            smoke[i].position=origin+dir*t*.45f+Vector3.up*t*(1+i%3*.45f);
            smoke[i].localScale=Vector3.one*Mathf.Min(t*3,3-t);
        }
    }
    public override void Draw()
    {
        if(Age>1 && Age<4) WinterUI.Fill(new Rect(0,0,Screen.width,Screen.height),
            new Color(.015f,.012f,.02f,Mathf.Min(.82f,Mathf.Min((4-Age)*.85f,(Age-1)*5))));
    }
    public override string Capture() => Age.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
    public override void Restore(string json) { Age=float.Parse(json,System.Globalization.CultureInfo.InvariantCulture); Pose(); }
}
