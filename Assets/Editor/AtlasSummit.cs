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
    static void Summit()
    {
        Begin("06 Observatory");
        Floor(0,150,110,12,new Color(.61f,.72f,.98f));
        Floor(0,167,110,22,new Color(.7f,.73f,.98f));
        foreach(int s in new[]{-1,1})
        {
            Ridge(22*s,144,178,6);
            Ridge(7*s,146,162,4);
            Rim(162,s<0?-22:5.8f,s<0?-4:24,5);
            Grove(15*s,151,3,7);
            Prop("Rime quartz",4*s,156,1.3f);
            Prop("Rime quartz",16*s,166,1.8f);
            if(s<0) Arch(-11,170);
            else Arch(13.63f,168.67f,-17);
            Lamp(3*s,165);
            Road(2,snow,(0,165),(8*s,167),(11*s,171),(0,176));
        }
        Road(3,snow,(0,144),(0,156),(0,165));
        Mark(12,0,162);
        Drift(-1,158); Shard("north",-11,172);
        Prop("Bell tower",-16,174,.85f,-15);
        Hut(12,174,1.31f,-17);
        Camp("Summit brazier",9,169,true);
        Cache("medkit",11,170);
        // Keep the original pickup ID for existing saves.
        Cache("matches",14.7f,170.35f,4,"matches.06 Observatory.130.1700");
        var ruins=new StorybookMesh();
        for(int i=0;i<11;i++)
        {
            if(i==3 || i==9) continue; // Leave the central processional route clear.
            float a=i*PI/6;
            var p=At(6*Cos(a),170+4*Sin(a));
            float h=1.85f+.93f*Cos(i*17);
            ruins.Beam(rock,p,p+Vector3.up*h,.55f,.39f,7);
            ruins.Beam(gold,p+Vector3.up*(h-.28f),p+Vector3.up*(h-.17f),.46f,.46f,7);
            ruins.Beam(snow,p+Vector3.up*h,p+Vector3.up*(h+.17f),.49f,.41f,7);
            Solid(root,p+Vector3.up*h/2,P(.79f,h,.79f));
        }
        Render(Group("Fallen orrery"),ruins,"Meridian pillars");
        Arch(0,176);
        End();
    }
}
