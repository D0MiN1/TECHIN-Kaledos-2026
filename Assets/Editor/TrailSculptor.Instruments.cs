using UnityEngine;
using static UnityEngine.Mathf;

// Painted rigid pieces. Their origins coincide with the existing gameplay pivots.
internal sealed partial class TrailSculptor
{
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    static readonly int[] Both={-1,1};

    void Block(int tint,Vector3 position,Vector3 dimensions)=>b.Box(paint,position,dimensions,C(tint));

    void Inlay(int tint,Vector3 p,Vector3 u,Vector3 v,int rays=4)
    {
        var n=Vector3.Cross(u,v).normalized;
        Vector3 Tip(int i)=>p+(u*Cos(i*PI/rays)+v*Sin(i*PI/rays))*(i%2==0?1:.39f);
        for(int i=0;i<2*rays;i++)
            b.Face(paint,n,C(i%2==0?tint:Gold),p+n*.08f*u.magnitude,Tip(i),Tip(i+1));
    }

    void DialPlate(int tint,Vector3 center,float radius,float depth)
        =>Rod(tint,center,center-Z*depth,radius,radius,32);

    void Regulator()
    {
        // The tall case, gilt escapement, hinged glass and moving hands have separate pivots.
        var dial=P(0,2.034f,-.292f);
        Block(Navy,P(0,1.29f,0),P(1.13f,2.52f,.56f));
        Block(Plum,P(0,.84f,-.282f),P(.96f,1.21f,.028f));
        foreach(float y in new[]{.17f,1.48f,2.57f})
        {
            Block(0x754335,P(0,y,0),P(1.36f,.134f,.766f));
            Block(Gold,P(0,y+.045f,0),P(1.37f,.028f,.777f));
            Block(Amber,P(0,y-.056f,0),P(1.33f,.027f,.771f));
        }
        foreach(int s in Both)
        {
            var foot=P(.518f*s,.235f,-.31f);
            Rod(Teal,foot,foot+2.28f*Y,.094f,.068f,10);
            for(int j=0;j<7;j++)
            {
                var a=foot+Y*(.063f+.345f*j);
                Rod(Gold,a,a+.064f*Y,.101f,.092f,10);
            }
            for(int j=0;j<2;j++)
            {
                var edge=P(.704f*s,2.554f,.32f-j*.65f);
                Rod(0x894435,edge,P(0,2.98f,edge.z),.105f,.091f);
                Rod(Gold,edge-Y*.079f,P(0,2.901f,edge.z),.039f,.042f);
            }
            b.Face(paint,Y,C(Teal),P(.72f*s,2.6f,-.335f),P(.72f*s,2.6f,.335f),
                P(0,3.012f,.335f),P(0,3.012f,-.335f));
            Oval(Gold,s*.494f,.074f,0,.123f,.071f,.246f);
        }
        b.Face(paint,-Z,C(Plum),P(-.6f,2.608f,-.309f),P(0,2.962f,-.309f),P(.6f,2.608f,-.309f));
        Inlay(Ivory,P(0,2.797f,-.443f),X*.173f,-Y*.202f,8);
        b.Face(paint,Z,C(Plum),P(.6f,2.608f,.309f),P(0,2.962f,.309f),P(-.6f,2.608f,.309f));
        Inlay(Gold,P(0,2.773f,.324f),X*.115f,Y*.122f);
        // The case stands free of the workshop. Its service panels are visible on the return walk.
        foreach(int s in Both)
        {
            Block(0x754335,P(.502f*s,1.33f,.301f),P(.092f,2.26f,.081f));
            Block(Gold,P(.451f*s,1.33f,.314f),P(.021f,2.28f,.029f));
            Block(0x783c39,P(.564f*s,1.357f,0),P(.042f,2.27f,.415f));
            for(int j=0;j<4;j++)
                Block(Plum,P(.586f*s,1.319f,-.157f+.104f*j),P(.013f,2.183f,.017f));
            for(int j=0;j<3;j++)
            {
                var rivet=P(.502f*s,.384f+j*.97f,.345f);
                Oval(Amber,rivet.x,rivet.y,rivet.z,.027f,.027f,.014f,0,6);
            }
        }
        Block(Teal,P(0,.84f,.297f),P(.73f,1.035f,.055f));
        for(int i=0;i<5;i++)
            Block(Navy,P(0,.614f+i*.119f,.33f),P(.456f-.027f*Abs(i-2),.044f,.017f));
        Inlay(Ivory,P(0,2.027f,.318f),X*.331f,Y*.374f,8);
        Oval(0x964832,0,2.027f,.356f,.102f,.102f,.048f);
        Oval(Gold,0,2.027f,.409f,.061f,.061f,.021f,0,8);
        DialPlate(Gold,dial,.506f,.064f);
        DialPlate(Plum,dial-.066f*Z,.463f,.02f);
        DialPlate(Ivory,dial-.087f*Z,.434f,.02f);
        DialPlate(Teal,dial-.108f*Z,.279f,.01f);
        Inlay(Gold,dial-.119f*Z,X*.252f,-Y*.252f,12);
        for(int i=0;i<60;i++)
        {
            var d=P(Sin(i*PI/30),Cos(i*PI/30),0);
            var p=dial+d*.404f-.11f*Z;
            if(i%5==0) Rod(i%15==0?Rose:Navy,p,p-.098f*d,.019f,.009f,5);
            else Rod(Plum,p,p-.028f*d,.006f,.005f,4);
        }
        Finish("Regulator case");

        var pivot=P(.445f,0,0);
        Block(0x693938,pivot,P(.89f,1.08f,.072f));
        Block(Teal,pivot+P(0,.051f,-.053f),P(.721f,.685f,.037f));
        foreach(int s in Both)
        {
            Block(Gold,pivot+P(.37f*s,.05f,-.058f),P(.025f,.72f,.043f));
            Block(Gold,pivot+P(0,.05f+.35f*s,-.058f),P(.76f,.023f,.043f));
            Rod(Gold,P(.013f,s*.36f,0),P(.013f,s*.36f+.102f,0),.052f,.052f);
            Inlay(Ivory,pivot+P(.252f*s,.204f,-.08f),X*.039f,-Y*.067f);
        }
        Rod(Gold,pivot+P(0,.38f,-.093f),pivot+P(0,-.14f,-.093f),.017f,.017f);
        var bob=pivot+P(0,-.134f,-.11f);
        DialPlate(Gold,bob,.149f,.03f);
        DialPlate(Plum,bob-.032f*Z,.11f,.026f);
        Inlay(Ivory,bob-.06f*Z,X*.095f,-Y*.095f,8);
        Oval(Gold,.805f,-.394f,-.07f,.062f,.062f,.062f);
        Finish("Pendulum hatch");

        Rod(Ink,-Y*.061f,Y*.356f,.024f,.008f,5);
        Rod(Rose,X*.038f,-X*.253f,.034f,.009f,5);
        Oval(Gold,0,0,-.026f,.055f,.055f,.031f);
        Finish("Regulator hands");
    }

