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
    // Additive art layer, independent of the region bake and all quest identifiers.
    [MenuItem("TECHIN/World/Refresh the bell gardens")]
    static void Gardens()
    {
        if(EditorApplication.isPlaying || EditorSceneManager.GetActiveScene().isDirty ||
            EditorSceneManager.GetActiveScene().path!=Scene)
            throw new InvalidOperationException("Open a saved MainWorld scene outside Play Mode.");
        var route=Object.FindAnyObjectByType<WorldRoute>();
        if(route.bells!=null && route.bells.Length==3 && route.bells[0])
            Object.DestroyImmediate(route.bells[0].parent.gameObject);
        Decorate(route);
        EditorSceneManager.MarkSceneDirty(route.gameObject.scene);
        EditorSceneManager.SaveScene(route.gameObject.scene);
        AssetDatabase.SaveAssets();
    }
    static void Decorate(WorldRoute route)
    {
        Model("Pilgrim bell",b=>{
            Vector3 U(float h)=>Vector3.up*h;
            Vector3[] Tier(float y,float r)=>Ring(U(y),r,r,8,PI/8);
            b.Loft(rock,new[]{Tier(0,1.14f),Tier(.2f,1.03f),Tier(.33f,.92f)},White);
            b.Loft(gold,new[]{Tier(.33f,.95f),Tier(.39f,.94f)},White);
            b.Loft(snow,new[]{Tier(.39f,.89f),Tier(.44f,.83f)},White);
            foreach(int s in new[]{-1,1})
            {
                b.Beam(bark,P(s*.72f,.28f,0),P(s*.79f,2.77f,0),.14f,.095f);
                for(int j=0;j<3;j++)
                {
                    float y=.52f+1.01f*j;
                    b.Beam(gold,P(s*.76f,y,0),P(s*.76f,y+.1f,0),.158f,.149f);
                }
                b.Beam(red,P(s*.79f,2.72f,0),P(s*1.04f,1.59f,0),.083f,.028f,4);
                b.Beam(gold,P(s*1.04f,1.7f,0),P(s*1.04f,1.53f,0),.075f,.01f,4);
            }
            b.Loft(pine,new[]{Tier(2.6f,1.34f),Tier(2.95f,.61f),Tier(3.55f,.08f)},White);
            b.Loft(snow,new[]{Tier(2.73f,1.27f),Tier(3.07f,.6f),Tier(3.65f,.08f)},White);
            b.Beam(gold,U(3.5f),U(4),.15f,.01f,5);
            b.Beam(bark,U(2.05f),U(2.76f),.055f,.066f);
            b.Loft(gold,new[]{Tier(1.15f,.57f),Tier(1.35f,.4f),Tier(1.99f,.29f),Tier(2.15f,.09f)},White,.26f);
            b.Loft(glow,new[]{Tier(1.1f,.57f),Tier(1.2f,.56f)},White);
            b.Beam(gold,U(.86f),U(1.23f),.126f,.07f);
            b.Beam(glow,U(.79f),U(.96f),.065f,.13f);
        });
        Model("Candle reed",b=>{
            for(int i=0;i<9;i++)
            {
                float a=i*2.39f, h=.18f+.36f*(.5f+.5f*Cos(i*7));
                var d=P(Cos(a),0,Sin(a));
                var t=d*.37f+P(0,h,0);
                b.Beam(i%2==0?pine:bark,d*.12f,t,.026f,.009f,3);
                b.Beam(i%4==0?glow:red,t,t+P(0,.085f,0),.041f,.029f,5);
            }
        });
        Begin("Chapel paths");
        route.bells=new Transform[3];
        int i=0;
        foreach(var p in new[]{At(-16,34),At(-33,94),At(38,86)})
        {
            var bell=Prop("Pilgrim bell",p.x,p.z,1,29);
            route.bells[i++]=bell;
            Solid(bell,P(0,1.32f,0),P(1.42f,2.64f,.52f));
            var halo=Group("Resonance",p.x,p.z,1.5f);
            LightAt(halo,new Color(.34f,.93f,1),2,5);
            halo.SetParent(bell,true);
            for(int j=0;j<9;j++)
            {
                var a=j*.49f-.37f;
                float x=p.x+2.35f*Cos(a),z=p.z+2.35f*Sin(a);
                Prop("Candle reed",x,z,1.33f,j*47);
                if(j%2==0) Prop("Wind pillow",x,z,.54f,j*14);
            }
        }
        // Paired tufts trace the route. Gaps are left at intersections.
        foreach(var line in new[]{new[]{(0,-10),(0,-5),(-1,0),(0,7),(0,13),(1,18),(3,24),(0,30),(-3,35),(-2,40),(2,46),(0,53)},
            new[]{(-2,35),(-9,33),(-15,36)},new[]{(0,53),(-10,55),(-18,53),(-26,60),(-37,63),(-44,73),(-44,87),(-33,94)},
            new[]{(0,53),(10,55),(18,53),(26,60),(21,66),(28,72),(29,85),(38,86)},
            new[]{(-17,102),(-9,106),(-8,111)},new[]{(17,102),(9,106),(8,111)},
            new[]{(-8,132),(0,138),(0,143)},new[]{(0,165),(8,167),(11,171),(0,176)}})
        {
            for(int j=1;j<line.Length;j++)
            {
                var a=At(line[j-1].Item1,line[j-1].Item2);
                var d=At(line[j].Item1,line[j].Item2)-a;
                var side=Vector3.Cross(Vector3.up,d.normalized);
                for(float f=.37f; f<d.magnitude;f+=1.36f+.48f*Sin(f*5+j))
                {
                    var p=a+d.normalized*f+side*(Sin(f*8+j)<0?-1:1)*(1.8f+.44f*Cos(f*6));
                    Prop("Candle reed",p.x,p.z,.8f+.28f*Cos(p.z*3),p.z*79);
                    if(Cos(p.x*3)>.46f) Prop("Wind pillow",p.x+.27f,p.z,.42f+.18f*Sin(f),f*45);
                }
            }
        }
        End();
    }
}
