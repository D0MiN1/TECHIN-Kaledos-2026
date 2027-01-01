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
    static void Lair()
    {
        Begin("07 Hollow Aurora");
        Floor(0,204,110,52,new Color(.41f,.59f,.69f),rock);
        Rim(180,-34,-6,6); Rim(180,7,34,6);
        Rim(222,-34,36,6);
        foreach(int s in new[]{-1,1})
        {
            Ridge(s*21,178,225,7);
            Ridge(s*7,180,194,5);
            Ridge(s*14,201,216,5);
            for(int i=0;i<7;i++)
            {
                float z=181+i*6,x=s*(z<194?4:i==3?10.85f:11+Sin(z)*2);
                Prop(i%2==0?"Aurora quartz":"Rime quartz",x,z,1.15f+.55f*Cos(i),i*17);
                if(i%2==0) LightAt(Group("Aurora",x,z,1.8f),new Color(.14f,1,.49f),5,7);
            }
            Road(2.4f,ice,(0,193),(s*6,198),(s*6,205),(0,211));
        }
        Road(3,ice,(0,179),(0,190),(0,194));
        Road(3,ice,(0,211),(0,219));
        Directions("cave",-2,181,"Žibintą rasi miestelio aikštėje prie šiaurinio tako. Grįžus prie olos jis įsižiebs 8 sekundėms. Už arkos sek aukso kibirkštimis.","Find the lantern on the north path in the village square. It lights for 8 seconds at the cave. Follow the gold sparks beyond the arch.");
        var geode=new StorybookMesh();
        for(int i=0;i<23;i++)
        {
            float a=i*PI/22;
            var p=At(8*Cos(a),216+4*Sin(a));
            float h=1.2f+.8f*Sin(i*13)+2.2f*Sin(a);
            geode.Beam(i%3==0?magic:ice,p,p+P(Cos(a)*.69f,h,.3f),.48f,.012f,5);
        }
        Render(Group("Crown of the hollow"),geode,"Geode fan");
        Mark(10,0,187); Mark(9,0,198); Mark(14,0,211);
        Crag(-6,201,2.1f,4,2.6f); Crag(6,203,2.5f,5,2);
        Prop("Aurora quartz",-10.65f,197.7f,.68f);
        Shard("hearth",-10,204);

        Arch(0,219);
        Node(Prop("Clockwork",0,217,1.43f),"beacon",SupplyKind.Beacon);
        LightAt(Group("Last light",0,217,2),new Color(1,.68f,.19f),8,7);
        BeaconRocks();
        End();
    }

    static void BeaconRocks()
    {
        // Leave lanes on either side of the impact marks, without a wide empty bypass.
        foreach(int s in new[]{-1,1})
        {
            Crag(s*8.6f,210,4.6f,5.4f,3.8f);
            Crag(s*7.7f,214,3.8f,3.8f,3.2f);
        }
    }
}