    void Keepsakes()
    {
        int[] lacquers={Navy,Rose,Teal};
        for(int i=0;i<3;i++)
        {
            Block(Gold,Y*.022f,P(.286f,.042f,.212f));
            Block(lacquers[i],Y*.085f,P(.271f,.102f,.201f));
            Block(Gold,Y*.145f,P(.284f,.026f,.21f));
            for(int j=0;j<6;j++)
                Block(Ivory,P((j-2.5f)*.031f,.164f,-.028f),P(.017f,.018f,.072f+.011f*j));
            Rod(Gold,P(.132f,.092f,0),P(.22f,.092f,0),.012f,.009f);
            for(int j=-1;j<2;j+=2)
            {
                Rod(Gold,P(.22f,.092f,0),P(.22f,.092f+j*.043f,0),.009f,.018f);
                Rod(Gold,P(j*.118f,.038f,-.088f),P(j*.118f,.142f,-.088f),.019f,.017f);
            }
            Rod(Gold,P(0,.148f,.061f),P(0,.263f,.061f),.012f,.008f);
            Inlay(Ivory,P(0,.271f,.047f),.085f*X,-.091f*Y,i+4);
            Inlay(Ivory,P(0,.271f,.066f),.085f*X,.091f*Y,i+4);
            Inlay(Ivory,P(0,.082f,-.103f),.044f*X,-.039f*Y,i+4);
            Finish("Music box "+i);
        }

        Block(Rose,Vector3.zero,P(.35f,.27f,.29f));
        Block(Gold,Vector3.zero,P(.07f,.28f,.301f));
        Block(Gold,Vector3.zero,P(.366f,.286f,.052f));
        foreach(int s in Both)
        {
            Oval(Gold,s*.061f,.17f,0,.078f,.033f,.038f,s*24,8);
            Oval(Plum,s*.072f,.174f,-.026f,.044f,.017f,.014f,s*24,6);
        }
        Oval(Ivory,0,.173f,-.008f,.041f,.042f,.038f);
        Finish("Ribbon parcel");

        // Fold and wax seal face upwards. The paper remains readable from either side.
        Block(Ivory,Vector3.zero,P(.62f,.041f,.4f));
        b.Face(paint,Y,C(0xd19a73),P(-.311f,.022f,.2f),P(0,.023f,-.074f),P(.311f,.022f,.2f));
        b.Face(paint,Y,C(Snow),P(-.31f,.027f,.2f),P(0,.034f,-.055f),P(.31f,.027f,.2f));
        Rod(Rose,Y*.027f,Y*.05f,.061f,.055f,10);
        Inlay(Ivory,Y*.051f,X*.039f,-Z*.039f);
        Finish("Wax seal");

        Block(0x613543,P(0,0,-.36f),P(1.05f,.159f,.769f));
        for(int j=0;j<5;j++)
            Block(j%2==0?0x8e4a3e:0xa46041,P(0,.083f,-.057f-.152f*j),P(1.02f,.026f,.145f));
        foreach(int s in Both)
        {
            Block(Gold,P(.342f*s,0,-.361f),P(.089f,.222f,.78f));
            for(int j=0;j<3;j++)
                Oval(Amber,.342f*s,.111f,-.1f-.256f*j,.03f,.016f,.03f,0,6);
        }
        Inlay(Ivory,P(0,.102f,-.361f),X*.21f,-Z*.197f,8);
        Finish("Walnut lid");
    }

