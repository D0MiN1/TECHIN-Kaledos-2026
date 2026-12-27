using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

// Add modelling to the existing painted meshes without changing the material slots,
// instances, interaction pivots, prefab overrides or physics hierarchy.
internal sealed partial class WinterFinish
{
    [MenuItem("TECHIN/Art/Finish homes and village")]
    static void Village()
    {
        var work=new WinterFinish();
        work.Apply("Storybook/Gilt gable refuge",6672,work.Cabin);
        work.Apply("World/Atlas/Hearth rafters",408,work.Rafters);
        work.Apply("World/Atlas/Winter tracery",8298,work.RoseWindow);
        work.Apply("World/Atlas/Hearth room",480,work.Runner);
        work.Apply("World/Atlas/Hearth and joinery",8205,work.Mantel);
        work.Apply("World/Atlas/East leaf",1308,()=>work.Door(1));
        work.Apply("World/Atlas/West leaf",1308,()=>work.Door(-1));
        work.Apply("World/Atlas/Toymaker suite",3592,()=>work.Trade(0,Ruby));
        work.Apply("World/Atlas/Scribe suite",2816,()=>work.Trade(1,0x765198));
        work.Apply("World/Atlas/Ranger suite",3028,()=>work.Trade(2,Pine));
        work.Apply("World/Atlas/Sailor suite",2470,()=>work.Trade(3,0x357eb4));
        work.Apply("World/Atlas/Clockmaker suite",3252,()=>work.Trade(4,Plum));
        work.Apply("World/Atlas/Astronomer suite",4032,()=>work.Trade(5,0x273b7a));
        work.Apply("Toon/Chalet trim 1",14992,()=>work.Shutters(-11,5,1.87f,8,0));
        work.Apply("Toon/Chalet trim 2",14992,()=>work.Shutters(8,5,1.54f,-11,1));
        work.Apply("Toon/Chalet trim 3",14992,()=>work.Shutters(15,-3,1.24f,-37,2));
        work.Apply("Toon/Chalet trim 4",14992,()=>work.Shutters(-13,-6,1.4f,29,3));
        work.Apply("Toon/Courier Ribbon",336,work.Scarf);
        work.Apply("World/Atlas/Post rider",498,work.Postmaster);
        work.Apply("Toon/Yule joinery",21872,work.Satchel);
        work.Apply("World/Atlas/Bell tower",1332,work.Tower);
        work.Apply("Toon/Campanile trim",23040,work.Beacon);
        work.Apply("Toon/Festival spruce lights",41896,work.Spruce);
        work.Apply("Toon/Northstar paving",1476,work.Paving);
        work.Apply("World/Atlas/Compass rose",352,work.Compass);
        work.Apply("Toon/Glass spring",252,work.Pool);
        work.Apply("Toon/Snow scallops",25872,work.Shore);
        work.Apply("Toon/Village rampart",16520,work.Rampart);
        work.Apply("Toon/Solstice regalia",11004,work.Wreaths);
        work.Apply("World/Atlas/01 Starlight Square garland 195",1332,()=>work.Festoon(0));
        work.Apply("World/Atlas/01 Starlight Square garland 196",1332,()=>work.Festoon(1));
        work.Apply("World/Atlas/01 Starlight Square garland 197",1332,()=>work.Festoon(2));
        work.Apply("World/Atlas/04 Clockmakers Court garland 138",1332,()=>work.Festoon(3));
        AssetDatabase.SaveAssets();
    }

    void Cabin()
    {
        // Chunky rear braces and a carved fascia replace the plain back wall.
        foreach(int s in Both)
        {
            Bar(3,P(1.87f*s,.17f,1.589f),P(1.88f*s,2.669f,1.589f),.094f,.109f);
            Line(3,.061f,White,P(s*.13f,.381f,1.605f),P(s*.628f,.955f,1.605f),P(s*.628f,2.416f,1.605f));
            Box(1,P(1.18f*s,2.084f,1.656f),P(1.228f,.169f,.209f));
            Puff(5,P(s*1.173f,2.174f,1.67f),.693f,.104f,.176f);
            Box(3,P(s*1.18f,1.43f,1.73f),P(.044f,1.102f,.063f));
            Box(3,P(s*1.18f,1.46f,1.73f),P(.908f,.049f,.065f));
            for(int j=0;j<5;j++)
            {
                float y=.387f+.423f*j;
                Box(0,P(s*1.965f,y,1.472f),P(.201f,.183f,.327f));
            }
        }
        Box(3,P(0,2.422f,1.612f),P(4.086f,.156f,.164f));
        Frost(6,P(0,1.519f,1.605f),.413f);
    }

