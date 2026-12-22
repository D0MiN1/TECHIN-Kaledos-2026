using UnityEngine;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class Atlas
{
    static StorybookMesh WorkshopSuite(Trade trade)
    {
        var c=new Craft();
        var dye=trade switch {
            Trade.Toymaker=>c.ruby,Trade.Scribe=>Hex("735396"),Trade.Ranger=>c.pine,
            Trade.Sailor=>Hex("217DA2"),Trade.Clockmaker=>Hex("AA4756"),_=>c.blue
        };
        // Made bed with turned finials, bolsters, quilt and a folded throw.
        c.Block(c.walnut,-1.421f,.437f,-.163f,.752f,.191f,1.672f);
        c.Block(c.cedar,-1.421f,.547f,-.163f,.79f,.054f,1.686f);
        c.Block(c.cream,-1.421f,.633f,-.163f,.721f,.138f,1.59f);
        c.Block(c.walnut,-1.421f,.778f,.663f,.749f,.541f,.072f);
        c.Block(dye,-1.421f,.872f,.613f,.621f,.268f,.05f);
        c.Block(c.honey,-1.421f,.645f,-.98f,.729f,.205f,.078f);
        foreach(int s in new[]{-1,1})
        foreach(int k in new[]{-1,1})
        {
            var p=P(-1.421f+s*.356f,.241f,-.164f+k*.837f);
            float h=k==1?.843f:.512f;
            c.Rod(c.cedar,p,p+Vector3.up*h,.042f,.045f,8);
            c.Stud(p+Vector3.up*h,.054f);
        }
        var pillow=P(-1.419f,.69f,.389f);
        c.mesh.Loft(c.paint,new[]{Ring(pillow,.286f,.149f,10),
            Ring(pillow+Vector3.up*.067f,.351f,.201f,10),
            Ring(pillow+Vector3.up*.129f,.239f,.137f,10)},c.cream);
        c.Block(dye,-1.415f,.716f,-.362f,.768f,.084f,1.187f);
        c.Block(dye,-1.041f,.624f,-.362f,.056f,.246f,1.189f);
        c.Block(c.amber,-1.415f,.753f,.137f,.788f,.024f,.063f);
        c.Block(c.sage,-1.414f,.765f,-.767f,.804f,.034f,.279f);
        for(int i=0;i<5;i++)
        {
            c.Star(P(-1.409f,.764f,-.106f-i*.092f),Vector3.left*(i%2==0?.091f:.038f),
                Vector3.forward*.06f,c.cream,c.paint);
            c.Block(c.amber,-1.012f,.56f,-.513f+i*.133f,.009f,.041f,.061f);
        }
        // Writing table, drawer pulls and backless stool. Keep the centre aisle clear.
        foreach(int s in new[]{-1,1})
        foreach(int k in new[]{-1,1})
        {
            var p=P(1.48f+s*.242f,.25f,-.137f+k*.658f);
            c.Rod(c.cedar,p,p+Vector3.up*.572f,.034f,.053f,8);
            c.Rod(White,p,p+Vector3.up*.05f,.041f,.04f,8,c.brass);
            c.Rod(c.walnut,P(.951f+s*.145f,.25f,-.226f+k*.15f),
                P(.951f+s*.107f,.614f,-.226f+k*.111f),.027f,.036f);
        }
        c.Rod(c.honey,P(.951f,.593f,-.226f),P(.951f,.649f,-.226f),.201f,.205f,10);
        c.Rod(dye,P(.951f,.65f,-.226f),P(.951f,.714f,-.226f),.202f,.18f,10);
        c.Block(c.walnut,1.472f,.756f,-.137f,.564f,.181f,1.405f);
        c.Block(c.honey,1.472f,.851f,-.137f,.699f,.075f,1.619f);
        c.Block(c.cedar,1.472f,.893f,-.137f,.684f,.028f,1.577f);
        c.Block(dye,1.472f,.912f,-.137f,.551f,.012f,1.252f);
        foreach(int s in new[]{-1,1})
        {
            c.Block(c.cedar,1.183f,.743f,-.137f+s*.342f,.034f,.137f,.647f);
            c.Stud(P(1.14f,.747f,-.137f+s*.342f),.027f);
            c.Block(c.amber,1.472f,.921f,-.137f+s*.602f,.551f,.009f,.014f);
        }
        c.Candle(P(1.628f,.92f,.38f),.183f);
        c.Candle(P(1.479f,.92f,.375f),.11f);

        void Parcel(Vector3 p,float w,Color tint)
        {
            var mid=p+Vector3.up*(w*.43f);
            c.mesh.Box(c.paint,mid,P(w,w*.86f,w),tint);
            c.mesh.Box(c.paint,mid+Vector3.up*(w*.347f),P(w*1.065f,w*.18f,w*1.065f),tint*1.23f);
            c.mesh.Box(c.brass,mid,P(w*1.081f,w*.9f,w*.108f));
            c.mesh.Box(c.brass,mid,P(w*.114f,w*.899f,w*1.086f));
            foreach(int s in new[]{-1,1})
                c.Rod(c.amber,p+Vector3.up*(w*.889f),p+P(0,1.048f*w,s*.209f*w),w*.055f,w*.122f);
        }
        void Book(Vector3 p,Color cover)
        {
            c.mesh.Box(c.paint,p+Vector3.up*.043f,P(.279f,.065f,.201f),c.cream);
            foreach(float y in new[]{.009f,.083f})
                c.mesh.Box(c.paint,p+Vector3.up*y,P(.288f,.015f,.22f),cover);
            c.mesh.Box(c.paint,p+P(-.146f,.044f,0),P(.027f,.087f,.221f),cover);
        }
        var origin=P(1.46f,.92f,-.202f);
        switch(trade)
        {
            case Trade.Toymaker:
                Parcel(origin+P(.054f,0,.225f),.297f,c.sage);
                Parcel(origin+P(-.056f,0,.215f)+Vector3.up*.261f,.191f,c.ruby);
                // Wooden engine with paired wheels, cab, funnel and a brass bell.
                c.Block(c.ruby,1.421f,1.012f,-.474f,.228f,.067f,.449f);
                c.Block(c.pine,1.421f,1.123f,-.371f,.195f,.187f,.154f);
                c.Block(c.walnut,1.421f,1.238f,-.371f,.251f,.05f,.207f);
                c.Rod(c.sage,P(1.421f,1.114f,-.426f),P(1.421f,1.114f,-.672f),.081f,.077f,10);
                c.Rod(c.ebony,P(1.421f,1.175f,-.598f),P(1.421f,1.264f,-.598f),.029f,.05f);
                for(int s=-1;s<=1;s+=2)
                {
                    c.Block(c.amber,1.421f+s*.098f,1.146f,-.371f,.017f,.082f,.094f,c.light);
                    for(int i=0;i<3;i++)
                    {
                        var axle=P(1.421f+s*.101f,.982f,-.329f-i*.137f);
                        c.Rod(c.walnut,axle,axle+Vector3.right*s*.043f,.058f,.058f,9);
                        c.Stud(axle+Vector3.right*s*.047f,.019f);
                    }
                }
                break;
            case Trade.Scribe:
                Book(origin+P(0,0,.287f),c.pine);
                Book(origin+P(.033f,.091f,.271f),c.ruby);
                c.Block(c.cream,1.404f,.927f,-.323f,.323f,.012f,.413f);
                var ink=P(1.581f,.918f,-.574f);
                c.Rod(c.blue,ink,ink+Vector3.up*.102f,.071f,.043f,7);
                c.Rod(c.cream,ink,ink+P(.02f,.451f,.132f),.008f,.009f);
                c.Rod(c.amber,ink+P(.008f,.192f,.057f),ink+P(.018f,.35f,.107f),.009f,.05f,5);
                c.Rod(c.amber,ink+P(.018f,.35f,.107f),ink+P(.02f,.481f,.142f),.05f,.004f,5);
                for(int i=0;i<4;i++) c.Block(c.ebony,1.32f+i*.044f,.936f,-.314f,.011f,.006f,.242f-.037f*(i%2));
                c.Stud(P(1.311f,.938f,-.469f),.034f,c.paint,c.ruby);
                break;
            case Trade.Ranger:
                // A rack of cross-country skis and banded poles against the foot wall.
                for(int s=-1;s<=1;s+=2)
                {
                    var p=P(1.228f+s*.159f,.256f,-1.125f);
                    var tip=p+P(s*.067f,1.61f,-.149f);
                    c.Rod(c.honey,p,tip,.05f,.061f,5);
                    c.Rod(c.ruby,tip,tip+P(0,.134f,.053f),.062f,.017f);
                    c.Rod(c.walnut,p+Vector3.up*.71f,p+Vector3.up*.89f+P(.025f*s,0,-.071f),.052f,.05f);
                    c.Rod(c.cream,p+P(s*.16f,0,0),p+P(s*.16f,1.232f,-.117f),.015f,.016f);
                }
                Book(origin,c.cedar);
                for(int j=0;j<2;j++)
                {
                    var cup=origin+P(.017f,0,j==0?-.291f:.239f);
                    c.Rod(j==0?c.ruby:c.sage,cup,cup+Vector3.up*.146f,.078f,.09f,10);
                    c.Rod(c.cream,cup+Vector3.up*.146f,cup+Vector3.up*.153f,.093f,.092f,10);
                    c.Rod(c.walnut,cup+Vector3.up*.153f,cup+Vector3.up*.158f,.078f,.078f,10);
                }
                break;
            case Trade.Sailor:
                // A scale model with a curved keel, two canvas sails and a pennant.
                c.mesh.Loft(c.paint,new[]{Ring(origin,.093f,.287f,10),
                    Ring(origin+Vector3.up*.138f,.151f,.437f,10)},c.cedar);
                c.mesh.Loft(c.paint,new[]{Ring(origin+Vector3.up*.137f,.155f,.442f,10),
                    Ring(origin+Vector3.up*.167f,.156f,.451f,10)},c.honey);
                c.Rod(c.walnut,origin,origin+Vector3.up*.702f,.022f,.016f);
                foreach(int s in new[]{-1,1})
                {
                    var a=origin+P(0,.203f,s*.031f);
                    var b=origin+P(0,.207f,s*.363f);
                    var tip=origin+P(0,.587f+s*.073f,s*.023f);
                    foreach(var n in new[]{Vector3.left,Vector3.right})
                        c.mesh.Face(c.paint,n,s==1?c.cream:c.ruby,a,b,tip);
                }
                foreach(var n in new[]{Vector3.left,Vector3.right})
                    c.mesh.Face(c.paint,n,c.amber,origin+P(0,.7f,0),origin+P(0,.628f,0),origin+P(0,.652f,-.159f));
                break;
            case Trade.Clockmaker:
                var centre=origin+Vector3.up*.333f;
                c.Block(c.walnut,1.459f,1.016f,-.199f,.279f,.187f,.621f);
                c.Rod(c.walnut,centre+Vector3.right*.102f,centre-Vector3.right*.087f,.261f,.264f,24);
                c.Rod(White,centre-Vector3.right*.087f,centre-Vector3.right*.103f,.242f,.229f,24,c.brass);
                var face=centre-Vector3.right*.108f;
                c.Rod(c.cream,face+Vector3.right*.005f,face,.193f,.194f,24);
                for(int i=0;i<12;i++)
                {
                    var v=P(0,Cos(i*PI/6),Sin(i*PI/6));
                    c.Rod(c.walnut,face+v*.149f,face+v*.18f,.008f,.009f,4);
                }
                c.Rod(c.ebony,face,face+P(-.009f,.11f,.097f),.014f,.009f);
                c.Rod(c.ebony,face,face+P(-.011f,.05f,-.081f),.015f,.01f);
                c.Stud(face,.024f);
                c.Stud(centre+Vector3.up*.27f,.043f);
                break;
            case Trade.Astronomer:
                c.Rod(c.walnut,origin,origin+Vector3.up*.157f,.134f,.059f,10);
                var globe=origin+Vector3.up*.371f;
                c.Stud(globe,.149f,c.paint,c.sage);
                foreach(var axis in new[]{P(0,1,.26f),P(.76f,.547f,0),P(.76f,-.43f,0)})
                {
                    var v=Vector3.Cross(axis,Vector3.left).normalized;
                    Vector3 On(int i)=>globe+.236f*(axis.normalized*Sin(i*PI/10)+v*Cos(i*PI/10));
                    for(int j=0;j<20;j++) c.Rod(White,On(j),On(j+1),.012f,.012f,4,c.brass);
                }
                c.Stud(globe+P(0,.261f,.069f),.033f);
                Book(origin+P(-.047f,0,-.352f),c.pine);
                break;
        }
        return c.mesh;
    }
}
