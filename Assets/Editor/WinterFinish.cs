using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

// Add modelling to the existing painted meshes without changing the material slots,
// instances, interaction pivots, prefab overrides or physics hierarchy.
internal sealed partial class WinterFinish
{
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    static Vector3 P(float x,float y,float z)=>new(x,y,z);
    static Color C(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
    const int White=0xffffff, Ice=0xaacdf9, Cream=0xffe7ac, Pine=0x18535b, Ruby=0xc53249,
        Ink=0x302444, Plum=0x71354d, Jade=0x36bca2, Brass=0xf5b54f;
    static readonly int[] Both={-1,1};

    // Marker materials for StorybookMesh's slot ordering. Only vertex data is copied.
    readonly Material[] markers=Array.ConvertAll(new[]{"Blue porcelain snow","Ink bark","Old gold",
        "Glacier ink","Midnight needles","Honey larch","Madder lacquer"},
        s=>AssetDatabase.LoadAssetAtPath<Material>("Assets/Storybook/"+s+".mat"));
    StorybookMesh art;
    Vector3[] source;
    Bounds bounds;

    void Apply(string path,int original,Action draw,bool reshape=false)
    {
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/"+path+".asset");
        if(!mesh || mesh.vertexCount<original || mesh.uv.Length!=0)
            throw new InvalidOperationException("Review mesh format before finishing "+path);
        source=mesh.vertices;
        Array.Resize(ref source,original);
        bounds=new Bounds(source[0],Vector3.zero);
        foreach(var p in source) bounds.Encapsulate(p);
        art=new StorybookMesh();
        draw();
        var addition=art.Bake("Trim");
        try
        {
            if(addition.vertexCount==0 || original+addition.vertexCount>=65535)
                throw new InvalidOperationException("Check detail budget on "+path);
            if(mesh.vertexCount!=original)
            {
                if(mesh.vertexCount==original+addition.vertexCount && mesh.vertices[original]==addition.vertices[0])
                    return;
                throw new InvalidOperationException("Rebuild the base mesh before changing the trim on "+path);
            }
            var verts=new List<Vector3>(source);
            var normals=new List<Vector3>(mesh.normals);
            var colors=new List<Color>(mesh.colors);
            while(colors.Count<original) colors.Add(Color.white);
            verts.AddRange(addition.vertices);
            normals.AddRange(addition.normals);
            colors.AddRange(addition.colors);
            var faces=new List<int>[mesh.subMeshCount];
            for(int i=0;i<faces.Length;i++) faces[i]=new List<int>(mesh.GetTriangles(i));
            for(int i=0;i<addition.subMeshCount;i++)
            {
                int slot=Array.IndexOf(markers,art.materials[i]);
                if(slot<0 || slot>=faces.Length) throw new InvalidOperationException("Bad slot on "+path);
                foreach(int index in addition.GetTriangles(i)) faces[slot].Add(original+index);
            }
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetColors(colors);
            for(int i=0;i<faces.Length;i++) mesh.SetTriangles(faces[i],i,false);
            if(reshape)
            {
                mesh.RecalculateNormals();
                SurfaceLighting.Align(mesh);
            }
            mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
        }
        finally { UnityEngine.Object.DestroyImmediate(addition); }
    }

    void Bar(int slot,Vector3 a,Vector3 b,float r,float end,int color=White,int count=6)
        =>art.Beam(markers[slot],a,b,r,end,count,C(color));
    void Box(int slot,Vector3 center,Vector3 size,int color=White)
        =>art.Box(markers[slot],center,size,C(color));
    void Line(int slot,float width,int color,params Vector3[] points)
    {
        for(int i=1;i<points.Length;i++) Bar(slot,points[i-1],points[i],width,width,color,5);
    }
    void Puff(int slot,Vector3 p,float w,float h,float d,int color=White,int n=9)
    {
        var tint=C(color);
        Vector3[] Row(float v,float r)=>StorybookMesh.Ring(p+Y*(v*h),w*r,d*r,n);
        art.Shell(markers[slot],new[]{(Row(-.63f,.78f),Color.Lerp(tint,C(0x5c628b),.26f)),
            (Row(.05f,1),tint),(Row(.726f,.68f),tint)},p-Y*h,p+Y*h);
    }
    void Hoop(int slot,Vector3 p,Vector3 u,Vector3 v,float r,int color=White,int count=16)
    {
        Vector3 Pt(int i)=>p+u*Cos(i*2*PI/count)+v*Sin(i*2*PI/count);
        for(int i=0;i<count;i++) Bar(slot,Pt(i),Pt(i+1),r,r,color,5);
    }
    void Star(int slot,Vector3 p,Vector3 u,Vector3 v,int rays=4,int color=White)
    {
        var n=Vector3.Cross(u,v).normalized;
        Vector3 Arm(int i)=>p+(u*Cos(i*PI/rays)+v*Sin(i*PI/rays))*(i%2==0?1:.32f);
        var peak=p+n*(.18f*u.magnitude);
        for(int i=0;i<rays*2;i++)
            art.Face(markers[slot],n,C(color)*(i%2==0?1:.73f),peak,Arm(i),Arm(i+1));
    }
    void Jewel(int slot,Vector3 p,float r,int color=White)
        =>art.Shell(markers[slot],new[]{(StorybookMesh.Ring(p,r,r,6),C(color))},p-Y*r*1.72f,p+Y*r*1.31f);
    void Frost(int slot,Vector3 p,float r,int color=White)
    {
        for(int i=0;i<3;i++)
        {
            var u=P(Cos(i*PI/3),Sin(i*PI/3),0);
            Bar(slot,p-u*r,p+u*r,.067f*r,.067f*r,color,4);
            var v=P(u.y,-u.x,0)*r*.212f;
            foreach(int s in Both)
            {
                var joint=p+s*.49f*r*u;
                var tip=joint+u*s*.234f*r;
                Line(slot,.044f*r,color,tip-v,joint,tip+v);
            }
        }
    }
}
