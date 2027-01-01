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
    internal static void CarveSign(StorybookMesh b)
    {
        b.Beam(bark,Vector3.zero,P(0,2.38f,0),.128f,.09f,8);
        foreach(float y in new[]{.12f,.46f,1.04f,2.22f})
            b.Beam(gold,P(0,y,0),P(0,y+.045f,0),.134f,.136f,8);
        b.Beam(bark,P(0,2.28f,0),P(0,2.53f,0),.209f,.037f,8);
        foreach(int s in new[]{-1,1})
        {
            var paint=s<0?ice:red;
            float y=1.617f+s*.245f;
            Vector3 At(float x,float h,float z)=>P(x*s,y+h+x*.048f,z);
            // Carved boards with dark end grain and a thin ridge of snow.
            var board=new[]{At(-.24f,.128f,0),At(1.02f,.173f,0),At(1.255f,.02f,0),
                            At(1.02f,-.163f,0),At(-.24f,-.143f,0)};
            for(int j=0;j<board.Length;j++)
            {
                var a=board[j]; var c=board[(j+1)%board.Length];
                var edge=Vector3.forward*.082f;
                b.Face(bark,Vector3.Cross(c-a,Vector3.forward)*s,White,a-edge,a+edge,c+edge,c-edge);
            }
            foreach(int face in new[]{-1,1})
            {
                var n=Vector3.forward*face;
                b.Face(paint,n,White,Array.ConvertAll(board,p=>p+n*.082f));
                b.Beam(gold,At(-.18f,-.102f,.086f*face),At(1,-.123f,.086f*face),.012f,.012f,4);
                b.Beam(bark,At(0,0,.082f*face),At(0,0,.117f*face),.059f,.049f,8);
                b.Beam(gold,At(0,0,.117f*face),At(0,0,.13f*face),.034f,.028f,6);
                foreach(float x in new[]{.785f,.979f})
                foreach(int dir in new[]{-1,1})
                    b.Beam(gold,At(x,dir*.088f,.092f*face),At(x+.113f,0,.092f*face),.012f,.027f,5);
            }
            b.Beam(snow,At(-.232f,.133f,0),At(.51f,.179f,0),.064f,.098f,7);
            b.Beam(snow,At(.51f,.179f,0),At(1.047f,.168f,0),.098f,.034f,7);
            b.Beam(glow,At(.398f,0,-.089f),At(.398f,0,-.096f),.087f,.08f,4);
        }
        b.Beam(snow,P(0,2.319f,0),P(0,2.581f,0),.218f,.03f,8);
    }

    internal static StorybookMesh CliffMesh(bool cave,bool rim=false)
    {
        var b=new StorybookMesh();
        Vector3[] Stratum(float y,float scale,float shift)
        {
            var ring=Ring(P(shift,y,0),scale,scale*.93f,11,.24f);
            for(int i=0;i<ring.Length;i++)
            {
                float ridge=.114f*Sin(4.4f*i+.65f*y)+.045f*Cos(i*2.7f);
                ring[i]+=P(ridge,.117f*Sin(i*2.34f+.38f*y)*y+.04f*Cos(i*3),ridge*.67f);
            }
            return ring;
        }
        var ledge=Stratum(.77f,.81f,.087f);
        var foot=Stratum(-.18f,1.105f,0);
        // Share every point of the open rim with a continuous rock face below it.
        // Preserve the walkable top while extending the physical face.
        if(rim)
        {
            Vector3[] Lower(float y,float scale,float shift)
                =>Array.ConvertAll(foot,p=>P(p.x*scale+shift,y+p.y,p.z*scale));
            b.Shell(rock,new[]{(Lower(-9.5f,1.34f,-.1f),new Color(.27f,.32f,.54f)),
                (Lower(-1.36f,1.13f,-.035f),new Color(.44f,.49f,.72f)),
                (Lower(-.51f,.98f,.025f),new Color(.58f,.63f,.83f)),
                (foot,new Color(.49f,.56f,.76f))});
        }
        b.Shell(rock,new[]{(foot,new Color(.49f,.56f,.76f)),
            (Stratum(.198f,1.008f,-.017f),new Color(.616f,.69f,.905f)),
            (Stratum(.32f,.978f,-.04f),cave?new Color(.46f,.68f,.84f):new Color(.82f,.86f,1)),
            (Stratum(.592f,.887f,.053f),cave?new Color(.3f,.62f,.77f):new Color(.694f,.748f,.946f)),
            (Stratum(.639f,.919f,.061f),new Color(.827f,.923f,1)),
            (ledge,cave?new Color(.63f,.83f,1):new Color(.94f,.94f,.98f))});
        b.Shell(cave?ice:snow,new[]{(ledge,new Color(.63f,.76f,.91f)),
            (Stratum(.864f,.856f,.092f),new Color(.9f,.955f,1)),
            (Stratum(.963f,.58f,.113f),White)},top:P(.21f,1.046f,.06f));
        return b;
    }

    // Identical builders for a full atlas bake and an in-place art pass.
    // The latter preserves prefab links, hand-placed transforms and collision volumes.
    [MenuItem("TECHIN/Art/Refresh road furniture")]
    static void RefreshRoad()
    {
        void Update(string name,Action<StorybookMesh> carve)
        {
            var b=new StorybookMesh();
            carve(b);
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Dir+name+".prefab");
            var list=prefab.GetComponent<MeshRenderer>().sharedMaterials;
            if(list.Length!=b.materials.Count || !Array.TrueForAll(list,m=>m && b.materials.IndexOf(m)==Array.IndexOf(list,m)))
                throw new InvalidOperationException("Changed material order on "+name);
            AtlasMesh(name,b);
        }
        Update("Ribbon parcel",Parcel);
        Update("Log cache",Stack);
        Update("Post",Mailbox);
        Update("Embers",Hearth);
        foreach(bool cave in new[]{true,false})
            AtlasMesh(cave?"Cavern basalt":"Basalt crown",CliffMesh(cave));
        foreach(bool green in new[]{true,false})
            Update(green?"Aurora quartz":"Rime quartz",b=>Quartz(b,green));
        AssetDatabase.SaveAssets();
    }

    static void Quartz(StorybookMesh b,bool green)
    {
        for(int i=-2;i<=2;i++)
        {
            var gem=green?magic:ice;
            float h=i==0?2.45f:Abs(i)==2?.77f:1.55f+i*.21f;
            float r=.298f-.042f*Abs(i);
            float lean=i*.21f;
            var axis=P(i*.196f,0,Abs(i)==2?-.287f:0);
            Vector3[] Section(float ratio,float radius)=>Ring(axis+P(lean*ratio,h*ratio,i*.114f*ratio),r*radius,r*radius,6,i*1.7f);
            var a=Section(-.067f,.84f); var mid=Section(.63f,1);
            var bevel=Section(.811f,.874f); var apex=Section(1,.052f);
            for(int j=0;j<6;j++)
            {
                int k=(j+1)%6;
                var dir=mid[j]+mid[k]-2*(axis+P(lean*.63f,h*.63f,i*.072f));
                var baseHue=green?new Color(.14f,.38f,.46f):new Color(.33f,.492f,.765f);
                var high=j%2==0?White:new Color(.637f,.905f,.974f);
                b.Face(gem,dir,White,a[j],a[k],mid[k],mid[j]);
                b.PaintLast(baseHue,baseHue,high,high);
                b.Face(gem,dir,high,mid[j],mid[k],bevel[k],bevel[j]);
                b.Face(gem,dir+Vector3.up,White,bevel[j],bevel[k],apex[k],apex[j]);
                b.PaintLast(high,high,White,White);
            }
            b.Face(gem,Vector3.up,White,apex);
        }
    }

    static void Parcel(StorybookMesh b)
    {
        b.Box(red,P(0,.248f,0),P(.745f,.486f,.668f));
        b.Box(gold,P(0,.442f,0),P(.772f,.028f,.705f));
        b.Box(red,P(0,.501f,0),P(.792f,.102f,.714f),new Color(1,.87f,.82f));
        b.Box(gold,P(0,.28f,0),P(.109f,.57f,.727f));
        b.Box(gold,P(0,.28f,0),P(.806f,.57f,.107f));
        for(int s=-1;s<=1;s+=2)
        {
            Vector3 Bow(float a)=>P(s*(.139f+.139f*Cos(a)),.653f+.053f*Cos(a)+.082f*Sin(a),.04f*s*Cos(a));
            for(int j=0;j<14;j++)
            {
                var a=Bow(j*PI/7); var c=Bow((j+1)*PI/7);
                var w=P(.013f*s,.008f,.051f);
                var n=Vector3.Cross(c-a,w);
                b.Face(gold,n,White,a-w,c-w,c+w,a+w);
                b.Face(gold,-n,new Color(.83f,.64f,.55f),a-w,c-w,c+w,a+w);
            }
        }
        b.Beam(gold,P(0,.54f,0),P(0,.661f,0),.087f,.079f,9);
    }

    static void Stack(StorybookMesh b)
    {
        for(int j=0;j<3;j++) for(int i=0;i<3-j;i++)
        {
            float x=(i-1+j*.5f)*.39f,y=.19f+j*.32f;
            float z=.072f*Sin(67*i+4*j);
            Vector3 Cut(float d)=>P(x,y,z+d);
            b.Beam(bark,Cut(-.55f),Cut(.56f),.201f,.19f,11);
            foreach(int s in new[]{-1,1})
            {
                var end=Cut(s<0?-.55f:.56f);
                var axis=Vector3.forward*s;
                b.Beam(wood,end,end+axis*.012f,.167f,.165f,11);
                b.Beam(wood,end+axis*.012f,end+axis*.018f,.117f,.114f,11,new Color(.83f,.745f,.698f));
                b.Beam(wood,end+axis*.018f,end+axis*.023f,.086f,.079f,9);
                var p=end+axis*.026f;
                b.Beam(bark,p+P(0,-.157f,0),p+P(.037f,-.044f,0),.013f,.003f,4);
            }
            b.Beam(wood,Cut(-.441f)+P(.135f,.132f,0),Cut(.398f)+P(.135f,.132f,0),.019f,.009f,5,new Color(.6f,.46f,.49f));
        }
    }

    static void Mailbox(StorybookMesh b)
    {
        b.Beam(bark,Vector3.zero,P(0,1.3f,0),.12f,.09f,8);
        b.Box(red,P(0,1.21f,0),P(.91f,.65f,.4f));
        b.Shell(snow,new[]{(Ring(P(0,1.525f,0),.631f,.345f,14),new Color(.78f,.87f,1)),
            (Ring(P(.02f,1.603f,0),.57f,.289f,14),White)},top:P(.087f,1.682f,0));
        b.Box(gold,P(0,.912f,0),P(.948f,.038f,.431f));
        b.Box(bark,P(0,1.431f,-.208f),P(.59f,.059f,.031f));
        b.Box(snow,P(0,1.18f,-.22f),P(.574f,.33f,.04f));
        for(int s=-1;s<=1;s+=2)
        {
            b.Beam(red,P(.275f*s,1.33f,-.245f),P(0,1.152f,-.245f),.012f,.009f);
            b.Beam(gold,P(s*.386f,.97f,-.217f),P(s*.386f,1.476f,-.217f),.012f,.012f,5);
            b.Beam(bark,P(s*.354f,.901f,0),P(0,.48f,0),.054f,.041f,5);
        }
        b.Beam(gold,P(0,1.161f,-.25f),P(0,1.161f,-.29f),.073f,.073f);
    }

    // Only the flame and the light flicker. The bed stays on the ground even
    // when an unlit camp is restored from a save.
    static StorybookMesh FireBed()
    {
        var b=new StorybookMesh();
        var paint=Cel("Fabric");
        b.Loft(paint,new[]{Ring(P(0,-.115f,0),.64f,.64f,12),
            Ring(P(0,-.047f,0),.53f,.53f,12)},Hex("443745"));
        for(int i=0;i<11;i++)
        {
            float a=2*PI*i/11;
            var p=P(.58f*Cos(a),-.048f,.58f*Sin(a));
            float height=.12f+.032f*Sin(7*i);
            Vector3[] Tier(float y,float scale)=>Ring(p+Vector3.up*y,.156f*scale,.167f*scale,7,a);
            b.Shell(paint,new[]{(Tier(-.09f,1),Hex("484466")),(Tier(.034f,1.08f),Hex("706988")),
                (Tier(height,.73f),Hex("9F94A7"))},top:p+Vector3.up*(height+.022f));
        }
        for(int i=0;i<4;i++)
        {
            var axis=i<2?Vector3.right:Vector3.forward;
            var normal=Vector3.Cross(axis,Vector3.up);
            var mid=normal*(i%2==0?.155f:-.155f)+Vector3.up*(i<2?.026f:.161f);
            var tip=axis*(.43f+.032f*Sin(i*3));
            b.Beam(paint,mid-tip,mid+tip,.091f,.081f,9,Hex("603636"));
            foreach(int s in new[]{-1,1})
            {
                var end=mid+tip*s;
                b.Beam(paint,end,end+axis*(s*.012f),.072f,.069f,9,Hex("DA8D55"));
                b.Beam(paint,end+axis*(s*.012f),end+axis*(s*.016f),.041f,.04f,8,Hex("AB573B"));
                var ridge=mid+normal*(s*.059f)+Vector3.up*.053f;
                b.Beam(paint,ridge-tip*.84f,ridge+tip*.76f,.012f,.008f,4,Hex("A0583B"));
            }
        }
        return b;
    }

    static void FitFireBed(Transform site,StorybookMesh bed)
    {
        Carving(site,"Banked fire",bed);
        FitBoxes(site,(P(0,0,0),P(1.13f,.20f,1.13f)));
        if(site.TryGetComponent<SupplyTarget>(out var fire))
        {
            fire.focusRenderer=site.GetComponent<MeshRenderer>();
            fire.interactionOffset=P(0,.19f,0);
        }
    }

    [MenuItem("TECHIN/World/Seat fire pits")]
    public static void RefitCampfires()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Save edits and exit Play mode first.");
        var bed=FireBed();
        var flame=new StorybookMesh();
        Hearth(flame);
        AtlasMesh("Embers",flame);
        foreach(var name in TrailAreas)
        {
            if(name is "07 Hollow Aurora" or "Chapel paths") continue;
            UpdateBuilding(name,area=>{
                var oldRing=new List<GameObject>();
                foreach(Transform site in area)
                {
                    if(!site.Find("Embers/Firelight")) continue;
                    FitFireBed(site,bed);
                    foreach(Transform stone in area)
                    {
                        if(stone.name!="Snowcap boulder" || Abs(stone.localScale.x-.31f)>.001f) continue;
                        var offset=stone.position-site.position;
                        offset.y=0;
                        if(Abs(offset.magnitude-.62f)<.002f) oldRing.Add(stone.gameObject);
                    }
                }
                foreach(var old in oldRing) Object.DestroyImmediate(old);
            });
        }
        AssetDatabase.SaveAssets();
    }

    static void Hearth(StorybookMesh b)
    {
        for(int i=0;i<=6;i++)
        {
            float a=i*PI/3, h=i==6?1.09f:.48f+.18f*Cos(i*4);
            var dir=P(Cos(a),0,Sin(a));
            var twist=P(-dir.z,0,dir.x);
            var origin=i==6?Vector3.zero:dir*.211f;
            float radius=i==6?.224f:.136f;
            Vector3[] Tongue(float t,float width,float lean)=>
                Ring(origin+P(0,h*t,0)+twist*lean-dir*(t*.09f),radius*width,radius*width,9);
            b.Shell(glow,new[]{(Tongue(-.03f,.67f,0),new Color(1,.339f,.139f)),
                (Tongue(.17f,1.081f,.012f),White),(Tongue(.44f,.689f,-.042f),new Color(1,.88f,.441f)),
                (Tongue(.72f,.384f,.024f),new Color(1,.551f,.111f))},
                top:origin+P(0,h,0)+twist*.077f-dir*.119f);
        }
    }

    static void Models()
    {
        FurnishChalet();
        Model("Trail vane",CarveSign);
        foreach(bool cave in new[]{true,false})
        {
            var name=cave?"Cavern basalt":"Basalt crown";
            Model(name,CliffMesh(cave),default);
        }
        foreach(bool green in new[]{true,false})
            Model(green?"Aurora quartz":"Rime quartz",b=>Quartz(b,green));
        Model("Ribbon parcel",Parcel);
        Model("Log cache",Stack);
        Model("Post",Mailbox);
        Model("Clockwork",ClockworkBody);
        Model("Post rider",b=>{
            foreach(int s in new[]{-1,1})
            {
                b.Beam(bark,P(.16f*s,0,0),P(.16f*s,.6f,0),.12f,.1f);
                b.Beam(red,P(.32f*s,1,0),P(.43f*s,.59f,-.15f),.13f,.1f);
                b.Box(bark,P(.08f*s,1.43f,-.23f),P(.05f,.06f,.05f));
            }
            b.Beam(red,P(0,.42f,0),P(0,1.22f,0),.41f,.25f,10);
            b.Beam(gold,P(0,1.12f,0),P(0,1.25f,0),.34f,.31f,10);
            b.Beam(wood,P(0,1.23f,0),P(0,1.62f,0),.24f,.27f,9);
            b.Beam(red,P(0,1.54f,0),P(.2f,2,0),.33f,.04f,9);
            b.Beam(snow,P(0,1.52f,0),P(0,1.63f,0),.34f,.33f,9);
            b.Box(bark,P(.24f,.75f,-.29f),P(.41f,.35f,.19f));
        });
        Model("Solstice arch",b=>{
            foreach(int s in new[]{-1,1})
            {
                var foot=P(s*2,0,0); var end=foot+Vector3.up*3.4f;
                b.Beam(rock,foot,end,.48f,.33f,7);
                b.Beam(gold,end-Vector3.up*.45f,end-Vector3.up*.32f,.42f,.42f,7);
                b.Beam(rock,end,P(0,4.35f,0),.38f,.34f,6);
                b.Beam(snow,end+Vector3.up*.3f,P(0,4.65f,0),.29f,.22f,6);
            }
            for(int i=0;i<8;i++)
            {
                var v=P(Sin(i*PI/4),Cos(i*PI/4),0);
                b.Beam(gold,P(0,3.8f,-.41f),P(0,3.8f,-.41f)+v*(i%2==0?.86f:.54f),.21f,.01f,4);
            }
        });
        Model("Bell tower",b=>{
            for(int j=0;j<3;j++)
            {
                float y=j*2.35f,r=2.2f-j*.47f;
                Vector3[] Tier(float dy,float width)=>Ring(P(0,y+dy,0),width,width,8,PI/8);
                b.Loft(j==0?bark:red,new[]{Tier(0,r*.78f),Tier(1.9f,r*.73f)},White);
                for(int i=0;i<8;i++)
                {
                    var v=P(Sin(i*PI/4),0,Cos(i*PI/4));
                    b.Beam(glow,v*r*.7f+P(0,y+.54f,0),v*r*.7f+P(0,y+1.42f,0),.21f,.18f);
                }
                b.Loft(pine,new[]{Tier(1.75f,r),Tier(2.42f,r*.61f)},White);
                b.Loft(snow,new[]{Tier(1.99f,r*.96f),Tier(j==2?3.9f:2.52f,j==2?.09f:r*.57f)},White);
            }
            b.Beam(gold,P(0,8.35f,0),P(0,9.3f,0),.16f,.02f);
        },P(2.85f,6,2.85f));
        Model("Portcullis",b=>{
            for(int i=-4;i<=4;i++) b.Beam(bark,P(.54f*i,0,0),P(.54f*i,2.8f+.17f*Cos(i),0),.22f,.13f,5);
            for(int i=0;i<2;i++) b.Box(wood,P(0,.6f+i*1.6f,0),P(5,.24f,.53f));
            b.Box(snow,P(0,2.96f,0),P(5,.25f,.53f));
        },P(5,3,.48f));
        Model("Embers",Hearth);
    }
}
