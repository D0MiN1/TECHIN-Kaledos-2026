using UnityEngine;
using static ChallengeTrail;

public sealed class CoalRain : TrailStop
{
    public override int Number => 3;
    readonly Transform[] coal=new Transform[3], smoke=new Transform[9], chips=new Transform[9];
    readonly Transform[] wakes=new Transform[3];
    public float Age { get; private set; } = -1;
    protected override void Build()
    {
        for(int i=0;i<3;i++)
        {
            coal[i]=world.Figure(null,"Hot coal",center+new Vector3(i-1,8,0));
            coal[i].name="Coal";
            wakes[i]=world.Figure(null,"Furnace wake",center);
            coal[i].localScale=new Vector3(.57f,.62f,.51f);
        }
        for(int i=0;i<9;i++)
        {
            smoke[i]=world.Figure(null,"Chimney soot",center);
            world.Mist(smoke[i],Color.black);
            chips[i]=world.Figure(null,"Soot chip",center);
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
            // The three furnace stacks stand east of the road, each a metre taller than the last.
            var stack=world.Route ? new Vector3(35+2*i,7.17f+i,74) : center+new Vector3(i-1,8,i%2);
            var landing=center+new Vector3(i-1,.27f,i%2);
            float u=Mathf.Clamp01((Age-.065f*i)/(1-.065f*i));
            coal[i].position=Vector3.Lerp(stack,landing,u)+Vector3.up*(u*(1-u)*14);
            coal[i].rotation=Quaternion.Euler(390*u,200*i+310*u,220*u);
            var wake=wakes[i];
            wake.gameObject.SetActive(coal[i].gameObject.activeSelf && GameOptions.Current.toonAccents);
            if(wake.gameObject.activeSelf)
            {
                var tangent=landing-stack+Vector3.up*(14-28*u);
                wake.SetPositionAndRotation(coal[i].position,Quaternion.LookRotation(-tangent));
                wake.localScale=new Vector3(1,1,Mathf.SmoothStep(0,1.9f,u*5)*(.84f+.16f*Mathf.Cos(51*u+i)));
            }
        }
        float t=Mathf.Max(0,Age-1);
        for(int i=0;i<9;i++)
        {
            var dir=new Vector3(Mathf.Cos(i*2.4f),0,Mathf.Sin(i*2.4f));
            var origin=center+Vector3.right*(i%3-1)+Vector3.forward*(i%3%2);
            bool belch=world.Route && Age>=0 && Age<1;
            smoke[i].gameObject.SetActive(belch || (t>0 && Age<4));
            chips[i].gameObject.SetActive(t>0 && Age<4);
            if(belch)
            {
                float puff=Mathf.Clamp01(Age*1.35f-i/3*.085f);
                smoke[i].position=new Vector3(35+2*(i%3),7.2f+i%3,74)+dir*puff+Vector3.up*puff*1.9f;
                smoke[i].localScale=Vector3.one*(.36f+Mathf.Sin(Mathf.PI*puff)*1.31f);
                continue;
            }
            chips[i].position=origin+dir*Mathf.Min(1,t*3)+Vector3.up*(.1f+Mathf.Max(0,4*t-8*t*t));
            chips[i].rotation=Quaternion.Euler(305*Mathf.Min(.55f,t),41*i,85*i);
            chips[i].localScale=Vector3.one*Mathf.SmoothStep(0,1,(3-t)*3);
            smoke[i].position=origin+Quaternion.AngleAxis(47*t,Vector3.up)*dir*t*.45f+Vector3.up*t*(1+i%3*.45f);
            smoke[i].localScale=Vector3.one*Mathf.Min(t*3,3-t);
        }
    }
    public float Soot
    {
        get
        {
            if(Age<=1 || Age>=4) return 0;
            float distance=new Vector2(Local.x,Local.z).magnitude;
            float density=Mathf.Lerp(.82f,.24f,Mathf.InverseLerp(1.7f,6,distance));
            return density*Mathf.Clamp01(Mathf.Min((4-Age)*1.25f,(Age-1)*6));
        }
    }
    public override void Draw()
    {
        if(Age>1 && Age<4) WinterUI.Fill(new Rect(0,0,Screen.width,Screen.height),
            new Color(.015f,.012f,.02f,Soot));
    }
    public override string Capture() => Age.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
    public override void Restore(string json) { Age=float.Parse(json,System.Globalization.CultureInfo.InvariantCulture); Pose(); }
}