    void Rafters()
    {
        for(int i=-3;i<=3;i++)
            Box(0,P(i*.537f,2.461f,0),P(.097f,.105f,3.051f),i%2==0?White:Ice);
        foreach(int side in Both)
        foreach(int end in Both)
            Bar(1,P(side*1.783f,2.012f,end*.961f),P(side*1.363f,2.41f,end*.961f),.057f,.068f,White,5);
    }

    void RoseWindow()
    {
        for(int i=0;i<12;i++)
        {
            var a=i*PI/6;
            var p=P(.642f*Cos(a),3.34f+.642f*Sin(a),-1.719f);
            Jewel(1,p,.033f);
            if(i%3==0) Star(2,p-Z*.042f,X*.053f,-Y*.076f,4,Cream);
        }
        foreach(int s in Both)
            Line(0,.026f,Plum,P(s*.644f,3.347f,-1.691f),P(s*1.003f,3.066f,-1.691f),P(s*1.347f,3.066f,-1.691f));
    }

    void Door(int s)
    {
        foreach(int k in Both)
        {
            float depth=k*.071f;
            for(int i=0;i<4;i++)
            {
                float x=(i-1.5f)*.104f;
                Line(1,.007f,White,P(x-.041f,.177f,depth),P(x,.222f,depth),P(x+.041f,.177f,depth));
            }
            // The ring moves with the leaf and both halves of the arch line up when shut.
            var p=P(-s*.135f,.817f,depth+k*.016f);
            Puff(1,p,.033f,.031f,.019f);
            Hoop(1,p-Y*.043f,.044f*X,.05f*Y,.008f,White,10);
            Line(0,.012f,Brass,P(-s*.265f,1.661f,depth),P(s*.066f,1.631f,depth),P(s*.209f,1.546f,depth));
        }
    }

    void Runner()
    {
        // Embroidered rug and two rows of woven ends.
        Star(3,P(0,.294f,-.2f),.521f*X,-Z*.66f,8);
        Star(4,P(0,.298f,-.2f),.265f*X,-Z*.355f,4);
        foreach(int s in Both)
        {
            for(int i=-7;i<=7;i++)
                Box(4,P(i*.092f,.278f,-.2f+s*.971f),P(.049f,.017f,.087f),i%2==0?White:Cream);
            for(int i=-4;i<=4;i++)
                Star(3,P(.623f*s,.29f,-.2f+i*.172f),.05f*X,-.071f*Z);
        }
    }

    void Mantel()
    {
        foreach(int s in Both)
        {
            // Knit stockings under the shelf and a warm reflection at the toe.
            float x=.468f*s;
            Box(0,P(x,1.041f,.759f),P(.127f,.241f,.071f),s<0?Ruby:Pine);
            Puff(0,P(x-.055f*s,.927f,.751f),.124f,.074f,.051f,s<0?Ruby:Pine);
            Box(0,P(x,1.164f,.759f),P(.166f,.079f,.084f),Cream);
            Bar(1,P(x,1.202f,.76f),P(x,1.26f,.831f),.016f,.016f);
            Star(2,P(x,1.062f,.721f),.041f*X,-.04f*Y,4,Cream);
        }
    }

