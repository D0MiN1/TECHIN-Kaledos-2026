using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// A single short shot of the live village. Only the camera moves, so the hero
// and the saved journey stay at the beacon. Geometry is batched in camera space.
internal sealed class StarRekindling : System.IDisposable
{
    internal const float Duration=7.6f;
    const float Ignition=3.63f;
    static readonly Vector3 Centre=new(0,.146f,1);
    static readonly Color Gold=new(1.7f,.73f,.11f), Honey=new(.95f,.27f,.024f),
        Jade=new(.03f,1.15f,.59f), Cream=new(2.2f,1.84f,.87f);
    readonly Camera lens;
    readonly Vector3 previousPosition;
    readonly Quaternion previousRotation;
    readonly float previousFov;
    readonly Material oldSky,sky,glass;
    readonly GameObject stage;
    readonly Mesh mesh;
    readonly List<Vector3> points=new(1800);
    readonly List<Color> colors=new(1800);
    readonly List<int> indices=new(1800);
    readonly bool motion;
    public float Age {get;private set;}
    public float Light=>SmoothStep(0,1,(Age-Ignition+.23f)/.51f);

    public StarRekindling(Camera camera,Shader skyShader,Shader glassShader)
    {
        lens=camera;
        previousPosition=lens.transform.position;
        previousRotation=lens.transform.rotation;
        previousFov=lens.fieldOfView;
        oldSky=RenderSettings.skybox;
        sky=new Material(skyShader);
        glass=new Material(glassShader);
        RenderSettings.skybox=sky;
        motion=GameOptions.Current.smooth;
        stage=new GameObject("Twelve lights");
        stage.transform.SetParent(lens.transform,false);
        stage.transform.localScale=Vector3.one*3;
        mesh=new Mesh{name="Guiding star and trails"};
        mesh.MarkDynamic();
        stage.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=stage.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=glass;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        Sample(0);
    }

    void Triangle(Vector3 a,Vector3 b,Vector3 c,Color tint)
    {
        int n=points.Count;
        points.Add(a); points.Add(b); points.Add(c);
        colors.Add(tint); colors.Add(tint); colors.Add(tint);
        indices.Add(n); indices.Add(n+1); indices.Add(n+2);
    }

    static Vector3 Radial(float a)=>new(Sin(a),Cos(a),0);
    static Vector3 Path(int i,float t)
    {
        float a=i*PI/6;
        float rise=SmoothStep(0,1,(t-.09f*(i%4))/1.86f);
        float join=SmoothStep(0,1,(t-1.82f-.065f*(i%5))/1.52f);
        float angle=a+t*.68f+join*1.14f;
        Vector3 launch=new(.58f*Sin(a*5),-.38f-.12f*Cos(a),1);
        Vector3 ring=Centre+Radial(angle)*(.266f+.024f*Sin(t*2+a*3));
        ring.z+=.13f*Sin(angle*2);
        return Vector3.Lerp(Vector3.Lerp(launch,ring,rise),Centre,join);
    }

    void Shards(float t)
    {
        for(int i=0;i<12;i++)
        {
            var position=Path(i,t);
            float amount=SmoothStep(0,1,(t-.09f*(i%4))/.52f)*(1-SmoothStep(0,1,(t-3.32f)/.32f));
            var tint=i%4==0?Jade:Gold;
            var a=position;
            for(int j=1;j<=12;j++)
            {
                var b=Path(i,Max(0,t-.034f*j));
                var side=Vector3.Cross(b-a,Vector3.forward).normalized*.0042f*amount;
                var w=side*(1-(j-1)/12f);
                var v=side*(1-j/12f);
                tint.a=.72f*amount*(1-j/13f);
                Triangle(a-w,b-v,b+v,tint);
                Triangle(a-w,b+v,a+w,tint);
                a=b;
            }
            float size=amount*(.031f+.006f*Sin(t*3+i));
            var rotation=Quaternion.Euler(18*Cos(i+t*2),49*Sin(t*3+i),t*135+i*31);
            var high=rotation*Vector3.up*size;
            var wide=rotation*Vector3.right*(size*.51f);
            var tip=position+rotation*Vector3.back*(size*.38f);
            tint.a=1;
            Triangle(position+high,position-wide,tip,Cream);
            Triangle(position+high,tip,position+wide,tint);
            Triangle(position-high,position-wide,tip,tint);
            Triangle(position-high,tip,position+wide,i%4==0?new Color(.01f,.37f,.32f):Honey);
        }
    }

