using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class Atlas
{
    const string Panorama="09 Winter skyline";

    [MenuItem("TECHIN/World/Bake perspective scenery")]
    public static void BakeVista()
    {
        var scene=EditorSceneManager.GetActiveScene();
        if(scene.path!=Scene || Application.isPlaying) throw new System.InvalidOperationException();
        var previous=GameObject.Find(Panorama);
        if(previous) Object.DestroyImmediate(previous);
        Vista(Object.FindAnyObjectByType<WorldRoute>());
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void Vista(WorldRoute route)
    {
        Begin(Panorama);
        foreach(int sign in new[]{-1,1})
        {
            var ridge=new StorybookMesh();
            void Peak(Vector3 foot,int index)
            {
                float h=38+13*Sin(index*4.1f)+7*Cos(index*2.7f);
                var lean=P(5*Sin(index),0,4*Cos(index));
                Vector3[] Tier(float level,float radius)
                {
                    var ring=new Vector3[8];
                    for(int i=0;i<8;i++)
                    {
                        float a=i*PI/4+index;
                        float r=radius*(1+.17f*Sin(i*3+index));
                        ring[i]=foot+lean*level+P(r*Cos(a),h*level+radius*.24f*Sin(i*5+index),r*Sin(a));
                    }
                    return ring;
                }
                var line=Tier(.71f,9);
                ridge.Loft(rock,new[]{Tier(0,23),Tier(.47f,15),line},new Color(.72f,.79f,.97f),.2f);
                ridge.Loft(snow,new[]{line,Tier(.87f,4.6f),Tier(1,.32f)},new Color(.83f,.91f,1),.16f);
            }
            for(int i=0;i<23;i++) Peak(At(sign*(72+4*Sin(i)),-38+i*13,-10),sign*i);
            for(int i=-5;i<=5;i++) Peak(At(i*13,sign<0?-42:249,-9),i+sign*7);
            Render(Group(sign<0?"Western range":"Eastern range"),ridge,sign<0?"West skyline":"East skyline");
        }
        // A continuous vault, with a higher chamber beyond the narrow entrance.
        var cave=new StorybookMesh();
        for(int i=0;i<12;i++)
        {
            float z=180+4*i;
            float y=i<4?17:19;
            var center=P(0,y+1,z+2);
            cave.Box(rock,center,P(44,2.1f,4.04f));
            Solid(Group("Vault span"),center,P(44,2.1f,4));
            for(int j=-7;j<=7;j++)
            {
                var top=P(j*2.7f,y+.2f,z+2+Sin(i+j));
                float length=.6f+1.3f*Abs(Sin(i*3+j*2));
                cave.Beam(rock,top,top+P(.28f,-length,0),2.3f,.6f,6);
                if((j+2*i)%4==0)
                    cave.Beam(ice,top,top+P(.19f,-length-.8f,0),.78f,.04f,5);
            }
        }
        foreach(int s in new[]{-1,1})
            cave.Box(rock,P(s*22,14.8f,204),P(2,8,48));
        cave.Box(rock,P(0,15,225),P(44,8,2));
        for(int i=-7;i<=7;i++)
        {
            var p=P(i*3,16.3f,184);
            float h=6+3*Cos(i*.9f);
            cave.Beam(rock,p,p+P(1,h,1),5.2f,1.3f);
            cave.Beam(snow,p+P(.82f,h*.8f,.82f),p+P(1,h+1,1),2.3f,.35f);
        }
        Render(Group("Aurora vault"),cave,"Aurora vault");

        Model("Hearth rafters",b=>{
            b.Box(wood,P(0,2.55f,0),P(4,.14f,3.22f));
            foreach(int s in new[]{-1,1})
            {
                b.Box(bark,P(0,2.42f,s*.96f),P(4,.19f,.17f));
                b.Box(bark,P(s*1.83f,1.78f,0),P(.08f,1,1.09f));
                b.Box(glow,P(s*1.78f,1.78f,0),P(.04f,.83f,.91f));
                b.Box(wood,P(s*1.74f,1.78f,0),P(.07f,.88f,.08f));
                b.Box(wood,P(s*1.74f,1.78f,0),P(.07f,.08f,.95f));
                b.Box(bark,P(s*1.18f,1.4f,1.6f),P(.97f,1.16f,.12f));
                b.Box(glow,P(s*1.18f,1.4f,1.68f),P(.77f,.96f,.06f));
                b.Box(snow,P(s*1.18f,.81f,1.71f),P(1.09f,.12f,.29f));
            }
        });
        foreach(var hut in route.huts)
        {
            var beams=Prop("Hearth rafters",hut.position.x,hut.position.z,hut.lossyScale.x,hut.eulerAngles.y);
            beams.position=hut.position;
            Solid(beams,P(0,2.55f,0),P(4.14f,.2f,3.4f));
            Solid(beams,P(0,2.28f,-1.52f),P(1.08f,.55f,.15f));
        }
        End();
    }
}
