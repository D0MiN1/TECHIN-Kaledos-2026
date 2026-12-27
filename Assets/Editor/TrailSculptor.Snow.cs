using UnityEngine;
using static UnityEngine.Mathf;

internal sealed partial class TrailSculptor
{
    // Single closed shells for the existing soft-edge vapor shader.
    void Clouds()
    {
        for(int variant=0;variant<3;variant++)
        {
            const int segments=12;
            var rows=new (Vector3[],Color)[7];
            for(int j=0;j<rows.Length;j++)
            {
                float a=PI*((j+1)/8f-.5f);
                var loop=StorybookMesh.Ring(Y*Sin(a)*.493f,.475f*Cos(a),.475f*Cos(a),segments);
                for(int k=0;k<segments;k++)
                {
                    float t=k*PI/6;
                    float r=1+.088f*Cos(t*3+a*2+variant)+.04f*Sin(t*5-variant);
                    loop[k].x=loop[k].x*r+.064f*Sin(a*2+variant)*Cos(a);
                    loop[k].z=loop[k].z*r+.025f*Sin(a*4);
                }
                rows[j]=(loop,Color.white);
            }
            b.Shell(paint,rows,-Y*.5f,Y*.5f);
            Finish(new[]{"Chimney soot","Emerald veil","Vault smoke"}[variant]);
        }
    }

    void Snowcraft()
    {
        Clouds();
        // One continuous snow profile per jump instead of eleven intersecting spheres.
        // Each end falls away just beyond the edge of the box collider.
        for(int bank=0;bank<2;bank++)
        {
            Vector3 Shoulder(int i,int band)
            {
                float x=(i-14)*.383f;
                float crest=.641f+.083f*Sin(i*1.16f+bank*3)+.059f*Cos(i*.64f+bank);
                float taper=Clamp01((5.42f-Abs(x))/.58f);
                float z=.132f*Sin(i*.53f+bank)+.049f*Cos(i*1.32f);
                (float u,float v)=band switch
                {
                    0=>(-.62f,-.2f),1=>(-.56f,.29f),2=>(-.36f,.81f),3=>(-.09f,1f),
                    4=>(.24f,.94f),5=>(.49f,.65f),_=>(.63f,-.2f)
                };
                return P(x,crest*v*taper-.36f,z+u*taper*(1+.18f*Cos(i*.81f+bank)));
            }
            int[] dyes={0x7488bb,0xadc4ed,0xeaf0ff,0xffffff,0xf6fcff,0xbacdee,0x818dc1};
            for(int i=0;i<28;i++)
            for(int j=0;j<6;j++)
            {
                b.Face(paint,Y,C(Snow),Shoulder(i,j),Shoulder(i+1,j),Shoulder(i+1,j+1),Shoulder(i,j+1));
                b.PaintLast(C(dyes[j]),C(dyes[j]),C(dyes[j+1]),C(dyes[j+1]));
            }
            // Rounded wind lips and powder settling on the sheltered side.
            for(int i=0;i<9;i++)
            {
                float t=i*4.29f+bank*2;
                float x=(i-4)*1.087f;
                int s=i%3==0?1:-1;
                float z=s*(.451f+.109f*Sin(t));
                float h=.244f+.115f*Cos(t);
                Oval(i%2==0?0xcadffa:0xe4efff,x,-.246f,z,.83f+.29f*Sin(t),h,.37f+.068f*Cos(t),5*Sin(t),9);
                Oval(Snow,x+.267f,-.303f,z*1.54f,.39f,.128f,.267f,0,7);
                Oval(0xe4f6ff,x-.259f,-.319f,z*1.92f,.124f,.074f,.112f,0,6);
            }
            Finish("Crosswind "+bank);
        }

        // A snow-capped deflector. Coordinates are normalized to the original sphere.
        Profile(0x535777,(-.49f,.4f,.44f,0),(.01f,.499f,.496f,0),(.31f,.418f,.389f,.022f),(.46f,.19f,.17f,0));
        Profile(Snow,(.239f,.446f,.431f,0),(.302f,.46f,.422f,0),(.46f,.29f,.28f,.037f),(.519f,.064f,.107f,.029f));
        for(int i=0;i<6;i++)
        {
            var dir=P(Cos(i*PI/3),0,Sin(i*PI/3));
            Rod(0x9fe5ff,dir*.423f+Y*.29f,dir*.493f+Y*(.096f+.05f*Cos(i*8)),.052f,.004f,5);
        }
        Finish("Avalanche outcrop");

        Oval(Snow,0,.053f,0,.255f,.207f,.255f,0,7);
        Oval(0xbde5ff,-.169f,0,.086f,.166f,.147f,.234f,16,6);
        Oval(Ivory,.207f,.135f,.14f,.104f,.124f,.11f,-27,6);
        Finish("Snow plume");

        // A broken edge and a folded shoulder give the dark patch a visible lip.
        for(int i=0;i<16;i++)
        {
            Vector3 Edge(int j,float r,float y)
            {
                float a=j*PI/8;
                var d=P(Cos(a),0,Sin(a));
                return d*(r*(.94f+.055f*Sin(a*5)))+Y*y;
            }
            var p=Edge(i,.85f,.016f); var q=Edge(i+1,.85f,.016f);
            b.Face(paint,Y,C(Ink),Vector3.zero,p,q);
            b.Face(paint,Y,C(i%2==0?0x59abc8:0xc2f8ff),p,q,Edge(i+1,1,.026f),Edge(i,1,.036f));
        }
        Finish("Ice break");

        // Soft underside behind the tread. Keep the two stamp pivots independent.
        b.Face(paint,Y,C(0x104b54),StorybookMesh.Ring(Vector3.zero,.5f,.5f,14));
        Finish("Print border");

        // The orphaned sock follows the existing knee and animated ankle socket.
        Profile(Ivory,(-.077f,.062f,.099f,.021f),(-.035f,.083f,.137f,.012f),(.041f,.076f,.109f,-.022f),
            (.08f,.068f,.067f,-.032f),(.159f,.067f,.069f,-.032f));
        Oval(Rose,0,-.021f,.112f,.073f,.052f,.044f,0,8);
        for(int j=0;j<2;j++)
            Rod(Rose,P(0,.093f+.04f*j,-.032f),P(0,.107f+.04f*j,-.032f),.07f,.07f,12);
        Finish("Wool sock");
    }

