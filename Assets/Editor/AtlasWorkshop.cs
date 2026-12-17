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
    static void Workshop()
    {
        Begin("04 Clockmakers Court");
        Floor(27.5f,81,55,42,new Color(.95f,.71f,.64f));
        Ridge(48,60,103); Ridge(2,61,100,6);
        Road(3.1f,snow,(26,60),(21,66),(28,72),(29,85),(25,96),(17,102));
        Road(2.2f,snow,(22,65),(11,74),(10,87),(18,97));
        Grove(10,65,4,10); Grove(41,63,4,10); Grove(42,95,4,8);
        Hut(36,71,1.65f,-14); Hut(40,81,1.37f,15); Hut(14,86,1.33f,22);
        Prop("Bell tower",33,89,1.2f,8);
        Prop("Bell tower",40,70,.83f,18);
        var forge=new StorybookMesh();
        for(int i=0;i<3;i++)
        {
            var p=P(35+i*2,0,74);
            forge.Beam(rock,p,p+Vector3.up*(6+i),.64f,.41f,8);
            for(int j=0;j<3;j++)
            {
                var cap=p+Vector3.up*(5+i+j*.49f);
                forge.Beam(j==2?snow:gold,cap,cap+Vector3.up*.17f,.52f,.52f,8);
            }
            Solid(root,p+Vector3.up*3,P(1,6,1));
        }
        Render(Group("Furnace stacks"),forge,"Chimneys");
        Garland(23,83,34,83);
        for(int i=0;i<4;i++)
        {
            Prop("Clockwork",35+i*2,76,.55f+i*.17f,i*37);
            Prop("Rime quartz",38+i,68,.44f+i*.18f,i*37);
            Prop("Log cache",9+i*1.6f,81,.9f,i*11);
        }
        Lamp(23,69); Lamp(32,84); Lamp(18,86);
        Mark(7,17,70); Mark(5,29,78);
        var archive=Node(Prop("Post",21,72),"archive",SupplyKind.Letter);
        archive.letterLt="Prieš 50 metų, gruodžio 23 d. Senelio parašo vietoje liko tik pusmėnulio įspaudas. Antrasis įėjimas – po varpine.";
        archive.letterEn="December 23, fifty years ago. A crescent seal marks the place where Santa signed. The second entrance lies beneath the bell tower.";
        Node(Prop("Clockwork",14,76),"dial",SupplyKind.Mechanism);
        Node(Prop("Clockwork",19,76),"sun-dial",SupplyKind.Mechanism);
        Prop("Rime quartz",18,77,.61f);
        foreach(int s in new[]{-1,1})
        {
            Crag(16+s*3.65f,91,1.65f,4,4);
            Prop("Split rail",29+s*6,82,1,0);
        }
        Rim(95,12,22,3.8f);
        Prop("Portcullis",16,88).name="Archive hatch";
        Arch(16,88); Arch(29,85);
        Shard("old-dial",16,91);
        Shard("postmark",29,86,"challenge-05.completed","Surink tris rakto dalis.","Recover three key pieces.");
        Cache("matches",22,74,3); Camp("kiln",34,66,true); Cache("medkit",31,69);
        Cache("food",25,90,2); Cache("wood",24,89,7);
        End();
    }
}
