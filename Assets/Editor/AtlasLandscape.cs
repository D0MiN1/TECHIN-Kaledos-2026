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
    // Thin only background dressing, after naming the baked meshes. Keep paths, cover,
    // fire rings, resource nodes and every piece of interactive snow intact.
    static void SpaceScenery(Transform region)
    {
        bool forest=region.name=="02 Frostwood";
        int reeds=0,snowballs=0,berries=0,firs=0,parcels=0;
        var remove=new List<GameObject>();
        foreach(Transform t in region)
        {
            var p=t.position;
            bool approach=forest && p.x>-18 && p.x<-12.5f && p.z<34;
            bool omit=t.name switch
            {
                "Candle reed"=>++reeds%3!=0,
                "Rose hip spray"=>approach || ++berries%2!=0,
                "Wind pillow"=>!t.GetComponent<StickySnowdrift>() && (approach || ++snowballs%3!=0),
                "Quill spruce"=>approach || ++firs%3==0,
                "Snowcap boulder"=>t.localScale.x>1 && ++snowballs%2==0,
                "Ribbon parcel"=>!t.GetComponent<SupplyTarget>() && ++parcels%2==0,
                _=>false
            };
            if(omit) remove.Add(t.gameObject);
            else ClearChalet(t);
        }
        foreach(var go in remove) Object.DestroyImmediate(go);
    }

    static void Floor(float x,float z,float w,float d,Color tint,Material mat=null,float y=0)
    {
        var t=Group("Shelf",x,z,y);
        float tilt=At(x,z+d/2).y-At(x,z-d/2).y;
        t.rotation=Quaternion.Euler(-Atan2(tilt,d)*Rad2Deg,0,0);
        d=Sqrt(d*d+tilt*tilt);
        var b=new StorybookMesh();
        int n=CeilToInt(w/3),m=CeilToInt(d/3);
        Vector3 Grid(int i,int j)=>P((i/(float)n-.5f)*w,0,(j/(float)m-.5f)*d);
        Color Wash(Vector3 v)=>Color.Lerp(tint,White,.67f*PerlinNoise(43+v.x*.13f,29+v.z*.19f));
        for(int i=0;i<n;i++) for(int j=0;j<m;j++)
        {
            var a=Grid(i,j); var c=Grid(i+1,j+1); var l=Grid(i,j+1); var r=Grid(i+1,j);
            b.Face(mat?mat:snow,Vector3.up,White,a,l,c,r);
            b.PaintLast(Wash(a),Wash(l),Wash(c),Wash(r));
        }
        Render(t,b,root.name+" shelf "+root.childCount);
        Solid(t,P(0,-.4f,0),P(w,.8f,d));
    }
    static void PaintPath(StorybookMesh mesh,bool brook,float height,float width,(float x,float z)[] points,bool climb)
    {
        Vector3 Node(int i)
        {
            var point=points[Clamp(i,0,points.Length-1)];
            return P(point.x,height,point.z);
        }
        Vector3[] prev=new Vector3[5], row=new Vector3[5];
        var rim=new Color(.83f,.89f,1);
        var centre=new Color(.72f,.81f,.94f);
        var dyes=climb && brook ? new[]{new Color(.47f,.63f,.83f),new Color(.73f,.84f,.97f),new Color(.86f,.91f,1),new Color(.73f,.84f,.97f),new Color(.47f,.63f,.83f)}
            : brook ? new[]{new Color(1.47f,1.27f,1.26f),White,new Color(.89f,.91f,1),White,new Color(1.47f,1.27f,1.26f)}
            : new[]{rim,centre,new Color(.78f,.86f,1),centre,rim};
        for(int j=0;j<points.Length-1;j++)
        {
            var a=Node(j); var d=Node(j+1);
            var b=a+(d-Node(j-1))/6;
            var c=d-(Node(j+2)-a)/6;
            int count=Max(4,CeilToInt(Vector3.Distance(a,d)*.89f));
            for(int k=j==0?0:1;k<=count;k++)
            {
                float t=(float)k/count,u=1-t;
                var point=u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d;
                var tangent=u*u*(b-a)+2*u*t*(c-b)+t*t*(d-c);
                var side=Vector3.Cross(Vector3.up,tangent.normalized);
                float depth=Min(j+t,points.Length-1-j-t);
                float taper=brook && !climb?1:SmoothStep(.27f,1,Clamp01(depth*2.7f));
                for(int i=0;i<row.Length;i++)
                {
                    float uneven=PerlinNoise(point.x*.71f+100,point.z*.58f+13*i)-.5f;
                    float x=(i-2)*.25f;
                    row[i]=point+side*(width*taper*(x+uneven*(Abs(x)>.3f?.22f:.09f)));
                    if(climb) row[i].y+=Height(row[i].z);
                    if(i==0 || j+k==0) continue;
                    mesh.Face(brook?ice:snow,Vector3.up,White,prev[i-1],prev[i],row[i],row[i-1]);
                    mesh.PaintLast(dyes[i-1],dyes[i],dyes[i],dyes[i-1]);
                }
                (prev,row)=(row,prev);
            }
        }
    }

    static StorybookMesh RoadMesh(float width,Material mat,(float x,float z)[] points)
    {
        var b=new StorybookMesh();
        // Offset crossing lanes by direction to keep the surface order stable.
        float depth=.019f+.005f*(points[1].x>points[0].x?1:points[1].x<points[0].x?-1:0);
        PaintPath(b,mat==ice,depth,width,points,true);
        return b;
    }

    static void Road(float width,Material mat,params (float x,float z)[] points)
    {
        var t=Group("Trail wash");
        Render(t,RoadMesh(width,mat,points),root.name+" wash "+root.childCount);
    }

    static void Crag(float x,float z,float w,float h,float d)
    {
        var t=Prop(root.name.StartsWith("07")?"Cavern basalt":"Basalt crown",x,z);
        t.localScale=P(w,h,d);
        t.rotation=Quaternion.Euler(0,10*Sin(x*7+z),0);
        if(h>2.6f)
        {
            float a=x+1.23f*Sin(x-z);
            Prop("Snowcap boulder",a,z-d*.86f,1.34f+.54f*Cos(x+z),x*76);
            Prop("Wind pillow",x-w*.77f,z-.79f,1.44f+.52f*Cos(z),z*83);
        }
    }
    static void Ridge(float x,float z0,float z1,float height=4)
    {
        for(float z=z0;z<z1;z+=3.65f)
            Crag(x+.64f*Sin(z*2),z,2.4f+.41f*Cos(z),height+1.12f*Sin(z*.69f),3.12f);
    }
    static void Rim(float z,float x0,float x1,float h=4)
    {
        for(float x=x0;x<x1;x+=3.4f) Crag(x,z+.6f*Sin(x),2.65f,h+1.22f*Cos(x),2.6f);
    }
    static void Grove(float x,float z,float r,int count,(int index,float x,float z)? relocate=null)
    {
        for(int i=0;i<count;i++)
        {
            float a=i*2.39996f+x, d=r*Sqrt(i/(float)count);
            float u=x+Cos(a)*d,v=z+Sin(a)*d;
            if(relocate is { } tree && i==tree.index) (u,v)=(tree.x,tree.z);
            Prop("Quill spruce",u,v,1.05f+.48f*Sin(i*16+x+z),i*107);
            if(i%3==0) Prop("Wind pillow",u+.5f,v-.56f,.92f+.32f*Cos(i),i*44);
            if(i%4==0) Prop("Rose hip spray",u-.57f,v-.82f,.9f,i*74);
        }
    }
    static void LightAt(Transform t,Color tint,float power,float radius)
    {
        var light=t.gameObject.AddComponent<Light>();
        light.color=tint; light.range=radius; light.intensity=power;
    }
    static void Garland(float x,float z,float endX,float endZ)
    {
        var b=new StorybookMesh();
        Vector3 Bulb(int i)=>Vector3.Lerp(At(x,z),At(endX,endZ),i/18f)+Vector3.up*(3.28f-.71f*Sin(PI*i/18));
        for(int i=0;i<18;i++)
        {
            var a=Bulb(i); b.Beam(bark,a,Bulb(i+1),.027f,.027f);
            b.Beam(i%3==0?red:glow,a-Vector3.up*.03f,a-Vector3.up*.24f,.105f,.048f,5);
        }
        foreach(int i in new[]{0,18})
        {
            var p=Bulb(i);
            b.Beam(bark,p-Vector3.up*3.4f,p+Vector3.up*.18f,.13f,.09f);
            b.Beam(gold,p+Vector3.up*.1f,p+Vector3.up*.51f,.15f,.01f);
            Solid(root,p-Vector3.up*1.6f,P(.24f,3.2f,.24f));
        }
        Render(Group("Solstice lights"),b,root.name+" garland "+root.childCount);
    }
    static void Lamp(float x,float z)
    {
        Prop("Wayfarer lantern",x,z);
        LightAt(Group("Pool of amber",x,z,1.86f),new Color(1,.53f,.21f),3,5);
    }
    static Transform Hut(float x,float z,float scale=1.42f,float yaw=0)
    {
        var t=Prop("Gilt gable refuge",x,z,scale,yaw);
        if(root.name.StartsWith("04") || root.name.StartsWith("03"))
        {
            var renderer=t.GetComponent<Renderer>();
            var materials=renderer.sharedMaterials;
            for(int i=0;i<materials.Length;i++)
            {
                if(materials[i]==wood) materials[i]=root.name.StartsWith("04")?rock:pine;
                else if(materials[i]==red) materials[i]=bark;
                else if(materials[i]==glow) materials[i]=ice;
            }
            renderer.sharedMaterials=materials;
        }
        var room=Prop("Hearth room",x,z,scale,yaw);
        room.name="Hearth room";
        DressRoom(room);
        var q=t.rotation;
        var p=t.position+q*P(-1,.35f,-2.25f)*scale;
        Lamp(p.x,p.z);
        p=t.position+q*P(1.74f,0,-2.46f)*scale;
        Prop("Wind pillow",p.x,p.z,1.18f,yaw);
        return t;
    }
    static SupplyTarget Node(Transform t,string id,SupplyKind kind)
    {
        t.name=id;
        var n=t.GetComponent<SupplyTarget>()??t.gameObject.AddComponent<SupplyTarget>();
        n.storyNode=id; n.kind=kind;
        if(!n.focusRenderer) n.focusRenderer=t.GetComponent<Renderer>();
        if(kind!=SupplyKind.Fire) n.interactionOffset=Vector3.up*.71f;
        return n;
    }
    static SupplyTarget Shard(string id,float x,float z)
    {
        var n=Node(Prop("Waystar splinter",x,z,1.12f),id,SupplyKind.Pickup);
        n.itemId="shard";
        return n;
    }
    static void Cache(string item,float x,float z,int quantity=1,string id=null)
    {
        var t=Prop(item=="wood"?"Log cache":"Ribbon parcel",x,z);
        var n=Node(t,id??item+"."+root.name+"."+Mathf.RoundToInt(x*10)+"."+Mathf.RoundToInt(z*10),item=="wood"?SupplyKind.Resource:SupplyKind.Pickup);
        n.itemId=item; n.quantity=quantity;
        n.firstGatherLt="Užkurk laužą degtuku."; n.firstGatherEn="Light a fire with a match.";
    }
    static void Camp(string id,float x,float z,bool lit=false)
    {
        var t=Group(id,x,z,.1f);
        var fire=Node(t,id,SupplyKind.Fire);
        var flame=Prop("Embers",x,z,1,0,.2f);
        flame.SetParent(t,true);
        LightAt(Group("Firelight",x,z,.8f),new Color(1,.36f,.09f),5,5);
        root.GetChild(root.childCount-1).SetParent(flame,true);
        flame.gameObject.SetActive(lit);
        if(lit) Object.DestroyImmediate(fire);
        for(int i=0;i<7;i++)
            Prop("Snowcap boulder",x+.62f*Cos(i*.898f),z+.62f*Sin(i*.898f),.31f,i*51);
    }
    static void Directions(string id,float x,float z,string lt,string en)
    {
        var sign=Node(Prop("Trail vane",x,z),id,SupplyKind.Letter);
        sign.letterLt=lt; sign.letterEn=en;
    }
    static void Mark(int id,float x,float z)=>Group("Challenge "+id,x,z);
    static void Arch(float x,float z,float yaw=0)
    {
        var t=Prop("Solstice arch",x,z,1,yaw);
        foreach(int s in new[]{-1,1}) Solid(t,P(2*s,1.7f,0),P(.76f,3.4f,.76f));
    }
    static void Drift(float x,float z)
    {
        var t=Prop("Wind pillow",x,z);
        t.localScale=P(2.72f,.68f,2.3f);
        t.gameObject.AddComponent<StickySnowdrift>();
    }
}