    void Trade(int craft,int dye)
    {
        // Each cottage has a trade sign in relief on the bed and its own blanket hem.
        var p=P(-1.421f,.878f,.574f);
        Box(0,p,P(.427f,.241f,.025f),dye);
        p-=Z*.022f;
        for(int i=0;i<7;i++)
        {
            float x=-1.42f+.094f*(i-3);
            Box(0,P(x,.785f,-.775f),P(.047f,.012f,.254f),i%2==0?dye:Cream);
        }
        switch(craft)
        {
            case 0: // Rocking horse
                Line(1,.011f,White,p-X*.161f-Y*.041f,p-Y*.074f,p+X*.161f-Y*.041f);
                Puff(0,p,.096f,.041f,.027f,Cream);
                Bar(0,p+X*.062f,p+P(.096f,.081f,0),.044f,.032f,Cream);
                Puff(0,p+P(.115f,.067f,0),.052f,.031f,.022f,Cream);
                foreach(int s in Both) Bar(1,p+X*s*.042f,p+P(s*.069f,-.06f,0),.012f,.012f);
                break;
            case 1: // Envelope, seal and quill
                Box(0,p,P(.247f,.137f,.019f),Cream);
                Line(0,.009f,Plum,p+P(-.12f,.064f,-.016f),p-P(0,.019f,.016f),p+P(.12f,.064f,-.016f));
                Puff(0,p-Z*.026f,.031f,.032f,.018f,Ruby);
                Bar(1,p+P(.105f,-.078f,0),p+P(.168f,.088f,0),.007f,.019f);
                break;
            case 2: // Snow-dusted pines
                for(int i=-1;i<=1;i++)
                {
                    var q=p+X*(i*.105f)-Y*.079f;
                    Bar(0,q,q+Y*(i==0?.182f:.131f),.065f,.003f,Cream,5);
                }
                break;
            case 3: // Stockless anchor
                Hoop(1,p+Y*.067f,.028f*X,.028f*Y,.009f);
                Line(1,.012f,White,p-Y*.081f,p+Y*.043f);
                Line(1,.011f,White,p-X*.086f+Y*.03f,p+X*.086f+Y*.03f);
                Line(1,.013f,White,p-X*.133f,p-Y*.081f,p+X*.133f);
                break;
            case 4: // Escapement wheel
                Hoop(1,p,.074f*X,.074f*Y,.011f);
                for(int i=0;i<10;i++)
                {
                    var d=P(Cos(i*PI/5),Sin(i*PI/5),0);
                    Bar(1,p+d*.07f,p+d*.104f,.013f,.009f);
                }
                Star(1,p,.053f*X,-Y*.058f,5);
                break;
            case 5: // Little dipper
                Vector3[] stars={p+P(-.18f,.035f,0),p+P(-.112f,.013f,0),p+P(-.064f,-.024f,0),
                    p+P(.01f,-.039f,0),p+P(.116f,-.081f,0),p+P(.16f,.034f,0),p+P(.051f,.059f,0)};
                Line(1,.005f,White,stars);
                foreach(var star in stars) Star(2,star,.017f*X,-.022f*Y);
                break;
        }
    }

    void Shutters(float x,float z,float scale,float angle,int house)
    {
        var rot=Quaternion.Euler(0,angle,0);
        Vector3 Local(float u,float h,float v)=>P(x,0,z)+rot*P(u,h,v)*scale;
        foreach(int side in Both)
        {
            var p=Local(side*1.25f,.799f,-1.928f);
            var dx=rot*X;
            var dz=rot*Z;
            // Box brackets lean against the existing sill. Each house has a different planting.
            for(int i=-1;i<=1;i++)
            {
                var joint=p+dx*(i*scale*.361f);
                Bar(0,joint,joint+scale*(dz*.223f-Y*.272f),.038f*scale,.052f*scale);
            }
            for(int i=-4;i<=4;i++)
            {
                var sprig=p+scale*(Y*.065f+dx*(i*.12f)+dz*.063f);
                float rise=.082f+.051f*Cos(i*3+house);
                Bar(3,sprig,sprig+scale*(Y*rise+dx*Sin(i)*.089f-dz*.093f),scale*.053f,scale*.016f);
                if((i+house)%3==0) Puff(house%2==0?4:1,sprig+Y*(rise*scale)-dz*.077f*scale,.049f*scale,.041f*scale,.043f*scale);
            }
        }
        var sign=Local(0,2.271f,-1.926f);
        var u=rot*X;
        Bar(0,sign+rot*Z*.326f,sign,.142f*scale,.153f*scale);
        Star(1,sign-rot*Z*.011f,u*.133f*scale,-Y*.14f*scale,house+4,Cream);
    }

