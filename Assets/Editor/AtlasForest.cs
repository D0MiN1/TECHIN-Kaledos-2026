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
            Road(2.8f,snow,(0,53),(s*10,55),(s*18,53),(s*26,60));
            Lamp(s*7,54); Prop("Split rail",s*9,52,1,5*s);
        }
        Road(2.86f,snow,(1,18),(3,24),(0,30),(-3,35),(-2,40),(2,46),(0,53));
        Road(2,snow,(-2,35),(-9,33),(-15,36),(-15,43));
        Road(2.5f,ice,(-42,26),(-24,29),(-10,22),(0,26),(16,25),(36,19));
        Road(2,snow,(1,30),(10,32),(17,39),(11,48),(3,53));
        Grove(-5,21,3,6); Grove(6,23,2,4); Grove(-6,45,2,4); Grove(5,34,2,4);
        Grove(-19,46,3,10); Grove(21,46,4,10); Grove(0,59,3,7);
        Hut(-11,28); Hut(12,31,1.29f,-25);
        Camp("hunters",-8,24); Cache("wood",-6,26,8); Cache("matches",10,27,3);
        Cache("water",13,35); Cache("medkit",-14,30);
        Camp("Lost camp",4,40); Cache("wood",6,41,5);
        Prop("Split rail",5,42,1.2f,17);
        Crag(15.6f,41,1.7f,3,2); Crag(19.8f,41,1.65f,3.8f,2);
        Shard("split-stone",17.75f,41);
        Directions("fork",-1.8f,52,"Vakaruose – ežeras, rytuose – dirbtuvės. Abu keliai veda prie tiltų. Eglių vainikėlis slepia šukę vakarinėje miško dalyje.","West to the lake, east to the workshop. Both lead to the bridges. Look for a shard behind the singing trees in the west.");
        Directions("hunter",2,21,"Prie upelio ieškok medžiotojų namų. Rytinis aplinkkelis veda prie perskilusio akmens.","Find the hunters by the brook. The eastern loop leads to the split stone.");
        Mark(4,0,30); Mark(11,11,48); Mark(15,-13,43);
        Shard("fox-track",-13,48.6f,"challenge-15.completed","Pakartok eglių seką.","Repeat the spruce pattern.");
        foreach(int s in new[]{-1,1}) Prop("Aurora quartz",-13+s*4.4f,48,.65f);
        Drift(-2,38);
        IcicleAuthoring.Install(root);
        root.Find("Icicle ledges/forest-ledge").position=At(-3,33);
        root.Find("Icicle ledges/split-stone-ledge").position=At(4,51);
        End();
    }
}
