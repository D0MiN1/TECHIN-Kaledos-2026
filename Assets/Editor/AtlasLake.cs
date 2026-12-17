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
    static void Lake()
    {
        Begin("03 Mirror Lake");
        Floor(-27.5f,81,55,42,new Color(.72f,.89f,1));
        Ridge(-48,60,103); Ridge(-2,61,100,6);
        Road(2.7f,snow,(-26,60),(-37,63),(-44,73),(-44,87),(-37,96),(-17,102));
        Road(2,snow,(-26,60),(-16,64),(-10,74),(-9,92),(-17,102));
        var basin=new StorybookMesh();
        Vector3 Shore(int i,float r)
        {
            float a=i*PI/24;
            return P(15*r*Cos(a),.019f,14*r*Sin(a))*(1+.045f*Sin(7*a));
        }
        for(int i=0;i<48;i++)
        {
            basin.Face(ice,Vector3.up,White,P(0,.019f,0),Shore(i,1),Shore(i+1,1));
            basin.PaintLast(new Color(.54f,.69f,.9f),White,White);
            if(i%3==0)
            {
                var a=Shore(i,.93f); var v=Shore(i+1,.74f); var c=Shore(i-1,.53f);
                a.y=v.y=c.y=.035f;
                basin.Face(snow,Vector3.up,White,a,v,v+P(.12f,0,.03f));
                basin.Face(snow,Vector3.up,White,v,v+P(.12f,0,.03f),c);
                Prop("Wind pillow",-28+a.x,80+a.z,1.52f,i*13);
            }
        }
        Render(Group("Star fractures",-28,80),basin,"Shattered mirror");
        var ford=new StorybookMesh();
        for(int i=0;i<28;i++)
        {
            float a=PI*i/14;
            Vector3 V(float angle,float r)=>P(Cos(angle)*5.7f*r,.043f,Sin(angle)*5.45f*r);
            ford.Face(ice,Vector3.up,new Color(.4f,.62f,.96f),V(a,0),V(a,1),V(a+PI/14,1));
            if(i%4==0) ford.Face(rock,Vector3.up,White,V(a,.99f),V(a+.028f,.99f),V(a+.16f,.66f));
        }
        Render(Group("Thin ice",-28,80),ford,"Hairline fractures");
        Directions("fishing",-26,70,"Žaliais pėdsakais eik iš pietų į šiaurę. Vakarinė pakrantė saugesnė. Už salos žiba antroji šukė.","Follow green tracks from south to north. The west bank is safer. A second shard glints beyond the island.");
        Mark(6,-28,80); Mark(13,-20,96);
        Crag(-37,81,2.4f,1.2f,2); Grove(-37,81,1.42f,3);
        Crag(-19,76,2,1.25f,2); Prop("Quill spruce",-19,76,.88f);
        Prop("Rime quartz",-34,88,1.22f);
        Hut(-40,68,1.26f,17); Hut(-12,89,1.22f,-35);
        Lamp(-30,73); Lamp(-27,87);
        Camp("Fisher's hearth",-37,65,true); Cache("food",-38,68,2); Cache("wood",-14,85,6);
        Shard("blue-ice",-28,87,"challenge-06.completed","Pereik brastą žaliais pėdsakais iš pietų.","Follow green tracks from the south.");
        Shard("hoarfrost",-39,83);
        Grove(-9,68,3,7); Grove(-38,99,4,10); Grove(-7,95,2,6);
        End();
    }
}