    void Roadside()
    {
        // The post keeps its trigger and the arrow points west on both sides.
        Profile(0x7f4532,(0,.129f,.115f,0),(.21f,.106f,.109f,0),(.53f,.084f,.083f,.011f),
            (1.29f,.092f,.086f,0),(1.86f,.087f,.093f,0),(2.09f,.084f,.077f,0));
        foreach(int s in Both)
        {
            Rod(0x593643,P(.04f*s,.273f,-.084f),P(.019f*s,.83f,-.08f),.011f,.006f,4);
            Rod(Amber,P(.069f*s,1.21f,-.047f),P(.38f*s,1.427f,-.114f),.043f,.031f);
        }
        foreach(float y in new[]{.16f,1.26f,1.91f})
            Rod(Gold,Y*(y-.042f),Y*(y+.042f),.122f,.117f,10);
        Oval(Snow,0,2.1f,0,.171f,.11f,.175f);
        Block(Rose,P(0,1.57f,-.12f),P(1.57f,.333f,.137f));
        foreach(int s in Both)
        {
            Rod(Gold,P(-.99f,1.57f,-.12f),P(-.59f,1.57f+s*.314f,-.12f),.103f,.068f);
            Block(Plum,P(0,1.57f+s*.137f,-.12f),P(1.554f,.027f,.16f));
            foreach(float z in new[]{-.203f,-.04f})
            {
                for(int j=0;j<3;j++)
                {
                    var p=P(.15f-j*.318f,1.57f,z);
                    Rod(Ivory,p,p+P(.17f,s*.103f,0),.035f,.017f,5);
                }
                Oval(Gold,.637f,1.57f+.077f*s,z,.029f,.029f,.024f,0,6);
            }
        }
        Oval(Snow,.09f,1.75f,-.121f,.699f,.071f,.105f);
        Rod(0xbde9ff,P(.69f,1.76f,-.221f),P(.674f,1.53f,-.227f),.04f,.004f);
        Inlay(Gold,P(0,1.025f,-.104f),.123f*X,-.19f*Y);
        Finish("Turned vane");

        Profile(0x743c36,(0,.24f,.24f,0),(.18f,.22f,.22f,0),(.31f,.134f,.134f,0),
            (.76f,.116f,.116f,0),(.96f,.176f,.176f,0),(1,.31f,.31f,0),(1.095f,.31f,.31f,0));
        foreach(float y in new[]{.21f,.865f,1.082f})
        {
            float r=y>1?.322f:.202f;
            Rod(Gold,Y*y,Y*(y+.052f),r,r-.017f,12);
        }
        Profile(Gold,(1.13f,.23f,.23f,0),(1.185f,.189f,.189f,0),(1.27f,.163f,.163f,0),(1.35f,.078f,.078f,0));
        Rod(Plum,Y*1.35f,Y*1.423f,.036f,.039f);
        Oval(Rose,0,1.442f,0,.074f,.041f,.074f);
        for(int i=0;i<6;i++)
        {
            float a=PI*i/3;
            var d=P(Cos(a),0,Sin(a));
            Inlay(Ivory,d*.139f+Y*.53f,Vector3.Cross(Y,d)*.06f,Y*.161f);
        }
        Finish("Carillon");

        // A faceted centre and alternating long rays give each flash a clear silhouette.
        Oval(0xffffff,0,0,0,.44f,.44f,.36f);
        for(int i=0;i<8;i++)
        {
            var d=P(Cos(i*PI/4),Sin(i*PI/4),0);
            Rod(i%2==0?Ivory:Gold,d*.24f,d*(i%2==0?.91f:.63f),.144f,.011f,5);
        }
        Finish("Signal star");
    }

