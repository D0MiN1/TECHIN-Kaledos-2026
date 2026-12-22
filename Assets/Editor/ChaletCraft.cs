using UnityEngine;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class Atlas
{
    // One vertex-painted surface for wood, enamel and cloth, plus brass and translucent-coloured glass.
    sealed class Craft
    {
        public readonly StorybookMesh mesh=new();
        public readonly Material paint=Cel("Fabric"),light=Cel("Starlight"),brass=Cel("Metal");
        public readonly Color walnut=Hex("593040"),cedar=Hex("A95039"),honey=Hex("E38A4D"),
            pine=Hex("156265"),blue=Hex("26345A"),cream=Hex("FFF0BE"),ruby=Hex("C93348"),
            ebony=Hex("321F38"),sage=Hex("4BA697"),amber=Hex("FFD57A"),frost=Hex("CDEBFF");

        public void Block(Color tint,float x,float y,float z,float w,float h,float d,Material m=null)=>
            mesh.Box(m?m:paint,P(x,y,z),P(w,h,d),tint);

        public void Rod(Color tint,Vector3 start,Vector3 end,float r,float top,int sides=6,Material m=null)=>
            mesh.Beam(m?m:paint,start,end,r,top,sides,tint);

        public void Stud(Vector3 p,float r,Material m=null,Color? tint=null)
        {
            mesh.Loft(m?m:brass,new[]{Ring(p-Vector3.up*r,.46f*r,.46f*r,7),Ring(p,r,r,7),
                Ring(p+Vector3.up*r,.39f*r,.39f*r,7)},tint??White);
        }

        public void Hoop(Vector3 p,Vector3 u,Vector3 v,float inner,Color tint,Material m,int steps=32)
        {
            Vector3 On(int i)=>u*Cos(i*2*PI/steps)+v*Sin(i*2*PI/steps);
            Vector3 n=Vector3.Cross(u,v);
            for(int i=0;i<steps;i++)
            {
                var a=On(i); var b=On(i+1);
                mesh.Face(m,n,tint,p+a,p+b,p+b*inner,p+a*inner);
            }
        }

        public void Star(Vector3 p,Vector3 x,Vector3 y,Color tint,Material m,int rays=4)
        {
            Vector3 Corner(int i)=>(x*Cos(PI*i/rays)+y*Sin(PI*i/rays))*((i&1)==0?1:.3f);
            var n=Vector3.Cross(x,y);
            for(int i=0;i<rays*2;i++)
                mesh.Face(m,n,i%2==0?tint:tint*.83f,p,p+Corner(i),p+Corner(i+1));
        }

        public void Candle(Vector3 p,float h)
        {
            Rod(White,p,p+Vector3.up*.034f,.064f,.044f,8,brass);
            Rod(cream,p+Vector3.up*.034f,p+Vector3.up*h,.033f,.027f,8);
            var tip=p+Vector3.up*h;
            Rod(amber,tip,tip+P(.012f,.082f,0),.026f,.003f,6,light);
        }
    }

    static StorybookMesh Panel(int s)
    {
        var c=new Craft();
        c.Block(c.walnut,0,.881f,0,.525f,1.756f,.067f);
        // Everything including the pulls fits in the 16 cm wall pocket.
        foreach(int front in new[]{-1,1})
        {
            float Z(float depth)=>front*depth;
            c.Block(c.cedar,0,.882f,Z(.036f),.49f,1.704f,.011f);
            for(int j=0;j<4;j++)
                c.Block(j%2==0?c.pine:Hex("1A7375"),(j-1.5f)*.104f,.89f,Z(.044f),.101f,1.565f,.009f);
            foreach(int k in new[]{-1,1})
            {
                c.Block(c.honey,k*.223f,.878f,Z(.045f),.022f,1.64f,.018f);
                c.Block(White,k*.205f,.874f,Z(.051f),.01f,1.56f,.009f,c.brass);
            }
            foreach(float y in new[]{.114f,.744f,1.66f})
            {
                c.Block(c.walnut,0,y,Z(.052f),.504f,.064f,.012f);
                c.Block(White,0,y,Z(.061f),.491f,.014f,.009f,c.brass);
                c.Rod(White,P(s*.154f,y,Z(.062f)),P(s*.154f,y,Z(.075f)),.023f,.015f,6,c.brass);
            }
            // Two halves form a single illuminated, leaded lozenge.
            Vector3 Glass(float x,float y,float d)=>P(s*(x-.2625f),y,Z(d));
            var n=Vector3.forward*front;
            c.mesh.Face(c.brass,n,White,Glass(0,.866f,.055f),Glass(.393f,1.216f,.055f),Glass(0,1.623f,.055f));
            c.mesh.Face(c.light,n,c.amber,Glass(.023f,.942f,.057f),Glass(.342f,1.221f,.057f),Glass(.023f,1.538f,.057f));
            for(int i=0;i<2;i++)
                c.Rod(c.walnut,Glass(.015f,i==0?1.061f:1.393f,.062f),Glass(.178f,1.224f,.062f),.012f,.011f,4);
            c.Rod(c.walnut,Glass(.01f,1.224f,.062f),Glass(.355f,1.224f,.062f),.011f,.013f,4);
            c.Star(P(0,.423f,Z(.053f)),Vector3.right*.127f,n.z*Vector3.up*.213f,c.amber,c.light);
            float pull=-s*.131f;
            c.Block(c.ebony,pull,.818f,Z(.057f),.074f,.208f,.015f);
            c.Rod(White,P(pull,.755f,Z(.068f)),P(pull,.881f,Z(.068f)),.013f,.013f,8,c.brass);
        }
        return c.mesh;
    }

    static StorybookMesh Frontispiece()
    {
        var c=new Craft();
        var back=Vector3.back;
        // A deep, layered rose window. Warm and cold glass share the compass on the dial plinths.
        var centre=P(0,3.34f,-1.69f);
        c.Rod(c.walnut,centre-back*.155f,centre,.62f,.60f,32);
        c.Rod(c.blue,centre,centre+back*.053f,.55f,.515f,32);
        void Rim(float r,float inset,float depth,Material m,Color color)=>
            c.Hoop(centre+back*depth,Vector3.left*r,Vector3.up*r,inset,color,m);
        Rim(.585f,.96f,.028f,c.brass,White);
        Rim(.499f,.925f,.058f,c.brass,White);
        Rim(.363f,.962f,.061f,c.light,c.amber);
        for(int i=0;i<12;i++)
        {
            float a=PI*i/6;
            var u=P(Sin(a),Cos(a),0); var v=P(Cos(a),-Sin(a),0);
            var p=centre+back*.066f;
            c.mesh.Face(c.light,back,i%3==0?c.cream:i%2==0?c.amber:Hex("65D6DF"),
                p+u*.181f,p+u*.318f+v*.071f,p+u*.444f,p+u*.318f-v*.071f);
            c.Stud(centre+u*.543f+back*.043f,.025f);
        }
        c.Star(centre+back*.073f,Vector3.left*.319f,Vector3.up*.319f,White,c.brass,8);
        c.Star(centre+back*.078f,Vector3.left*.246f,Vector3.up*.246f,c.cream,c.light);
        c.Stud(centre+back*.092f,.065f,c.light,c.amber);
        foreach(int s in new[]{-1,1})
        {
            // Snow boxes planted with layered fir sprays and winter berries.
            float x=1.25f*s;
            c.Block(c.walnut,x,.763f,-1.741f,.958f,.193f,.277f);
            c.Block(c.cedar,x,.76f,-1.883f,.903f,.117f,.024f);
            c.Block(White,x,.812f,-1.902f,.934f,.019f,.02f,c.brass);
            foreach(int side in new[]{-1,1})
            {
                c.Block(c.walnut,x+side*.317f,.703f,-1.875f,.064f,.24f,.08f);
                c.Stud(P(x+side*.317f,.747f,-1.922f),.023f);
                float post=x+side*.41f;
                c.Block(c.honey,post,1.428f,-1.721f,.052f,.951f,.057f);
                c.Rod(White,P(post,1.89f,-1.771f),P(x+side*.226f,1.893f,-1.771f),.013f,.013f,5,c.brass);
                // Rear window mullions and corner braces.
                c.Block(c.walnut,s*1.18f+side*.421f,1.411f,1.688f,.071f,1.08f,.095f);
                c.Rod(c.walnut,P(2.051f*s,1.957f,side*1.36f),P(2.051f*s,2.52f,side*.73f),.073f,.072f);
                c.Block(c.walnut,2.05f*s,1.36f,side*1.384f,.114f,2.37f,.123f);
                c.Block(c.cedar,s*2.081f,1.45f,.12f+side*.501f,.095f,1.137f,.079f);
            }
            for(int j=-4;j<=4;j++)
            {
                var root=P(x+j*.098f,.934f,-1.842f);
                c.Rod(j%2==0?c.pine:c.sage,root,root+P(j*.027f,.101f+.044f*Cos(j*3),-.035f),.058f,.005f,5);
                c.Rod(c.pine,root,root+P(.087f,.08f,-.076f),.044f,.004f,5);
                if(j%2==0)c.Stud(root+P(.047f,.051f,-.064f),.039f,c.paint,c.ruby);
            }
            c.Block(c.walnut,s*1.18f,1.411f,1.717f,.048f,.97f,.055f);
            c.Block(c.walnut,s*1.18f,1.471f,1.717f,.813f,.052f,.055f);
            c.Block(c.cedar,s*2.064f,.881f,.12f,.231f,.13f,1.177f);
            c.Block(c.frost,s*2.102f,.963f,.12f,.237f,.071f,1.212f);
            c.Block(c.honey,s*.596f,1.213f,-1.753f,.046f,1.751f,.04f);
            foreach(float h in new[]{.418f,1.91f})
                c.Block(White,s*.59f,h,-1.735f,.166f,.047f,.091f,c.brass);
            // Follow the swept eaves with stepped corbels and a hanging light chain.
            Vector3 Garland(int j)=>P(s*(.29f+j*.212f),2.75f-.31f*Sin(j*PI/9),-1.864f);
            for(int j=0;j<9;j++)
            {
                var p=Garland(j);
                c.Rod(c.pine,p,Garland(j+1),.039f,.041f);
                c.Rod(c.pine,p,Garland(j+1)+P(.098f*s,-.067f,-.067f),.054f,.006f,5);
                var bulb=p+P(0,-.091f,-.016f);
                c.Rod(White,p,bulb,.012f,.009f,5,c.brass);
                c.Stud(bulb,j%2==0?.045f:.031f,c.light,j%2==0?c.amber:c.cream);
            }
            c.Rod(c.walnut,P(1.91f*s,2.02f,-1.7f),P(2.29f*s,2.59f,-1.8f),.078f,.089f);
            c.Rod(White,P(.44f*s,2.91f,-1.75f),P(1.141f*s,2.91f,-1.75f),.018f,.012f,5,c.brass);
            c.Star(P(s*1.127f,2.91f,-1.76f),Vector3.left*.082f,Vector3.up*.122f,c.amber,c.light);
        }
        foreach(float height in new[]{4.59f,4.87f})
            c.Block(c.walnut,1.02f,height,.72f,.609f,.061f,.65f);
        return c.mesh;
    }
}