    void SmallProps()
    {
        // Chest is built in unit space to reuse the existing solid body's dimensions.
        Block(Teal,Vector3.zero,Vector3.one);
        foreach(int s in Both)
        {
            Block(Gold,Y*(.424f*s),P(1.02f,.071f,1.02f));
            Block(Plum,X*(.341f*s),P(.077f,1,1.04f));
            Block(Gold,X*(.341f*s),P(.023f,1,1.058f));
            for(int j=0;j<3;j++)
                Oval(Ivory,.34f*s,.31f-.31f*j,-.537f,.023f,.034f,.019f,0,6);
            Inlay(Ivory,P(.183f*s,.004f,-.51f),X*.066f,-Y*.129f);
        }
        Oval(Gold,0,.229f,-.525f,.119f,.177f,.043f);
        Oval(Plum,0,.268f,-.566f,.037f,.052f,.016f);
        Rod(Plum,P(0,.249f,-.567f),P(0,.143f,-.567f),.016f,.031f);
        Finish("Keepsake box");

        Block(Ivory,Vector3.zero,P(.63f,.019f,.44f));
        foreach(int s in Both)
            Rod(0xe4b374,P(-.31f,.016f,.218f*s),P(.31f,.016f,.218f*s),.026f,.024f);
        for(int i=0;i<4;i++)
        {
            float z=.14f-.066f*i;
            for(int j=0;j<3;j++)
            {
                var p=P(-.244f+.136f*j,.013f,z);
                Rod(Plum,p,p+X*(.105f+.019f*Cos(i+j*3)),.008f,.005f,4);
            }
        }
        Rod(Rose,P(.193f,.011f,-.122f),P(.193f,.032f,-.122f),.056f,.048f,9);
        Inlay(Gold,P(.193f,.034f,-.122f),X*.032f,-Z*.032f);
        Finish("Old parchment");

        // Small sepia mount behind the clock hatch. The enlarged print is drawn by the journal.
        Block(Ivory,Vector3.zero,P(.631f,.437f,.023f));
        Block(0x9c6a50,P(0,.021f,-.014f),P(.557f,.341f,.011f));
        Inlay(Ivory,P(0,.121f,-.021f),X*.064f,-Y*.063f);
        foreach(int s in Both)
        {
            Oval(0x4c3043,s*.116f,-.08f,-.024f,.074f,.064f,.009f,0,8);
            Oval(0x4c3043,s*.116f,.015f,-.024f,.047f,.049f,.008f,0,8);
        }
        Finish("Sepia mount");

        // Shards, chips and the glints over the snow share the opaque painted material.
        for(int j=0;j<2;j++)
        {
            b.Shell(paint,new[]{(StorybookMesh.Ring(Vector3.zero,.091f,.059f,5),C(j==0?0xffffff:Ink))},
                P(-.035f,-.082f,0),P(.062f,.134f,.03f));
            Finish(j==0?"Enamel chip":"Soot chip");
        }
        Inlay(Ivory,Vector3.zero,.051f*X,.065f*Y);
        Inlay(Ivory,Vector3.zero,.051f*X,-.065f*Y);
        Inlay(Gold,Vector3.zero,.048f*Z,.065f*Y);
        Inlay(Gold,Vector3.zero,.048f*Z,-.065f*Y);
        Finish("Star spark");

        foreach(int s in Both)
        {
            Rod(Gold,P(0,0,.62f),P(s*.155f,0,.18f),.043f,.025f,5);
            Rod(Ivory,P(0,0,.07f),P(s*.14f,0,-.42f),.034f,.014f,5);
        }
        Finish("Slide chevron");

        for(int i=0;i<6;i++)
        {
            var d=P(Cos(PI*i/3),0,Sin(PI*i/3));
            var v=Vector3.Cross(Y,d);
            var p=d*.305f;
            b.Face(paint,Y,C(Navy),d*.106f,p-v*.036f,p+v*.028f);
            b.Face(paint,Y,C(0x295499),p-v*.036f,p+v*.028f,d*.493f+v*.107f);
            b.Face(paint,Y,C(Ivory),p,p+v*.022f,d*.441f-v*.094f);
        }
        Finish("Fissure");
    }
}