    void Hazards()
    {
        for(int j=0;j<2;j++)
        {
            for(int i=0;i<7;i++)
            {
                float a=i*PI/3.5f;
                Vector3 Point(float h,float radius,float t)=>P(Cos(t)*radius,h,Sin(t)*radius);
                var low=Point(-.29f,.42f,a);
                var high=Point(.264f+.09f*Sin(i*7),.38f,a+.23f);
                var next=Point(.264f+.09f*Sin((i+1)%7*7),.38f,a+PI/3.5f+.23f);
                var side=Point(-.29f,.42f,a+PI/3.5f);
                b.Face(paint,low,C(i%2==0?Ink:Navy),low,high,next,side);
                b.Face(paint,-Y,C(Ink),low,side,-Y*.49f);
                b.Face(paint,Y,C(i%2==0?Plum:Ink),high,next,P(-.04f,.47f,.05f));
                if(i%2==0)
                {
                    var edge=Vector3.Lerp(low,high,.66f)*1.045f;
                    Rod(j==0?Amber:Rose,low*1.012f,edge,.01f,.036f,4);
                    Rod(j==0?Gold:Amber,edge,high*1.036f,.036f,.013f,4);
                }
            }
            Finish(j==0?"Hot coal":"Cold cinder");
        }
        // A double-ended shard is readable in either direction of travel.
        foreach(int s in Both)
        {
            Rod(0x50cde6,X*.092f*s,X*.443f*s,.083f,.003f,5);
            Rod(Ivory,P(.093f*s,.074f,0),P(.404f*s,.009f,0),.013f,.003f,4);
        }
        Rod(0x287aca,-X*.095f,X*.095f,.084f,.084f,5);
        Finish("Rime dart");

        Profile(0x59d5ff,(-.313f,.004f,.004f,0),(.92f,.189f,.189f,0),(1.24f,.258f,.258f,0),(1.443f,.152f,.152f,0));
        for(int i=0;i<6;i++)
        {
            var d=P(Cos(i*PI/3),0,Sin(i*PI/3));
            Rod(i%2==0?Snow:0x9fe5ff,Y*1.27f+d*.17f,Y*(.44f+.26f*Sin(i))+d*.232f,.084f,.007f,5);
        }
        Finish("Vault lance");

        // Unit-width telegraph. Its perimeter scales with the actual strike radius.
        for(int j=0;j<32;j++)
        {
            Vector3 V(int i,float r)=>P(Cos(i*PI/16),0,Sin(i*PI/16))*r;
            b.Face(paint,Y,C(0xffffff),V(j,.435f),V(j,.5f),V(j+1,.5f),V(j+1,.435f));
            if(j%4==0)
                b.Face(paint,Y,C(0xffffff),V(j,.415f),V(j+1,.415f),V(j,.29f));
        }
        Inlay(0xffffff,Y*.004f,X*.239f,-Z*.239f);
        Finish("Impact ring");

        // Keep the sole and heel separate so completed steps can change colour.
        for(int j=0;j<2;j++)
        {
            for(int i=0;i<3;i++)
            {
                float width=(i==1?.5f:.42f)*(j==0?.96f:1);
                var p=Z*((i-1)*.307f);
                b.Face(paint,Y,C(0xffffff),p-X*width-Z*.115f,p+X*width-Z*.115f,
                    p+X*width+Z*.115f,p+Z*.159f,p-X*width+Z*.115f);
            }
            Finish(j==0?"Heel tread":"Sole tread");
        }
    }

