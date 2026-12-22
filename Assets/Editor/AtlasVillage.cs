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
    static void Village()
    {
        Begin("01 Starlight Square");
        Floor(0,0,110,36,new Color(.87f,.78f,.95f));
        Floor(0,100,204,330,new Color(.49f,.5f,.79f),rock,-22);
        Rim(-15,-53,54,4);
        Floor(0,-35,110,34,new Color(.51f,.61f,.9f),snow,-1);
        for(int j=-2;j<=2;j++) Grove(j*10,-24+Sin(j),5,12);
        Garland(-5,-6,5,-6); Garland(-6,8,6,8);
        Garland(-7,-3,-7,7);
        Prop("Clockwork",-9.25f,.2f,1.32f,11);
        Prop("Clockwork",-14.56f,1.8f,1,-17);
        Rim(15,-53,-21); Rim(15,23,54);
        foreach(int s in new[]{-1,1})
        {
            Ridge(24*s,-14,18);
            // Keep the doorway of the west chalet and the interior of the east one clear.
            Grove(18*s,-7,5,12,s<0 ? (10,-11.65f,-11.2f) : (9,19.3f,-1));
            Grove(20*s,9,4,9);
            Grove(31*s,3,9,16);
            Lamp(2.8f*s,-6); Lamp(2.65f*s,10);
            Prop("Split rail",s*5,-7,1.3f,3*s);
            Prop("Split rail",s*7,11,1.3f,13*s);
            Prop("Rose hip spray",s*5,10);
        }
        Road(4,snow,(0,-14),(0,-5),(-1,0),(0,6),(0,12),(1,18));
        Road(3,snow,(-16,-1),(-9,-2),(0,-2),(8,-1),(15,0));
        var plaza=new StorybookMesh();
        for(int i=0;i<32;i++)
        {
            Vector3 V(int j,float r)=>P(r*Cos(j*PI/16),.05f,r*Sin(j*PI/16));
            plaza.Face(rock,Vector3.up,new Color(.83f,.77f,.87f),V(i,2),V(i,5),V(i+1,5),V(i+1,2));
            plaza.Face(gold,Vector3.up,White,V(i,2),V(i,2.1f),V(i+1,2.1f),V(i+1,2));
            plaza.Face(i%4==0?gold:wood,Vector3.up,White,V(i,1.7f),V(i+1,1.7f),V(i,0));
        }
        Render(Group("Empty star cradle"),plaza,"Compass rose");
        Arch(0,0); Arch(0,-12);
        Prop("Bell tower",-4.22f,6,1.22f,12);
        Hut(-11,5,1.87f,8).name="Santa's workshop";
        Hut(8,5,1.54f,-11); Hut(15,-3,1.24f,-37); Hut(-13,-6,1.4f,29);
        Prop("Quill spruce",5,-3,1.62f);
        for(int i=0;i<9;i++)
            Prop("Ribbon parcel",5+1.6f*Sin(i*2.39f),-3+1.54f*Cos(i*2.39f),.51f+.38f*Sin(i+1),i*65);
        var note=Node(Prop("Post",-1.45f,-8),"letter",SupplyKind.Letter);
        note.letterLt="Gruodžio 23-iosios naktį kelrodė užgeso. Prie varpinės rask laiškanešį. Dirbtuvėse rinkis mėnulį. Olą pasiek iki vidurnakčio.";
        note.letterEn="Our star went dark on December 23. Meet the courier by the tower. Choose the moon at the workshop. Reach the cave by midnight.";
        var witness=Node(Prop("Post rider",-4,3,1,18),"courier",SupplyKind.Witness);
        witness.letterLt="Prieš 50 metų nešiau tokį pat laišką. Senelis prašė tylėti. Eik per mišką, aplankyk abu slėnius. Žalios pėdos rodo saugų ledą.";
        witness.letterEn="I carried this seal fifty years ago. Santa asked me to keep quiet. Cross the woods and visit both valleys. Green tracks mark safe ice.";
        Cache("matches",1.3f,-8,4); Cache("wood",-4,-4,6); Cache("medkit",6,1);
        Cache("axe",-8,1);
        Camp("stove",-6,-1); Camp("Kitchen brazier",-15.8f,.55f,true);
        Shard("gate",3.9f,-10); Shard("ember",-8,-1);
        Prop("Clockwork",13,9).name="Lower lift"; Arch(13,10);
        End();
    }
}
