using UnityEngine;

// A regular icosahedron, shaded in a small texture for the dialogue overlay.
public sealed class MarketDie
{
    const int Size = 112;
    const float Duration = 1.25f;
    static readonly Vector3[] Points = MakePoints();
    static readonly int[] Faces = {0,11,5,0,5,1,0,1,7,0,7,10,0,10,11,1,5,9,5,11,4,11,10,2,10,7,6,7,1,8,3,9,4,3,4,2,3,2,6,3,6,8,3,8,9,4,9,5,2,4,11,6,2,10,8,6,7,9,8,1};
    readonly Vector3[] projected = new Vector3[12];
    readonly Color32[] pixels = new Color32[Size * Size];
    Texture2D texture;
    Quaternion landing;
    float start;
    int lastFrame = -1;
    public int Value { get; private set; }
    public bool Rolling => Time.unscaledTime < start + Duration && Value > 0;
    static Vector3[] MakePoints()
    {
        const float g=1.618034f;
        Vector3[] p={new(-1,g,0),new(1,g,0),new(-1,-g,0),new(1,-g,0),new(0,-1,g),new(0,1,g),
            new(0,-1,-g),new(0,1,-g),new(g,0,-1),new(g,0,1),new(-g,0,-1),new(-g,0,1)};
        for(int i=0;i<p.Length;i++) p[i]=p[i].normalized;
        return p;
    }
    public void Start(int value)
    {
        Value=value;
        int k=(value-1)*3;
        Vector3 normal=(Points[Faces[k]]+Points[Faces[k+1]]+Points[Faces[k+2]]).normalized;
        landing=Quaternion.FromToRotation(normal,Vector3.forward);
        start=Time.unscaledTime;
        lastFrame=-1;
    }
    public void Draw(Rect area)
    {
        if(Event.current.type!=EventType.Repaint || Value==0) return;
        float t=Mathf.Clamp01((Time.unscaledTime-start)/Duration);
        int frame=Mathf.FloorToInt(t*40);
        if(frame!=lastFrame || texture==null)
        {
            lastFrame=frame;
            if(texture==null) texture=new Texture2D(Size,Size,TextureFormat.RGBA32,false);
            float spin=(1-t)*(1-t);
            var rot=Quaternion.Euler(spin*430,spin*640,spin*115)*landing;
            for(int i=0;i<Points.Length;i++) projected[i]=rot*Points[i]*49+new Vector3(56,56,0);
            System.Array.Clear(pixels,0,pixels.Length);
            for(int k=0;k<Faces.Length;k+=3)
                Triangle(projected[Faces[k]],projected[Faces[k+1]],projected[Faces[k+2]]);
            texture.SetPixels32(pixels); texture.Apply(false);
        }
        area.y-=Mathf.Abs(Mathf.Sin(t*Mathf.PI*3))*6*(1-t);
        GUI.DrawTexture(area,texture);
        if(t>=1) GUI.Label(area,Value.ToString(),numberStyle??=new GUIStyle(WinterUI.Title){alignment=TextAnchor.MiddleCenter,fontSize=22});
    }
    GUIStyle numberStyle;
    static float Edge(Vector3 a,Vector3 b,float x,float y) => (b.x-a.x)*(y-a.y)-(b.y-a.y)*(x-a.x);
    void Triangle(Vector3 a,Vector3 b,Vector3 c)
    {
        Vector3 n=Vector3.Cross(b-a,c-a).normalized;
        if(n.z<=0) return;
        Color32 face=Color.Lerp(new Color(.1f,.26f,.26f),new Color(.44f,.67f,.55f),Mathf.Clamp01(Vector3.Dot(n,new Vector3(-.45f,.65f,.6f))));
        for(int y=Mathf.FloorToInt(Mathf.Min(a.y,b.y,c.y));y<=Mathf.CeilToInt(Mathf.Max(a.y,b.y,c.y));y++)
        for(int x=Mathf.FloorToInt(Mathf.Min(a.x,b.x,c.x));x<=Mathf.CeilToInt(Mathf.Max(a.x,b.x,c.x));x++){
            float e1=Edge(a,b,x+.5f,y+.5f),e2=Edge(b,c,x+.5f,y+.5f),e3=Edge(c,a,x+.5f,y+.5f);
            if(e1>=0&&e2>=0&&e3>=0) pixels[y*Size+x]=(e1<27||e2<27||e3<27)?(Color32)WinterUI.Gold:face;
        }
    }
    public void Dispose(){if(texture!=null) Object.Destroy(texture);}
}
