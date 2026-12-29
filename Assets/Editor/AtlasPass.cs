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
    const float RiftFloor=-10;
    static float RiftInset(float column)=>2+Sin(column);

    static StorybookMesh RiftMesh(bool placeQuartz)
    {
        var ravine=new StorybookMesh();
        for(int i=-18;i<18;i++)
        {
            float x=i*3;
            foreach(int s in new[]{-1,1})
            {
                float z=120+s*8,top=s>0?6:0;
                Vector3 Lip(int n)=>P(n*3,top-.03f,z);
                Vector3 Bed(int n)=>P(n*3,RiftFloor-1,z-s*RiftInset(n));
                ravine.Face(rock,Vector3.back*s,White,Lip(i),Lip(i+1),Bed(i+1),Bed(i));
                ravine.PaintLast(White,new Color(.85f,.85f,.95f),new Color(.25f,.31f,.52f),new Color(.18f,.21f,.31f));
                if(placeQuartz && i%2==0) Prop("Rime quartz",x,z-s*1.43f,1.53f+.52f*Sin(x),x*19,top-Height(z-s*1.43f)-4);
            }
            ravine.Face(ice,Vector3.up,new Color(.25f,.37f,.55f),P(x,RiftFloor,111),P(x+3,RiftFloor,111),P(x+3,RiftFloor,129),P(x,RiftFloor,129));
        }
        return ravine;
    }

    static void Pass()
    {
        Begin("05 Shattered Pass");
        Floor(0,107,110,10,new Color(.81f,.81f,.96f));
        Floor(0,136,110,16,new Color(.66f,.69f,.92f));
        var ravine=RiftMesh(true);
        Render(Group("Rift"),ravine,"Basalt rift");
        WinterFinish.FinishRift();
        Rim(108,-53,-23); Rim(108,24,54);
        Rim(111,-52,-12,4); Rim(111,11,53,4);
        Rim(111,-4,4,3);
        Rim(129,-51,-12); Rim(129,12,53);
        Rim(129,-4,4,3);
        foreach(int s in new[]{-1,1})
        {
            Ridge(47*s,102,111,6); Ridge(25*s,130,144,6);
            Grove(32*s,104,4,9); Grove(17*s,136,6,13);
            Road(2.6f,snow,(17*s,102),(9*s,106),(8*s,112));
            Road(3,snow,(8*s,128),(6*s,133),(0,138),(0,144));
            Lamp(10*s,110); Lamp(10*s,131);
            float x=8*s,w=s<0?3.9f:2.9f;
            Floor(x,120,w,16,White,s<0?wood:ice);
            var b=new StorybookMesh();
            Transform model=Group(s<0?"Cable bridge":"Glacial spine",x,120);
            model.rotation=Quaternion.Euler(-Atan2(6,16)*Rad2Deg,0,0);
            float half=Sqrt(73);
            for(int j=0;j<24;j++)
            {
                float z=(j-11.5f)*half/12;
                if(s<0) b.Box(j%3==0?bark:wood,P(0,.01f,z),P(w+.14f*Sin(j),.068f,.66f));
                else b.Face(snow,Vector3.up,White,P(-w/2,.02f,z),P(.55f,.02f,z+.26f),P(-w/2,.02f,z+.09f));
                if(j%3!=0) continue;
                foreach(int side in new[]{-1,1})
                {
                    Vector3 p=P(side*w*.48f,0,z);
                    b.Beam(s<0?bark:ice,p,p+Vector3.up, .12f,.09f);
                    b.Beam(s<0?wood:snow,p+Vector3.up,p+P(0,1,half/4),.065f,.065f);
                }
            }
            Render(model,b,s<0?"Larch suspension":"Ice balustrade");
            foreach(int side in new[]{-1,1}) Solid(model,P(side*w*.49f,.5f,0),P(.15f,1,half*2));
            for(int i=0;i<8;i++) Crag(s*(16+i*4),119+3*Sin(i),3,5+i%5,3);
        }
        Directions("bridges",1,106,"Kairėje medinis tiltas, dešinėje – užrakintas ledo takas. Vartus atidaro miestelio raktas. Viršuje – keltuvas namo.","Timber bridge to the left. The village key opens the ice route to the right. Ride the lift home from the far side.");
        Prop("Portcullis",8,111).name="Pass shutter";
        Prop("Aurora quartz",10,111,.59f);
        Shard("deep-snow",-13,134);
        Shard("moon",13,134);
        Mark(8,0,137); Drift(-7,134); Camp("Relay",7,139,true);
        Cache("medkit",4,141);
        Prop("Clockwork",-8,140).name="Upper lift"; Arch(-8,141);
        IcicleAuthoring.Install(root);
        root.Find("Icicle ledges/forest-ledge").position=At(-8,108);
        root.Find("Icicle ledges/split-stone-ledge").position=At(8,108);
        End();
    }
}