    void Scarf()
    {
        for(int j=0;j<3;j++)
        {
            var p=P(-.102f,-.266f-j*.026f,.159f+j*.016f);
            Bar(1,p+P(-.044f,.015f,.041f),p+P(.046f,-.015f,.041f),.005f,.005f);
        }
    }

    void Postmaster()
    {
        // Keep the spectacles, beard and mailbag fitted by Yule joinery.
        foreach(int s in Both)
        {
            Puff(3,P(.236f*s,1.433f,0),.062f,.073f,.082f);
            Puff(0,P(.087f*s,1.44f,-.244f),.031f,.047f,.023f);
            Puff(4,P(.079f*s,1.464f,-.266f),.009f,.01f,.006f);
            Bar(4,P(.052f*s,1.503f,-.249f),P(.136f*s,1.51f,-.22f),.016f,.013f);
            Bar(4,P(.411f*s,.665f,-.128f),P(.391f*s,.732f,-.103f),.127f,.126f);
            Puff(4,P(.161f*s,.426f,0),.151f,.049f,.151f);
        }
        Puff(1,Y*.619f,.401f,.13f,.399f);
        Bar(0,Y*.697f,Y*.793f,.377f,.351f,White,12);
        for(int i=0;i<3;i++) Puff(2,P(0,.818f+i*.124f,-.35f+.027f*i),.029f,.034f,.028f);
        for(int i=0;i<7;i++)
        {
            float a=i*PI/6;
            Puff(4,P(.218f*Cos(a),1.389f,.183f*Sin(a)),.067f,.137f,.085f);
        }
    }

    void Satchel()
    {
        var q=Quaternion.Euler(0,18,0);
        Vector3 Bag(float x,float y,float z)=>P(-4,0,3)+q*P(x,y,z);
        foreach(int side in Both)
            Line(1,.014f,White,Bag(.24f+.174f*side,.61f,-.382f),Bag(.24f+.174f*side,.902f,-.382f));
        Line(1,.013f,White,Bag(.05f,.887f,-.395f),Bag(.24f,.754f,-.401f),Bag(.43f,.887f,-.395f));
        Puff(3,Bag(.24f,.755f,-.418f),.048f,.047f,.026f,Ruby);
    }

    void Tower()
    {
        for(int level=0;level<3;level++)
        for(int i=0;i<8;i++)
        {
            float a=i*PI/4, r=2.2f-.47f*level;
            var d=P(Cos(a),0,Sin(a));
            var u=P(-d.z,0,d.x);
            var p=Y*(level*2.35f+.93f)+d*(r*.7f+.191f);
            Bar(0,p-Y*.411f,p+Y*.443f,.037f,.034f);
            Bar(0,p-u*.201f,p+u*.201f,.038f,.032f);
            Line(5,.018f,White,p-u*.183f+Y*.378f,p+Y*.592f,p+u*.183f+Y*.378f);
            Puff(3,p-Y*.414f,.239f,.063f,.241f);
        }
    }

    void Beacon()
    {
        var p=P(-4.22f,11.31f,6);
        for(int i=0;i<8;i++)
        {
            var d=P(Cos(i*PI/4),Sin(i*PI/4),0);
            Bar(1,p+d*.379f,p+d*.746f,.044f,.007f);
            Jewel(3,p+d*.741f,.042f);
        }
    }

    void Spruce()
    {
        // Eight hanging glass hearts below the first snow skirt.
        for(int i=0;i<8;i++)
        {
            float a=(i+.28f)*PI/4;
            var d=P(Cos(a),0,Sin(a));
            var u=P(d.z,0,-d.x);
            var p=P(5,1.05f+.18f*Cos(a*3),-3)+d*1.891f;
            Bar(2,p,p+Y*.42f,.009f,.01f);
            foreach(int s in Both) Puff(3,p+u*s*.057f,.079f,.071f,.077f);
            Bar(3,p,p-Y*.173f,.128f,.004f);
            Star(1,p+d*.112f-Y*.031f,u*.048f,Y*.069f);
        }
    }

