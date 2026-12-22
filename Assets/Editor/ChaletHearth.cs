using UnityEngine;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class Atlas
{
    static StorybookMesh Hearthside()
    {
        var c=new Craft();
        var plum=Hex("664060");
        var clay=Hex("CD6554");
        var ash=Hex("8C6470");
        var teal=Hex("296175");
        Color[] spines={c.pine,c.cedar,c.ruby,c.blue,c.sage,c.honey,plum};
        // A riveted hearth, splayed stone chimney and stepped oak mantel.
        c.Block(c.ebony,0,.81f,1.165f,1.17f,1.19f,.346f);
        c.Block(plum,0,.334f,1.044f,1.32f,.157f,.571f);
        c.Block(ash,0,.415f,1.031f,1.288f,.05f,.59f);
        c.Block(c.walnut,0,1.251f,1.068f,1.39f,.154f,.499f);
        c.Block(c.honey,0,1.337f,1.063f,1.412f,.041f,.53f);
        c.Block(White,0,1.268f,.813f,1.24f,.024f,.025f,c.brass);
        c.Block(clay,0,1.114f,1.011f,1.12f,.12f,.296f);
        c.mesh.Loft(c.paint,new[]{Ring(P(0,1.35f,1.243f),.653f,.26f,8,PI/8),
            Ring(P(0,1.88f,1.255f),.464f,.19f,8,PI/8),
            Ring(P(0,2.48f,1.255f),.421f,.19f,8,PI/8)},ash);
        c.Block(c.walnut,0,2.253f,1.225f,.925f,.084f,.452f);
        c.Block(c.ebony,0,1.835f,1.013f,.688f,.69f,.086f);
        c.Block(White,0,1.835f,.968f,.623f,.625f,.016f,c.brass);
        c.Block(c.blue,0,1.835f,.951f,.568f,.572f,.022f);
        // Framed miniature of the valley, composed entirely of cut shapes.
        c.Rod(c.amber,P(.117f,1.964f,.938f),P(.117f,1.964f,.931f),.081f,.081f,16,c.light);
        for(int i=0;i<3;i++)
        {
            float x=-.15f+.15f*i,y=i==0?1.948f:1.858f,z=.925f-i*.006f;
            float w=i==1?.213f:.131f;
            c.mesh.Face(c.paint,Vector3.back,i==0?c.sage:teal,P(x-w,1.56f,z),P(x,y,z),P(x+w,1.56f,z));
            c.mesh.Face(c.paint,Vector3.back,c.frost,P(x-w*.35f,Mathf.Lerp(y,1.56f,.35f),z-.002f),
                P(x,y,z-.002f),P(x+w*.35f,Mathf.Lerp(y,1.56f,.35f),z-.002f),P(x, y-.087f,z-.002f));
        }
        for(int i=-2;i<=2;i++)
        {
            float x=i*.123f,z=.938f-.047f*Cos(i*2);
            c.Rod(c.cedar,P(x-.079f,.47f,z),P(x+.084f,.54f,z-.066f),.052f,.05f);
            float h=.957f-.093f*Abs(i)+.074f*Sin(i*3.8f);
            c.mesh.Loft(c.light,new[]{Ring(P(x,.502f,z),.106f,.071f,6),
                Ring(P(x+.036f,.648f,z),.075f,.037f,6),Ring(P(x-.035f,h,z),.004f,.003f,6)},Hex("FF751F"));
            c.Rod(c.cream,P(x,.473f,z-.084f),P(x+.044f,h-.118f,z-.052f),.077f,.004f,6,c.light);
            c.Rod(c.ebony,P(x,.42f,.796f),P(x,.656f,.796f),.014f,.011f,5);
            c.Stud(P(x,.664f,.796f),.02f);
        }
        c.Rod(c.ebony,P(-.406f,.572f,.798f),P(.406f,.572f,.798f),.017f,.017f);
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<4;j++)
                c.Block(j%2==0?ash:clay,s*.508f,.516f+j*.153f,.984f,.241f,.146f,.32f);
            c.Block(c.honey,s*.519f,1.168f,.925f,.254f,.07f,.279f);
            c.Candle(P(s*.511f,1.357f,.966f),.224f);
            c.Candle(P(s*.399f,1.357f,.931f),.146f);

            // Fitted shelves above two panelled cupboards, one warm pane behind each.
            float x=s*1.196f;
            c.Block(c.walnut,x,1.309f,1.32f,1.116f,2.116f,.077f);
            c.Block(c.amber,x,1.755f,1.267f,.83f,.812f,.042f,c.light);
            c.Block(c.cedar,x,1.755f,1.213f,.052f,.819f,.092f);
            c.Block(c.cedar,x,1.819f,1.213f,.874f,.058f,.092f);
            c.Star(P(x,1.786f,1.152f),Vector3.left*.116f,Vector3.up*.167f,White,c.brass);
            foreach(float h in new[]{.331f,.852f,1.312f,2.237f})
                c.Block(h==1.312f?c.honey:c.cedar,x,h,1.133f,1.106f,.075f,.425f);
            foreach(int k in new[]{-1,1})
            {
                c.Block(c.walnut,x+k*.49f,1.297f,1.146f,.098f,1.997f,.376f);
                c.Block(c.honey,x+k*.486f,1.565f,.948f,.019f,1.314f,.042f);
                c.Block(teal,x+k*.216f,.587f,1.084f,.421f,.451f,.226f);
                c.Block(c.pine,x+k*.216f,.584f,.959f,.332f,.357f,.034f);
                c.Stud(P(x+k*.075f,.63f,.919f),.029f);
            }
            for(int i=0;i<9;i++)
            {
                float width=.087f;
                float px=x+(i-4)*.095f;
                float height=.239f+.052f*Sin(i*7.42f+s);
                c.Block(spines[(i*3+s+2)%7],px,.892f+height/2,1.108f,width,height,.247f);
                c.Block(c.amber,px,.942f,.981f,.079f,.015f,.009f);
                c.Block(c.cream,px,.849f+height,.981f,.066f,.021f,.009f);
            }
            c.Candle(P(x-.337f,1.349f,1.02f),.147f);
            var jar=P(x+.268f,1.35f,1.065f);
            c.mesh.Loft(c.paint,new[]{Ring(jar,.082f,.067f,9),
                Ring(jar+Vector3.up*.114f,.101f,.092f,9),
                Ring(jar+Vector3.up*.19f,.043f,.044f,9)},c.sage);
            c.Rod(White,jar+Vector3.up*.188f,jar+Vector3.up*.21f,.055f,.056f,9,c.brass);
            for(int i=-1;i<=1;i++) c.Rod(c.pine,jar+Vector3.up*.198f,jar+P(i*.124f,.368f+.05f*Cos(i*3),-.04f),.033f,.003f,5);

            // Panel the inside of the front facade and let the sun through the matching panes.
            c.Block(c.walnut,1.231f*s,1.396f,-1.412f,1.019f,1.209f,.066f);
            c.Block(c.amber,1.231f*s,1.406f,-1.37f,.803f,.943f,.03f,c.light);
            c.Block(c.cedar,1.231f*s,1.406f,-1.341f,.059f,.965f,.051f);
            c.Block(c.cedar,1.231f*s,1.493f,-1.341f,.811f,.06f,.051f);
            c.Block(c.honey,1.231f*s,.9f,-1.35f,.998f,.078f,.215f);
            c.Block(c.cedar,.597f*s,1.188f,-1.416f,.121f,1.869f,.138f);
            c.Block(White,.591f*s,1.186f,-1.336f,.024f,1.72f,.02f,c.brass);

            c.Block(c.walnut,1.726f*s,.287f,-.044f,.222f,.119f,2.733f);
            for(int i=0;i<11;i++)
                c.Block(i%2==0?c.cedar:c.walnut,1.824f*s,.744f,-1.297f+i*.25f,.052f,.98f,.244f);
            c.Block(c.honey,1.792f*s,1.212f,-.044f,.122f,.066f,2.71f);
            c.Block(c.walnut,1.732f*s,1.327f,0,.193f,.083f,1.319f);
            c.Block(c.cedar,1.731f*s,2.253f,0,.15f,.098f,1.422f);
            foreach(int k in new[]{-1,1})
            {
                c.Block(c.walnut,1.762f*s,1.327f,k*.932f,.136f,2.146f,.157f);
                var upper=P(1.678f*s,2.204f,.45f*k);
                var tie=P(1.678f*s,1.604f,.549f*k);
                c.mesh.Loft(c.paint,new[]{Ring(tie-Vector3.up*.245f,.074f,.175f,8),Ring(tie,.067f,.074f,8),
                    Ring(upper,.087f,.218f,8)},c.ruby,.265f);
                c.Rod(White,tie-Vector3.up*.034f,tie+Vector3.up*.03f,.084f,.087f,8,c.brass);
                c.Rod(c.honey,P(1.762f*s,1.976f,k*.926f),P(1.328f*s,2.393f,k*.926f),.052f,.067f);
            }
        }
        c.Block(c.walnut,0,2.094f,-1.411f,1.357f,.177f,.189f);
        c.Block(c.honey,0,2.129f,-1.309f,1.456f,.033f,.02f);
        // Shallow ceiling lantern above the camera's orbit.
        c.Rod(c.walnut,P(0,2.429f,0),P(0,2.501f,0),.253f,.258f,12);
        c.Rod(c.amber,P(0,2.216f,0),P(0,2.429f,0),.129f,.226f,12,c.light);
        c.Rod(White,P(0,2.183f,0),P(0,2.222f,0),.062f,.153f,12,c.brass);
        for(int i=0;i<6;i++)
        {
            var v=P(Cos(i*PI/3+.785f),0,Sin(i*PI/3+.785f));
            c.Rod(White,P(0,2.214f,0)+v*.136f,P(0,2.43f,0)+v*.232f,.009f,.013f,4,c.brass);
        }
        // Woven border with a waystar at the centre.
        var p=P(0,.29f,-.212f);
        c.Hoop(p,Vector3.left*.512f,Vector3.forward*.512f,.519f,teal,c.paint,8);
        c.Star(p+Vector3.up*.002f,Vector3.left*.538f,Vector3.forward*.538f,c.cream,c.paint,8);
        c.Star(p+Vector3.up*.004f,Vector3.left*.373f,Vector3.forward*.373f,White,c.brass);
        foreach(int s in new[]{-1,1})
        for(int i=-3;i<=3;i++)
            c.Star(P(s*.61f,.29f,i*.209f-.2f),Vector3.left*.063f,Vector3.forward*.088f,c.cream,c.paint);
        return c.mesh;
    }
}
