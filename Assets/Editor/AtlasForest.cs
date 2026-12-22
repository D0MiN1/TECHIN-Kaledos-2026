using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using static StorybookMesh;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;

internal static partial class Atlas
{
    static void Forest()
    {
        Begin("02 Frostwood");
        Floor(0,39,110,42,new Color(.62f,.72f,.91f));
        foreach(int s in new[]{-1,1})
        {
            Ridge(47*s,18,61,5);
            Grove(31*s,32,12,48); Grove(42*s,50,6,16); Grove(18*s,23,5,15);
            Grove(9*s,37,3,7); Grove(34*s,55,5,9);
            PlacePath(s<0?0:1);
            Lamp(s*7,54); Prop("Split rail",s*9,52,1,5*s);
        }
        for(int i=2;i<=5;i++) PlacePath(i);
        Grove(-5,21,3,6); Grove(6,23,2,4); Grove(-6,45,2,4); Grove(5,34,2,4);
        Grove(-19,46,3,10); Grove(21,46,4,10); Grove(0,59,3,7);
        Hut(-11,28); Hut(12,31,1.29f,-25);
        Camp("hunters",-13.6f,25.3f,true);
        Cache("wood",-6,26,8); Cache("matches",10,27,3);
        Cache("medkit",-14,30);
        Camp("Lost camp",4,40); Cache("wood",6,41,5);
        Prop("Split rail",5,42,1.2f,17);
        Crag(15.6f,41,1.7f,3,2); Crag(19.8f,41,1.65f,3.8f,2);
        Shard("split-stone",17.75f,41);
        Directions("fork",-1.8f,52,"Vakaruose – ežeras, rytuose – dirbtuvės. Abu keliai veda prie tiltų. Eglių vainikėlis slepia šukę vakarinėje miško dalyje.","West to the lake, east to the workshop. Both lead to the bridges. Look for a shard behind the singing trees in the west.");
        Directions("hunter",2,21,"Prie upelio ieškok medžiotojų namų. Rytinis aplinkkelis veda prie perskilusio akmens.","Find the hunters by the brook. The eastern loop leads to the split stone.");
        Mark(4,0,53); Mark(11,17.75f,36); Mark(15,-13,43);
        Shard("fox-track",-13,48.6f);
        foreach(int s in new[]{-1,1}) Prop("Aurora quartz",-13+s*4.4f,48,.65f);
        Drift(-2,38);
        PlacePath(6); PlacePath(7);
        End();
    }

    static void PlacePath(int i)
    {
        var t=Group("Trail wash");
        Render(t,ForestPath(i),root.name+" wash "+root.childCount);
    }

    internal static StorybookMesh ForestPath(int index)
    {
        var mesh=new StorybookMesh();
        // Keep the crossing above the brook and offset intersecting trails to avoid depth ties.
        bool brook=index==4;
        float height=brook?.007f:.012f+.0035f*index;
        void Bend(float width,params (float x,float z)[] points)
        {
            Vector3 Node(int i)
            {
                var point=points[Clamp(i,0,points.Length-1)];
                return P(point.x,height,point.z);
            }
            Vector3[] prev=new Vector3[5], row=new Vector3[5];
            var rim=new Color(.83f,.89f,1);
            var centre=new Color(.72f,.81f,.94f);
            var dyes=brook ? new[]{new Color(1.47f,1.27f,1.26f),White,new Color(.89f,.91f,1),White,new Color(1.47f,1.27f,1.26f)}
                : new[]{rim,centre,new Color(.78f,.86f,1),centre,rim};
            for(int j=0;j<points.Length-1;j++)
            {
                var a=Node(j); var d=Node(j+1);
                var b=a+(d-Node(j-1))/6;
                var c=d-(Node(j+2)-a)/6;
                int count=Max(4,CeilToInt(Vector3.Distance(a,d)*.89f));
                for(int k=j==0?0:1;k<=count;k++)
                {
                    float t=(float)k/count,u=1-t;
                    var point=u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d;
                    var tangent=u*u*(b-a)+2*u*t*(c-b)+t*t*(d-c);
                    var side=Vector3.Cross(Vector3.up,tangent.normalized);
                    float depth=Min(j+t,points.Length-1-j-t);
                    float taper=brook?1:SmoothStep(.27f,1,Clamp01(depth*2.7f));
                    for(int i=0;i<row.Length;i++)
                    {
                        float uneven=PerlinNoise(point.x*.71f+100,point.z*.58f+13*i)-.5f;
                        float x=(i-2)*.25f;
                        row[i]=point+side*(width*taper*(x+uneven*(Abs(x)>.3f?.22f:.09f)));
                        if(i==0 || j+k==0) continue;
                        mesh.Face(brook?ice:snow,Vector3.up,White,prev[i-1],prev[i],row[i],row[i-1]);
                        mesh.PaintLast(dyes[i-1],dyes[i],dyes[i],dyes[i-1]);
                    }
                    (prev,row)=(row,prev);
                }
            }
        }
        switch(index)
        {
            case 0: case 1:
                int s=index==0?-1:1;
                Bend(2.8f,(0,53),(s*10,55),(s*18,53),(s*26,60)); break;
            case 2: Bend(2.86f,(1,18),(3,24),(0,30),(-3,35),(-2,40),(2,46),(0,53)); break;
            case 3: Bend(2,(-2,35),(-9,33),(-15,36),(-15,43)); break;
            case 4: Bend(2.5f,(-42,26),(-26,27),(-20,21),(-12,20),(-7,20.5f),(0,26),(16,25),(36,19)); break;
            case 5: Bend(2,(1,30),(10,32),(17,39),(11,48),(3,53)); break;
            case 6: Bend(2.15f,(-15.3f,20.9f),(-15.5f,28),(-16,32.8f)); break;
            case 7: Bend(1.7f,(-15.3f,24),(-9,22.7f),(-4,25),(2,25)); break;
            case 8: Bend(2.58f,(-13,43.6f),(-13,47.6f),(-15.9f,48.65f),(-19.1f,48.3f),
                (-23.6f,45.55f),(-28.5f,44.5f),(-32,45),(-34,48.7f),(-34,54),(-34,58),(-36,62.8f)); break;
            default: throw new ArgumentOutOfRangeException(nameof(index));
        }
        return mesh;
    }
}
