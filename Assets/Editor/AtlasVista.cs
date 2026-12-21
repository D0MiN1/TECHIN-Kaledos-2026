using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class Atlas
{
    const string Panorama="09 Winter skyline";

    [MenuItem("TECHIN/World/Bake perspective scenery")]
    public static void BakeVista()
    {
        var scene=EditorSceneManager.GetActiveScene();
        if(scene.path!=Scene || Application.isPlaying) throw new System.InvalidOperationException();
        var previous=GameObject.Find(Panorama);
        if(previous) Object.DestroyImmediate(previous);
        Vista(Object.FindAnyObjectByType<WorldRoute>());
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // Two continuous ridgelines. A gap in the foothills reveals a higher snowfield behind it.
    internal static StorybookMesh Skyline(int side)
    {
        var b=new StorybookMesh();
        void Range(Vector3 origin,Vector3 along,Vector3 inward,float span,int seed)
        {
            float Ridge(float t)=>1-Abs(Repeat(t,2)-1);
            for(int layer=0;layer<2;layer++)
            {
                bool near=layer==1;
                int count=CeilToInt(span/(near?3.3f:2.56f));
                Vector3 foot=default,shoulder=default,line=default,summit=default;
                for(int j=0;j<=count;j++)
                {
                    float d=j*span/count;
                    float t=d+seed*79+layer*51;
                    var basePoint=origin+d*along;
                    float ground=Height(basePoint.z);
                    float ridge=Ridge(t*.047f+.18f*Sin(t*.19f));
                    float height=ground+(near?6+ridge*6:15+ridge*13)+
                        (near?2.3f:5.7f)*Ridge(t*.129f)+1.2f*Sin(t*1.52f);
                    float fold=Sin(.72f*t)+.64f*Sin(.33f*t);
                    var spine=basePoint+inward*((near?13:0)+fold*1.35f);
                    var high=spine+Vector3.up*height;
                    var drift=high+inward*(2.5f+.63f*fold)+along*Sin(.28f*t)
                        -Vector3.up*(near?1.8f+fold*.72f:4.7f+fold*2.15f);
                    var buttress=spine+inward*(4.1f+1.6f*fold)+along*2.38f
                        +Vector3.up*Lerp(ground,drift.y,.5f);
                    var baseEdge=spine+inward*6.7f-Vector3.up*6;
                    if(j>0)
                    {
                        Color valley=near?new Color(.44f,.56f,.76f):new Color(.87f,.95f,1);
                        Color stone=near?new Color(.72f,.81f,.96f):new Color(.96f,.97f,1);
                        Color sunlit=new Color(1,.922f,.877f);
                        Color cool=near?new Color(.6f,.75f,.91f):new Color(.75f,.84f,1);
                        b.Face(rock,inward,White,foot,baseEdge,buttress,shoulder);
                        b.PaintLast(valley,valley,stone,stone);
                        b.Face(rock,inward,White,shoulder,buttress,drift,line);
                        b.PaintLast(stone,stone,White,White);
                        b.Face(snow,inward,White,line,drift,high,summit);
                        b.PaintLast(cool,cool,sunlit,sunlit);
                        if(!near && fold>.35f)
                        {
                            var lift=inward*.05f;
                            b.Face(snow,inward,White,line+lift,drift+lift,Vector3.Lerp(drift,buttress,.88f)+lift);
                            b.PaintLast(cool,cool,new Color(.53f,.65f,.92f));
                        }
                    }
                    foot=baseEdge; shoulder=buttress; line=drift; summit=high;
                }
            }
        }
        Range(P(78*side,0,-52),Vector3.forward,Vector3.left*side,323,side);
        Range(P(-86,0,side<0?-48:267),Vector3.right,Vector3.back*side,172,3*side);
        return b;
    }

    static void Vista(WorldRoute route)
    {
        Begin(Panorama);
        foreach(int sign in new[]{-1,1})
        {
            var ridge=Skyline(sign);
            Render(Group(sign<0?"Western range":"Eastern range"),ridge,sign<0?"West skyline":"East skyline");
        }
        // A continuous vault, with a higher chamber beyond the narrow entrance.
        var cave=new StorybookMesh();
        for(int i=0;i<12;i++)
        {
            float z=180+4*i;
            float y=i<4?17:19;
            var center=P(0,y+1,z+2);
            cave.Box(rock,center,P(44,2.1f,4.04f));
            Solid(Group("Vault span"),center,P(44,2.1f,4));
            for(int j=-7;j<=7;j++)
            {
                var top=P(j*2.7f,y+.2f,z+2+Sin(i+j));
                float length=.6f+1.3f*Abs(Sin(i*3+j*2));
                cave.Beam(rock,top,top+P(.28f,-length,0),2.3f,.6f,6);
                if((j+2*i)%4==0)
                    cave.Beam(ice,top,top+P(.19f,-length-.8f,0),.78f,.04f,5);
            }
        }
        foreach(int s in new[]{-1,1})
            cave.Box(rock,P(s*22,14.8f,204),P(2,8,48));
        cave.Box(rock,P(0,15,225),P(44,8,2));
        for(int i=-7;i<=7;i++)
        {
            var p=P(i*3,16.3f,184);
            float h=6+3*Cos(i*.9f);
            cave.Beam(rock,p,p+P(1,h,1),5.2f,1.3f);
            cave.Beam(snow,p+P(.82f,h*.8f,.82f),p+P(1,h+1,1),2.3f,.35f);
        }
        Render(Group("Aurora vault"),cave,"Aurora vault");

        Model("Hearth rafters",b=>{
            b.Box(wood,P(0,2.55f,0),P(4,.14f,3.22f));
            foreach(int s in new[]{-1,1})
            {
                b.Box(bark,P(0,2.42f,s*.96f),P(4,.19f,.17f));
                b.Box(bark,P(s*1.83f,1.78f,0),P(.08f,1,1.09f));
                b.Box(glow,P(s*1.78f,1.78f,0),P(.04f,.83f,.91f));
                b.Box(wood,P(s*1.74f,1.78f,0),P(.07f,.88f,.08f));
                b.Box(wood,P(s*1.74f,1.78f,0),P(.07f,.08f,.95f));
                b.Box(bark,P(s*1.18f,1.4f,1.6f),P(.97f,1.16f,.12f));
                b.Box(glow,P(s*1.18f,1.4f,1.68f),P(.77f,.96f,.06f));
                b.Box(snow,P(s*1.18f,.81f,1.71f),P(1.09f,.12f,.29f));
            }
        });
        foreach(var hut in route.huts)
        {
            var beams=Prop("Hearth rafters",hut.position.x,hut.position.z,hut.lossyScale.x,hut.eulerAngles.y);
            beams.position=hut.position;
            Solid(beams,P(0,2.55f,0),P(4.14f,.2f,3.4f));
            Solid(beams,P(0,2.28f,-1.52f),P(1.08f,.55f,.15f));
        }
        End();
    }
}
