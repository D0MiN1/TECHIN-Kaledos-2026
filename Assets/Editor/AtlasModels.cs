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
    internal static void CarveSign(StorybookMesh b)
    {
        b.Beam(bark,Vector3.zero,P(0,2.38f,0),.128f,.09f,8);
        foreach(float y in new[]{.12f,.46f,1.04f,2.22f})
            b.Beam(gold,P(0,y,0),P(0,y+.045f,0),.134f,.136f,8);
        b.Beam(bark,P(0,2.28f,0),P(0,2.53f,0),.209f,.037f,8);
        foreach(int s in new[]{-1,1})
        {
            var paint=s<0?ice:red;
            float y=1.617f+s*.245f;
            Vector3 At(float x,float h,float z)=>P(x*s,y+h+x*.048f,z);
            // Carved boards with dark end grain and a thin ridge of snow.
            var board=new[]{At(-.24f,.128f,0),At(1.02f,.173f,0),At(1.255f,.02f,0),
                            At(1.02f,-.163f,0),At(-.24f,-.143f,0)};
            for(int j=0;j<board.Length;j++)
            {
                var a=board[j]; var c=board[(j+1)%board.Length];
                var edge=Vector3.forward*.082f;
                b.Face(bark,Vector3.Cross(c-a,Vector3.forward)*s,White,a-edge,a+edge,c+edge,c-edge);
            }
            foreach(int face in new[]{-1,1})
            {
                var n=Vector3.forward*face;
                b.Face(paint,n,White,Array.ConvertAll(board,p=>p+n*.082f));
                b.Beam(gold,At(-.18f,-.102f,.086f*face),At(1,-.123f,.086f*face),.012f,.012f,4);
                b.Beam(bark,At(0,0,.082f*face),At(0,0,.117f*face),.059f,.049f,8);
                b.Beam(gold,At(0,0,.117f*face),At(0,0,.13f*face),.034f,.028f,6);
                foreach(float x in new[]{.785f,.979f})
                foreach(int dir in new[]{-1,1})
                    b.Beam(gold,At(x,dir*.088f,.092f*face),At(x+.113f,0,.092f*face),.012f,.027f,5);
            }
            b.Beam(snow,At(-.232f,.133f,0),At(.51f,.179f,0),.064f,.098f,7);
            b.Beam(snow,At(.51f,.179f,0),At(1.047f,.168f,0),.098f,.034f,7);
            b.Beam(glow,At(.398f,0,-.089f),At(.398f,0,-.096f),.087f,.08f,4);
        }
        b.Beam(snow,P(0,2.319f,0),P(0,2.581f,0),.218f,.03f,8);
    }

    static void Models()
    {
        Model("Hearth room",b=>{
            for(int i=0;i<12;i++)
                b.Box(i%3==0?bark:wood,P((i-5.5f)*.32f,.242f,0),P(.316f,.025f,3.04f));
            b.Box(red,P(0,.27f,-.2f),P(1.6f,.03f,1.9f));
            foreach(int s in new[]{-1,1})
            {
                b.Box(bark,P(1.93f*s,.65f,0),P(.16f,1.3f,3));
                b.Box(gold,P(.72f*s,.29f,-.2f),P(.06f,.01f,1.8f));
            }
            b.Box(bark,P(0,.65f,1.45f),P(4,1.3f,.14f));
            b.Box(wood,P(-1.38f,.46f,1.09f),P(.82f,.41f,.59f));
            b.Box(snow,P(-1.38f,.7f,1.09f),P(.87f,.1f,.62f));
        });
        Model("Trail vane",CarveSign);
        foreach(bool cave in new[]{true,false})
        Model(cave?"Cavern basalt":"Basalt crown",b=>{
            Vector3[] Layer(float y,float r,float dx)
            {
                var a=Ring(P(dx,y,0),r,r*.91f,9,.24f);
                for(int i=0;i<9;i++) a[i]+=P(.12f*Sin(i*3),.06f*Cos(i*5),.09f*Sin(i*4));
                return a;
            }
            var rim=Layer(.81f,.81f,.09f);
            b.Loft(rock,new[]{Layer(-.18f,1.12f,0),Layer(.43f,1,0),rim},cave?new Color(.44f,.67f,.81f):White,.29f);
            b.Loft(cave?ice:snow,new[]{rim,Layer(.92f,.85f,.09f),Layer(1,.5f,.14f)},cave?new Color(.47f,.73f,.78f):White);
        },P(1.63f,.96f,1.55f));
        foreach(bool green in new[]{true,false})
            Model(green?"Aurora quartz":"Rime quartz",b=>{
                for(int i=-1;i<2;i++)
                {
                    float h=i==0?2.45f:1.55f+i*.21f;
                    b.Loft(green?magic:ice,new[]{Ring(P(i*.3f,-.2f,0),.32f,.28f,5),
                        Ring(P(i*.65f,h*.8f,i*.18f),.26f,.25f,5),Ring(P(i*.76f,h,i*.2f),.02f,.02f,5)},White,.35f);
                }
            });
        Model("Ribbon parcel",b=>{
            b.Box(red,P(0,.27f,0),P(.76f,.54f,.68f));
            b.Box(gold,P(0,.28f,0),P(.15f,.57f,.7f)); b.Box(gold,P(0,.28f,0),P(.78f,.57f,.13f));
            foreach(int s in new[]{-1,1}) b.Beam(gold,P(0,.59f,0),P(.19f*s,.74f,0),.04f,.11f);
        });
        Model("Log cache",b=>{
            for(int j=0;j<3;j++) for(int i=0;i<3-j;i++)
            {
                float x=(i-1+j*.5f)*.39f,y=.19f+j*.32f;
                b.Beam(bark,P(x,y,-.55f),P(x,y,.6f),.2f,.19f,9);
                b.Beam(wood,P(x,y,-.56f),P(x,y,-.58f),.16f,.16f,9);
            }
        });
        Model("Post",b=>{
            b.Beam(bark,Vector3.zero,P(0,1.3f,0),.12f,.09f);
            b.Box(red,P(0,1.21f,0),P(.91f,.65f,.4f)); b.Box(snow,P(0,1.57f,0),P(1,.1f,.47f));
            b.Box(snow,P(0,1.22f,-.22f),P(.62f,.35f,.04f));
            b.Beam(gold,P(0,1.2f,-.25f),P(0,1.2f,-.29f),.1f,.1f);
        });
        Model("Clockwork",b=>{
            b.Beam(bark,Vector3.zero,P(0,.85f,0),.5f,.37f,8);
            b.Beam(gold,P(0,1.1f,0),P(0,1.1f,-.24f),.68f,.65f,16);
            b.Beam(rock,P(0,1.1f,-.25f),P(0,1.1f,-.28f),.5f,.5f,16);
            for(int i=0;i<12;i++)
            {
                var dir=P(Sin(i*PI/6),Cos(i*PI/6),0);
                b.Beam(wood,P(0,1.1f,0)+dir*.59f,P(0,1.1f,0)+dir*.81f,.11f,.095f,4);
                b.Beam(glow,P(0,1.1f,-.31f)+dir*.35f,P(0,1.1f,-.31f)+dir*.43f,.023f,.023f);
            }
            b.Beam(gold,P(0,1.1f,-.32f),P(-.2f,1.42f,-.32f),.055f,.025f);
        });
        Model("Post rider",b=>{
            foreach(int s in new[]{-1,1})
            {
                b.Beam(bark,P(.16f*s,0,0),P(.16f*s,.6f,0),.12f,.1f);
                b.Beam(red,P(.32f*s,1,0),P(.43f*s,.59f,-.15f),.13f,.1f);
                b.Box(bark,P(.08f*s,1.43f,-.23f),P(.05f,.06f,.05f));
            }
            b.Beam(red,P(0,.42f,0),P(0,1.22f,0),.41f,.25f,10);
            b.Beam(gold,P(0,1.12f,0),P(0,1.25f,0),.34f,.31f,10);
            b.Beam(wood,P(0,1.23f,0),P(0,1.62f,0),.24f,.27f,9);
            b.Beam(red,P(0,1.54f,0),P(.2f,2,0),.33f,.04f,9);
            b.Beam(snow,P(0,1.52f,0),P(0,1.63f,0),.34f,.33f,9);
            b.Box(bark,P(.24f,.75f,-.29f),P(.41f,.35f,.19f));
        });
        Model("Solstice arch",b=>{
            foreach(int s in new[]{-1,1})
            {
                var foot=P(s*2,0,0); var end=foot+Vector3.up*3.4f;
                b.Beam(rock,foot,end,.48f,.33f,7);
                b.Beam(gold,end-Vector3.up*.45f,end-Vector3.up*.32f,.42f,.42f,7);
                b.Beam(rock,end,P(0,4.35f,0),.38f,.34f,6);
                b.Beam(snow,end+Vector3.up*.3f,P(0,4.65f,0),.29f,.22f,6);
            }
            for(int i=0;i<8;i++)
            {
                var v=P(Sin(i*PI/4),Cos(i*PI/4),0);
                b.Beam(gold,P(0,3.8f,-.41f),P(0,3.8f,-.41f)+v*(i%2==0?.86f:.54f),.21f,.01f,4);
            }
        });
        Model("Bell tower",b=>{
            for(int j=0;j<3;j++)
            {
                float y=j*2.35f,r=2.2f-j*.47f;
                Vector3[] Tier(float dy,float width)=>Ring(P(0,y+dy,0),width,width,8,PI/8);
                b.Loft(j==0?bark:red,new[]{Tier(0,r*.78f),Tier(1.9f,r*.73f)},White);
                for(int i=0;i<8;i++)
                {
                    var v=P(Sin(i*PI/4),0,Cos(i*PI/4));
                    b.Beam(glow,v*r*.7f+P(0,y+.54f,0),v*r*.7f+P(0,y+1.42f,0),.21f,.18f);
                }
                b.Loft(pine,new[]{Tier(1.75f,r),Tier(2.42f,r*.61f)},White);
                b.Loft(snow,new[]{Tier(1.99f,r*.96f),Tier(j==2?3.9f:2.52f,j==2?.09f:r*.57f)},White);
            }
            b.Beam(gold,P(0,8.35f,0),P(0,9.3f,0),.16f,.02f);
        },P(2.85f,6,2.85f));
        Model("Portcullis",b=>{
            for(int i=-4;i<=4;i++) b.Beam(bark,P(.54f*i,0,0),P(.54f*i,2.8f+.17f*Cos(i),0),.22f,.13f,5);
            for(int i=0;i<2;i++) b.Box(wood,P(0,.6f+i*1.6f,0),P(5,.24f,.53f));
            b.Box(snow,P(0,2.96f,0),P(5,.25f,.53f));
        },P(5,3,.48f));
        Model("Embers",b=>{
            for(int i=0;i<8;i++)
            {
                var v=P(Cos(i*PI/4),0,Sin(i*PI/4));
                b.Beam(glow,v*.29f,v*.17f+Vector3.up*(.57f+.31f*Sin(i*4)),.15f,.01f);
            }
        });
    }
}