    void Star(float t)
    {
        float bloom=SmoothStep(0,1,(t+.17f)/.43f);
        float size=bloom*(.132f+.049f*Exp(-Max(0,t)*2.1f)+.003f*Sin(t*3));
        var spin=Quaternion.Euler(6*Sin(t*2),16*Sin(t*1.3f),motion?37*(1-bloom):0);
        Vector3 Edge(int i)=>Centre+spin*Radial(i*PI/5)*(size*(i%2==0?1:.446f));
        var tip=Centre+spin*Vector3.back*(size*.35f);
        for(int i=0;i<10;i++)
        {
            var a=Edge(i);
            var b=Edge(i+1);
            var innerA=Vector3.Lerp(a,tip,.086f);
            var innerB=Vector3.Lerp(b,tip,.086f);
            var tint=i%2==0?Honey:Gold;
            float glimmer=Pow(Clamp01(Cos(i*PI*.2f+t*2.35f)),12);
            tint=Color.Lerp(tint,Cream,.52f*glimmer);
            if(i==4 || i==6) tint=Jade;
            tint=Color.Lerp(tint,Cream,.8f*(1-SmoothStep(0,1,t/.65f)));
            Triangle(a,b,innerA,Cream);
            Triangle(innerA,b,innerB,Cream);
            Triangle(innerA,innerB,tip,tint);
            var cut=Vector3.Lerp(tip,innerA,.34f);
            var cutB=Vector3.Lerp(tip,innerB,.34f);
            Triangle(cut,cutB,tip,Color.Lerp(tint,Cream,.64f));
            var spike=Vector3.Lerp(tip,innerA,i%2==0?.88f:.58f);
            Triangle(tip,spike,Vector3.Lerp(cut,cutB,.21f),Cream);
        }
        // A scattering of small four-point lights travels out with the wave.
        for(int i=0;i<54;i++)
        {
            float life=Clamp01((t-.012f*i)/(1.12f+.25f*(i%6)));
            float r=.012f*Sin(PI*life)*(1-i%3*.24f);
            if(r<=0) continue;
            var d=Radial(i*2.39996f);
            var p=Centre+d*(.06f+(.27f+i%7*.046f)*life*(2-life));
            p.y-=life*life*.17f;
            for(int k=0;k<4;k++)
            {
                var dir=Radial(k*PI/2);
                var w=Vector3.Cross(dir,Vector3.forward)*(.22f*r);
                Triangle(p-w,p+dir*r,p+w,i%4==0?Jade:Cream);
            }
        }
    }

    public void Sample(float t)
    {
        Age=t;
        float move=motion?SmoothStep(0,1,t/5):1;
        lens.fieldOfView=Lerp(60,54,move);
        lens.transform.SetPositionAndRotation(new Vector3(-.65f+.6f*move,5.1f+move*1.7f,-10.65f+move*1.85f),
            Quaternion.Euler(-6-9*move,2-2*move,0));
        sky.SetFloat("_Age",t);
        points.Clear();colors.Clear();indices.Clear();
        if(t<Ignition+.02f) Shards(t);
        if(t>Ignition-.17f) Star(t-Ignition);
        mesh.Clear();
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetTriangles(indices,0);
    }

    public void Dispose()
    {
        if(lens)
        {
            lens.transform.SetPositionAndRotation(previousPosition,previousRotation);
            lens.fieldOfView=previousFov;
        }
        if(RenderSettings.skybox==sky) RenderSettings.skybox=oldSky;
        if(stage) stage.SetActive(false);
        Object.Destroy(stage);
        Object.Destroy(mesh);
        Object.Destroy(sky);
        Object.Destroy(glass);
    }
}