    void Letters()
    {
        // Wide bevels, enamel fronts and gilded edges baked around the collider centre.
        foreach(char letter in "CHA")
        {
            void Stroke(float x,float y,float a,float h)
            {
                var start=P(x,y,0);
                var end=P(a,h,0);
                Rod(Plum,start,end,.249f,.249f,8);
                foreach(int s in Both)
                {
                    Rod(Gold,start+Z*(.124f*s),end+Z*(.124f*s),.203f,.203f,8);
                    Rod(Rose,start+Z*(.216f*s),end+Z*(.216f*s),.141f,.141f,8);
                    Oval(Ivory,x,y,.352f*s,.039f,.039f,.015f,0,6);
                }
            }
            if(letter=='C')
            {
                Stroke(.649f,.795f,-.39f,.795f);
                Stroke(-.39f,.795f,-.611f,.536f);
                Stroke(-.611f,.536f,-.611f,-.536f);
                Stroke(-.611f,-.536f,-.39f,-.795f);
                Stroke(-.39f,-.795f,.655f,-.795f);
            }
            else
            {
                bool apex=letter=='A';
                foreach(int s in Both)
                    Stroke(s*.606f,-.939f,s*(apex?.07f:.606f),.939f);
                Stroke(apex?-.361f:-.61f,-.113f,apex?.361f:.61f,-.113f);
            }
            if(letter=='C') Oval(Snow,0,.983f,0,.561f,.064f,.186f);
            else foreach(int s in Both)
                Oval(Snow,s*(letter=='A'?.078f:.603f),.944f,0,.207f,.091f,.246f);
            Finish("Echo "+letter);
        }
    }
}