    void Compass()
    {
        Star(1,Y*.068f,X*1.489f,-Z*1.489f,8);
        Star(0,Y*.127f,X*.773f,-Z*.773f,4,0x959bcb);
        Star(1,Y*.191f,X*.277f,-Z*.277f);
    }

    void Paving()
    {
        for(int i=0;i<32;i++)
        {
            float a=(i+.5f)*PI/16;
            var dir=P(Cos(a),0,Sin(a));
            var tangent=P(-dir.z,0,dir.x);
            Star(i%4==0?1:0,dir*4.566f+Y*.069f,tangent*.109f,dir*(i%4==0?.294f:.182f));
        }
    }

    void Pool()
    {
        // Separate fingers of fractured ice extending into the spring.
        for(int i=0;i<10;i++)
        {
            var a=i*PI/5;
            var p=P(9.55f+1.53f*Cos(a),.048f,-9.6f+.944f*Sin(a));
            var d=P(Cos(a),0,Sin(a));
            var u=P(-d.z,0,d.x);
            art.Face(markers[0],Y,C(i%2==0?White:Ice),p-u*.224f,p-d*(.237f+.13f*Sin(7*i)),p+u*.13f);
        }
    }

    void Shore()
    {
        for(int i=0;i<9;i++)
        {
            float a=.34f*i;
            var p=P(8.9f+3.1f*Cos(a),.096f,-9.6f+1.93f*Sin(a));
            Puff(0,p,.256f,.178f+.057f*Cos(i*2),.34f);
            Puff(0,p-Z*.319f,.124f,.126f,.176f,0xe6f4ff);
        }
    }

    void Rampart()
    {
        foreach(int s in Both)
        for(int i=0;i<10;i++)
        {
            float x=s*(4.88f+i*5.36f);
            Box(2,P(x,1.616f,.474f),P(.315f,3.221f,.446f));
            Bar(0,P(x,.042f,.456f),P(x,.551f,.456f),.411f,.35f,White,8);
            Box(3,P(x,2.964f,.686f),P(.334f,.122f,.064f));
            Puff(1,P(x,3.227f,.509f),.269f,.135f,.32f);
            if(i%2==0) Star(3,P(x,2.468f,.71f),X*.118f,Y*.237f);
        }
    }

    void Wreaths()
    {
        foreach(int s in Both)
        foreach(float z in new[]{0,-12})
        {
            var p=P(1.989f*s,2.367f,z-.477f);
            Hoop(3,p,.199f*X,.226f*Y,.062f,White,12);
            foreach(int side in Both) Puff(0,p+P(side*.072f,.21f,-.044f),.084f,.057f,.047f);
            Jewel(1,p+P(0,.204f,-.093f),.046f);
        }
    }

    void Festoon(int place)
    {
        var axis=place==2?Z:X;
        float length=(place==2?bounds.size.z:bounds.size.x)-.289f;
        var centre=P(bounds.center.x,3.28f,bounds.center.z);
        for(int j=0;j<18;j++)
        {
            var p=centre+axis*(length*(j/18f-.5f))-Y*(.71f*Sin(PI*j/18));
            Bar(3,p-Y*.026f,p-Y*.063f,.107f,.109f);
            if((j+place)%4==0)
            {
                Bar(3,p-Y*.24f,p-Y*.314f,.012f,.011f);
                Jewel(place==3?3:2,p-Y*.35f,.059f);
            }
        }
        foreach(int s in Both)
        {
            var p=centre+axis*length*.5f*s;
            Bar(3,p-Y*.351f,p-Y*.235f,.139f,.139f);
            Bar(1,p-Y*.876f,p-Y*.431f,.137f,.141f,place==1?Ice:White);
        }
    }
}
