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
    internal static void CarveBell(StorybookMesh b)
    {
        // Eight sides to the foot, eight hammered leaves to the bell and a split sun on the gable.
        Vector3[] Tier(float y,float r,int n=16)=>Ring(P(0,y,0),r,r,n,PI/n);
        b.Loft(rock,new[]{Tier(-.07f,1.14f,8),Tier(.14f,1.12f,8),Tier(.27f,.98f,8)},White);
        b.Loft(gold,new[]{Tier(.16f,1.108f,8),Tier(.205f,1.074f,8)},White);
        b.Loft(snow,new[]{Tier(.249f,1.045f,8),Tier(.32f,.98f,8),Tier(.36f,.84f,8)},White);
        foreach(int s in new[]{-1,1})
        {
            float x=s*.775f;
            b.Box(bark,P(x,1.47f,0),P(.19f,2.52f,.235f));
            b.Box(red,P(x,1.41f,-.121f),P(.148f,2.18f,.035f));
            b.Box(pine,P(x,.51f,0),P(.266f,.38f,.285f));
            foreach(float y in new[]{.38f,.7f,1.98f,2.41f})
                b.Box(gold,P(x,y,0),P(.27f,.052f,.298f));
            b.Beam(bark,P(x,1.94f,0),P(.4f*s,2.52f,0),.076f,.084f,6);
            b.Beam(bark,P(x,2.08f,0),P(1.13f*s,2.54f,0),.06f,.063f,6);
            for(int j=0;j<5;j++)
            {
                float y=.87f+j*.225f;
                foreach(int side in new[]{-1,1})
                    b.Beam(gold,P(x,y,-.145f),P(x+side*.07f,y+.09f,-.145f),.014f,.012f,4);
            }
            // Folded, notched streaming ribbons, attached at the corner pins.
            var a=P(s*.88f,2.58f,-.16f);
            var mid=P(s*1.04f,2.1f,-.05f);
            var tail=P(s*1.21f,1.55f,-.13f);
            var w=P(.093f,0,0);
            b.Face(red,Vector3.back,White,a-w,mid-w,mid+w,a+w);
            b.Face(red,Vector3.back,White,mid-w,tail-w,tail+w,mid+w);
            b.Face(red,Vector3.back,White,tail-w,tail-w-Vector3.up*.21f,tail);
            b.Face(red,Vector3.back,White,tail+w,tail+w-Vector3.up*.21f,tail);
            b.Beam(gold,tail-w,tail+w,.018f,.018f);
        }
        // The small brass pin remains visible when the bell key is taken.
        b.Beam(gold,P(.775f,1.98f,-.13f),P(.775f,1.98f,-.281f),.039f,.04f,8);
        b.Beam(bark,P(.775f,1.98f,-.272f),P(.775f,1.98f,-.304f),.057f,.052f,8);
        b.Beam(gold,P(.775f,1.98f,-.304f),P(.775f,1.98f,-.331f),.044f,.017f,6);
        b.Box(bark,P(0,2.53f,0),P(2.45f,.21f,.31f));
        b.Box(red,P(0,2.59f,-.17f),P(2.38f,.15f,.055f));
        for(int i=-5;i<=5;i++)
        {
            float x=i*.18f;
            b.Beam(gold,P(x,2.58f,-.192f),P(x,2.58f,-.211f),.046f,.042f,4);
        }
        Vector3 Roof(int side,float u,float z)=>P(side*1.31f*u,3.54f-1.42f*u+.57f*u*u+.035f*z,z);
        foreach(int s in new[]{-1,1})
        {
            for(int j=0;j<7;j++)
            {
                float u=j/7f,v=(j+1)/7f;
                var a=Roof(s,u,-.64f);var c=Roof(s,v,-.64f);
                var e=Roof(s,u,.64f);var d=Roof(s,v,.64f);
                var up=Vector3.up*(.14f+.026f*Sin(j*1.5f));
                var end=Vector3.up*(.14f+.026f*Sin((j+1)*1.5f));
                b.Face(snow,Vector3.up,White,a+up,e+up,d+end,c+end);
                b.Face(pine,Vector3.down,White,a,c,d,e);
                b.Face(snow,Vector3.back,White,a,c,c+end,a+up);
                b.Face(snow,Vector3.forward,White,e,d,d+end,e+up);
                if(j==6) b.Face(snow,Vector3.right*s,White,c,d,d+end,c+end);
                b.Beam(red,a,c,.088f,.084f,8);
                b.Beam(gold,a+P(0,-.055f,-.067f),c+P(0,-.055f,-.067f),.017f,.017f,5);
                b.Face(pine,Vector3.back,White,P(a.x,2.56f,-.12f),a+P(0,0,.52f),c+P(0,0,.52f),P(c.x,2.56f,-.12f));
            }
        }
        var rose=P(0,2.955f,-.224f);
        b.Beam(bark,rose,rose+Vector3.back*.05f,.285f,.289f,16);
        rose+=Vector3.back*.064f;
        for(int i=0;i<8;i++)
        {
            var dir=P(Cos(i*PI/4),Sin(i*PI/4),0);
            var cross=P(-dir.y,dir.x,0)*.05f;
            b.Face(gold,Vector3.back,White,rose,rose+dir*.112f+cross,rose+dir*(i%2==0?.255f:.193f),rose+dir*.112f-cross);
        }
        b.Beam(glow,rose,rose+Vector3.back*.05f,.068f,.047f,8);
        b.Beam(bark,P(0,2.15f,0),P(0,2.6f,0),.066f,.07f);
        b.Loft(gold,new[]{Tier(1.16f,.57f),Tier(1.24f,.56f),Tier(1.32f,.46f),Tier(1.52f,.355f),
            Tier(1.92f,.304f),Tier(2.07f,.257f),Tier(2.16f,.1f)},White,.14f);
        b.Loft(bark,new[]{Tier(1.14f,.5f),Tier(1.166f,.534f)},White);
        foreach(var band in new[]{(1.17f,.586f),(1.32f,.482f),(1.86f,.329f),(1.96f,.32f),(2.14f,.18f)})
            b.Loft(gold,new[]{Tier(band.Item1,band.Item2),Tier(band.Item1+.038f,band.Item2)},White);
        for(int j=0;j<16;j++)
        {
            float a=j*PI/8;
            var d=P(Cos(a),0,Sin(a));
            var w=P(-d.z,0,d.x)*.047f;
            var p=d*.35f+Vector3.up*1.62f;
            b.Face(j%2==0?bark:red,d,White,p-w,p+P(0,.141f,0)-d*.018f,p+w,p-P(0,.141f,0)+d*.028f);
        }
        b.Beam(gold,P(0,.83f,0),P(0,1.23f,0),.06f,.056f);
        b.Loft(glow,new[]{Tier(.775f,.065f,8),Tier(.865f,.118f,8),Tier(.964f,.06f,8)},White);
    }

    internal static void CarveReed(StorybookMesh b)
    {
        for(int i=0;i<7;i++)
        {
            float a=i*2.39f, h=.37f+.16f*Cos(i*7);
            var d=P(Cos(a),0,Sin(a));
            var side=P(-d.z,0,d.x)*.052f;
            var basePoint=d*.128f;
            var tip=d*(.44f-h*.34f)+P(0,h,0);
            b.Beam(i%2==0?pine:bark,basePoint,tip,.018f,.009f,3);
            b.Shell(i%3==0?glow:red,new[]{(Ring(tip,.037f,.037f,5),White)},
                tip-P(0,.039f,0),tip+P(0,.084f,0));
            var mid=basePoint+d*.17f+Vector3.up*.179f;
            var end=mid+d*.176f+Vector3.up*.037f;
            b.Face(pine,Vector3.up,White,basePoint,mid-side,end,mid+side);
            b.Face(pine,Vector3.down,White,basePoint,mid-side,end,mid+side);
        }
    }

    static void Decorate(WorldRoute route)
    {
        Model("Pilgrim bell",CarveBell);
        Model("Candle reed",CarveReed);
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
