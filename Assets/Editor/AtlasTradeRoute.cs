using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using static UnityEngine.Mathf;
using static StorybookMesh;

internal static partial class Atlas
{
    static readonly string[] TrailAreas={"01 Starlight Square","02 Frostwood","03 Mirror Lake",
        "04 Clockmakers Court","05 Shattered Pass","06 Observatory","07 Hollow Aurora","Chapel paths"};

    [MenuItem("TECHIN/World/Refresh the trade route")]
    static void RefreshTradeRoute()
    {
        if(EditorApplication.isPlaying || EditorSceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Save edits and exit Play mode first.");
        foreach(var name in TrailAreas)
        {
            using var scope=new PrefabUtility.EditPrefabContentsScope(Dir+name+".prefab");
            EditTrail(scope.prefabContentsRoot.transform);
        }
        AssetDatabase.SaveAssets();
    }

    static void EditTrail(Transform area)
    {
        int index=Array.IndexOf(TrailAreas,area.name);
        if(index<0) return;
        // Work only on decoration, never on a named pickup, a drift, a house or a quest object.
        var trees=new List<Vector3>();
        var sparse=new List<Vector3>();
        foreach(Transform t in area)
        {
            if(!t.gameObject.activeSelf || t.TryGetComponent<StickySnowdrift>(out _) ||
                t.TryGetComponent<SupplyTarget>(out _)) continue;
            var p=t.position;
            bool cut=index is 2 or 3 && Abs(p.x)<5.7f && Abs(p.z-72)<2.8f;
            // The mesh skirts flare farther than their box colliders. Cut back both sides to expose the posts.
            if(index is 2 or 3 && t.name=="Basalt crown" && Abs(p.x)<5 && Abs(p.z-72) is >2.8f and <4.5f)
            {
                t.position=new Vector3(p.x,p.y,72+Sign(p.z-72)*4.65f);
                t.localScale=new Vector3(t.localScale.x,t.localScale.y,2.13f);
            }
            bool omit=t.name switch
            {
                "Quill spruce"=>Crowded(trees,p,index==1 ? 2.92f:2.55f) ||
                    (index==1 && Abs(p.x-17.75f)<5 && p.z>31 && p.z<40),
                "Candle reed" or "Rose hip spray"=>Crowded(sparse,p,3.8f),
                "Wind pillow"=>cut || (index is 2 or 3 && Abs(p.x)<6 && Abs(p.z-72)<3.15f) ||
                    (index==2 && (p-At(-33,94)).sqrMagnitude<9) || Crowded(sparse,p,3.14f),
                "Snowcap boulder"=>cut || Crowded(sparse,p,3.62f),
                "Basalt crown"=>cut,
                "Clockwork"=>index==3 && p.z==76 && p.x>=35 && p.x!=39,
                "Log cache"=>index==3 && p.z==81 && p.x>10,
                "Rime quartz"=>index==3 && p.x>39 || index==4 && Abs(p.x)>17 && Abs(p.x)%12!=0,
                "Ribbon parcel"=>index==0 && p.x>4.9f && p.z>-5,
                _=>false
            };
            if(omit) t.gameObject.SetActive(false);
        }
        if(index!=2) return;
        var old=area.Find("Sledge cut");
        if(old) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var original=root;
        root=area;
        root=Group("Sledge cut");
        try { SledgeCut(); }
        finally {root=original;}
    }

    static bool Crowded(List<Vector3> kept,Vector3 p,float spacing)
    {
        foreach(var other in kept) if((p-other).sqrMagnitude<spacing*spacing) return true;
        kept.Add(p);
        return false;
    }

    // The broken sled road now joins both sides of the ridge south of the thin ice.
    static void SledgeCut()
    {
        var b=new StorybookMesh();
        var timber=Cel("Bark"); var beam=Cel("Wood"); var brass=Cel("Metal");
        var white=Cel("Snow"); var slate=Cel("Rock");
        for(int i=-1;i<=1;i++)
        {
            float x=i*4;
            foreach(int s in new[]{-1,1})
            {
                var foot=P(x,0,72+2.35f*s);
                b.Beam(timber,foot,foot+P(0,4.2f,0),.31f,.23f,8);
                b.Beam(slate,foot,foot+Vector3.up*.62f,.42f,.39f,8);
                b.Beam(beam,foot+Vector3.up*2.35f,foot+P(0,3.85f,-1.47f*s),.153f,.16f);
                foreach(float h in new[]{.65f,2.25f,3.46f})
                    b.Beam(brass,foot+Vector3.up*h,foot+Vector3.up*(h+.12f),.33f,.33f,8);
                Solid(root,foot+Vector3.up*1.95f,P(.57f,4.1f,.57f));
                if(i==0)
                {
                    b.Box(timber,P(0,3.96f,72+2.35f*s),P(9.54f,.29f,.42f));
                    for(int j=0;j<4;j++)
                        b.Box(beam,P(0,.71f+j*.52f,72+2.51f*s),P(8.15f,.27f,.15f));
                    Solid(root,P(0,1.56f,72+2.51f*s),P(8,3.12f,.18f));
                }
            }
            b.Box(beam,P(x,3.78f,72),P(.55f,.39f,5.74f));
            b.Beam(timber,P(x,3.73f,72),P(x,3.41f,72),.04f,.04f);
            b.Loft(Cel("Amber"),new[]{Ring(P(x,3.08f,72),.098f,.098f,6),Ring(P(x,3.36f,72),.18f,.18f,6)},White);
            b.Beam(brass,P(x,3.36f,72),P(x,3.51f,72),.21f,.057f);
            LightAt(Group("Miner's flame",x,72,3.01f),new Color(1,.49f,.2f),2.8f,5);
        }
        for(int i=-6;i<=6;i++)
            b.Box(timber,P(i*.775f,4.18f+.061f*Cos(i),72),P(.76f,.28f,5.74f));
        Solid(root,P(0,4.34f,72),P(9.9f,.61f,5.74f));
        for(int i=-2;i<=2;i++)
        {
            var basePos=P(i*1.8f,4.23f,72);
            var top=basePos+P(.21f*Sin(i),2.53f-.35f*i*i,0);
            b.Loft(slate,new[]{Ring(basePos,1.59f,4.8f,8),Ring(top,1.19f,3.3f,8)},White,.14f);
            b.Shell(white,new[]{(Ring(top-Vector3.up*.26f,1.34f,3.6f,8),White),
                (Ring(top+Vector3.up*.1f,1.28f,3.35f,8),White)},null,top+Vector3.up*.65f);
        }
        // Twin runner grooves lead through the cutting without more signs or floating markers.
        for(int x=-26;x<20;x++)
        {
            Vector3 Track(int k,float offset) => P(k,.042f,72+offset+Sin(k*.25f)*Clamp01((Abs(k)-6)/7f));
            var a=Track(x,-1.6f); var z=Track(x+1,-1.6f);
            var span=Vector3.forward*3.2f;
            b.Face(Cel("Terrain"),Vector3.up,new Color(.84f,.92f,1),a,a+span,z+span,z);
            foreach(float side in new[]{-.54f,.54f})
            {
                var u=Track(x,side)+Vector3.up*.009f; var v=Track(x+1,side)+Vector3.up*.009f;
                var groove=Vector3.forward*(.073f+.012f*Sin(x));
                b.Face(Cel("Terrain"),Vector3.up,new Color(.66f,.78f,.94f),u,u+groove,v+groove,v);
            }
        }
        Surface(Group("The ridge gallery"),b,"Sledge road");
    }
}
