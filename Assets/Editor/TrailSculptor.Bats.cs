using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

internal sealed partial class TrailSculptor
{
    [MenuItem("TECHIN/Art/Bake cave bats")]
    public static void BakeBats()
    {
        new TrailSculptor().Bats();
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(File);
    }

    void Bats()
    {
        const int velvet=0x59417b, lilac=0xa285c9, fur=0x403157, dusk=0x281e45;
        // A little winter long-ear, viewed from the entrance (-Z).
        Oval(fur,0,-.045f,.021f,.118f,.159f,.117f);
        Oval(lilac,0,-.061f,-.044f,.095f,.119f,.071f);
        Oval(velvet,0,.079f,-.039f,.187f,.154f,.155f,0,14);
        Rod(velvet,P(0,.15f,-.08f),P(-.043f,.257f,-.035f),.059f,.003f,6);
        for(int s=-1;s<=1;s+=2)
        {
            Vector3 Side(float x,float y,float z)=>P(x*s,y,z);
            // Faceted cupped ears with a rolled edge and warm inner fold.
            var rim=new[]{Side(.055f,.176f,-.083f),Side(.077f,.282f,-.048f),Side(.219f,.386f,.019f),
                Side(.207f,.246f,-.044f),Side(.174f,.145f,-.067f),Side(.117f,.119f,-.105f)};
            var middle=Side(.139f,.224f,-.056f);
            var back=Side(.136f,.223f,.04f);
            for(int j=0;j<rim.Length;j++)
            {
                var a=rim[j]; var c=rim[(j+1)%rim.Length];
                var u=Vector3.Lerp(a,middle,.25f)-Z*.014f;
                var v=Vector3.Lerp(c,middle,.25f)-Z*.014f;
                b.Face(paint,-Z,C(j<2?lilac:velvet),a,u,v,c);
                b.Face(paint,-Z,C(j<3?0xcb648c:0xff9d94),u,middle,v);
                b.Face(paint,Z,C(fur),a,c,back);
            }
            Rod(velvet,Side(.121f,.04f,-.063f),Side(.207f,.015f,-.055f),.063f,.002f,6);
            Rod(fur,Side(.088f,.011f,-.025f),Side(.148f,-.057f,-.045f),.056f,.002f,6);
            // Amber iris, dark pupil and a pinprick of moonlight.
            Oval(dusk,.073f*s,.09f,-.168f,.063f,.066f,.032f,11*s);
            Oval(0xffb337,.073f*s,.089f,-.188f,.05f,.051f,.023f,11*s);
            Oval(0xffe98e,.073f*s,.073f,-.197f,.039f,.033f,.015f,11*s,8);
            Oval(dusk,.064f*s,.094f,-.204f,.021f,.036f,.012f,0,8);
            Oval(Snow,.074f*s,.112f,-.216f,.012f,.012f,.005f,0,6);
            Rod(dusk,Side(.017f,.125f,-.201f),Side(.147f,.158f,-.158f),.014f,.003f,5);
            Rod(Ivory,Side(.037f,.014f,-.191f),Side(.03f,-.039f,-.189f),.017f,.002f,6);
            Rod(dusk,Side(.055f,-.122f,0),Side(.067f,-.204f,.059f),.028f,.012f,5);
            Rod(lilac,Side(.067f,-.2f,.059f),Side(.077f,-.207f,.027f),.012f,.002f,5);

        }
        Oval(0x92689e,0,.029f,-.163f,.071f,.04f,.045f);
        Oval(0x301733,0,.05f,-.207f,.031f,.019f,.019f,0,8);
        Finish("Pipistrelle");

        // The wing folds along the wrist. The root overlaps the first fold
        // so the membrane stays closed on the recovery stroke.
        var wrist=CaveBats.Wrist;
        var thumb=wrist+P(.005f,.068f,.011f);
        var elbow=P(.135f,.054f,.02f);
        Rod(dusk,P(-.026f,0,0),elbow,.047f,.033f);
        Rod(velvet,elbow,wrist,.034f,.028f);
        Rod(lilac,wrist,thumb,.019f,.002f,6);
        Rod(fur,wrist,P(.17f,-.126f,.077f),.017f,.007f,5);
        var baseEdge=P(-.028f,-.109f,.05f);
        Membrane(wrist,baseEdge,P(.17f,-.126f,.077f),.066f,0x985499);
        b.Face(paint,-Z,C(fur),baseEdge,P(-.026f,0,0),elbow,wrist);
        b.Face(paint,Z,C(fur),baseEdge,P(-.026f,0,0),elbow,wrist);
        var gusset=P(.27f,-.044f,.097f);
        foreach(int s in Both) b.Face(paint,Z*s,C(velvet),wrist,P(.17f,-.126f,.077f),gusset);
        Finish("Scalloped wing");

        var tips=new[]{P(-.083f,-.253f,.127f),P(.108f,-.32f,.133f),P(.286f,-.255f,.142f),P(.423f,-.15f,.14f)};
        var knuckle=P(.176f,.052f,.025f);
        var joint=P(.308f,.012f,.071f);
        Rod(fur,Vector3.zero,knuckle,.031f,.026f,7);
        Rod(velvet,knuckle,joint,.026f,.017f,7);
        Rod(lilac,joint,tips[3],.018f,.002f,6);
        b.Face(paint,-Z,C(velvet),Vector3.zero,knuckle,joint,tips[3]);
        b.Face(paint,Z,C(velvet),Vector3.zero,knuckle,joint,tips[3]);
        for(int i=0;i<tips.Length;i++)
        {
            Rod(dusk,Vector3.zero,tips[i],.016f,.004f,5);
            if(i>0) Membrane(Vector3.zero,tips[i-1],tips[i],.078f,i==2?0xc579a9:0xad619f);
        }
        Finish("Night pinion");
    }

    void Membrane(Vector3 pivot,Vector3 a,Vector3 c,float curve,int hue)
    {
        Vector3 Edge(float t)=>Vector3.Lerp(a,c,t)+4*t*(1-t)*P(0,curve,.02f);
        Vector3 Fold(float t)=>Vector3.Lerp(pivot,Edge(t),.67f)-Z*(.026f*Sin(t*PI));
        for(int k=0;k<6;k++)
        {
            float u=k/6f,v=(k+1)/6f;
            foreach(int s in Both)
            {
                var n=Z*s;
                var tint=Color.Lerp(C(0x734181),C(hue),.85f*Sin(PI*(u+v)*.5f));
                b.Face(paint,n,tint,pivot,Fold(u),Fold(v));
                b.Face(paint,n,Color.Lerp(tint,C(0x573971),.36f),Fold(u),Edge(u),Edge(v),Fold(v));
            }
        }
    }
}
