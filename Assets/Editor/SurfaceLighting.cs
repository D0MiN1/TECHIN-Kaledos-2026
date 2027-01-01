using System.Linq;
using UnityEditor;
using UnityEngine;

// Bake-time corrections only. Preserve the shared vertices, pigments, collision
// footprint and triangle budget of the sculpted surfaces.
internal static class SurfaceLighting
{
    static Vector3 Face(Vector3[] p,int a,int b,int c) =>
        Vector3.Cross(p[b]-p[a],p[c]-p[a]);

    // Face() emits a contiguous perimeter, triangulated from the first corner.
    // After shaping an outline that diagonal can fall outside a concave face.
    // Try another corner only when the original fan folds back over itself.
    static bool Recut(Vector3[] p,int[] triangles,int start,int end)
    {
        int count=(end-start)/3+2;
        if(count<4) return false;
        int first=triangles[start];
        bool reverse=triangles[start+1]==first+2;
        Vector3 area=Vector3.zero;
        for(int i=start;i<end;i+=3)
        {
            int b=first+1+(i-start)/3;
            if(triangles[i+1]!=b+(reverse?1:0) || triangles[i+2]!=b+(reverse?0:1)) return false;
            area+=Face(p,first,b,b+1);
        }
        for(int turn=0;turn<count;turn++)
        {
            int a=first+turn;
            bool fits=true;
            for(int j=1;j<count-1;j++)
                if(Vector3.Dot(area,Face(p,a,first+(turn+j)%count,first+(turn+j+1)%count))<=0)
                { fits=false; break; }
            if(!fits) continue;
            if(turn==0) return false;
            for(int j=1;j<count-1;j++)
            {
                int i=start+(j-1)*3;
                triangles[i]=a;
                triangles[i+(reverse?2:1)]=first+(turn+j)%count;
                triangles[i+(reverse?1:2)]=first+(turn+j+1)%count;
            }
            return true;
        }
        return false;
    }

    public static bool Align(Mesh mesh)
    {
        var p=mesh.vertices;
        bool recut=false;
        for(int sub=0;sub<mesh.subMeshCount;sub++)
        {
            int[] indices=mesh.GetTriangles(sub);
            bool changed=false;
            for(int i=0,end;i<indices.Length;i=end)
            {
                end=i+3;
                while(end<indices.Length && indices[end]==indices[i]) end+=3;
                changed|=Recut(p,indices,i,end);
            }
            if(!changed) continue;
            mesh.SetTriangles(indices,sub,false);
            recut=true;
        }
        if(recut) mesh.RecalculateNormals();

        // On a thin rolled lip, averaging by area can point the lighting normal
        // into the model. Project only the offending normals toward that face.
        var n=mesh.normals;
        var t=mesh.triangles;
        bool adjusted=false;
        for(int pass=0;pass<6;pass++)
        {
            bool changed=false;
            for(int i=0;i<t.Length;i+=3)
            {
                var face=Face(p,t[i],t[i+1],t[i+2]).normalized;
                if(face==Vector3.zero || Vector3.Dot(face,n[t[i]]+n[t[i+1]]+n[t[i+2]])>=.06f) continue;
                for(int j=i;j<i+3;j++)
                {
                    int v=t[j];
                    float dot=Vector3.Dot(face,n[v]);
                    if(dot<.15f) n[v]=(n[v]+face*(.15f-dot)).normalized;
                }
                changed=true;
            }
            if(!changed) break;
            adjusted=true;
        }
        if(adjusted) mesh.normals=n;
        return adjusted || recut;
    }

    [MenuItem("TECHIN/Art/Align sculpted surfaces")]
    public static void Refit()
    {
        var sources=new[]{"Storybook/Quill spruce","Toon/Glass spring","World/Atlas/Frostwood moraine",
            "World/Atlas/West skyline","World/Atlas/Hearth and joinery","World/Atlas/Gorge spire",
            "Gameplay/Resources/TrailSculptures"};
        foreach(var source in sources)
        foreach(var mesh in AssetDatabase.LoadAllAssetsAtPath("Assets/"+source+".asset").OfType<Mesh>())
        {
            if(!Align(mesh)) continue;
            Debug.Log("Aligned "+mesh.name);
            EditorUtility.SetDirty(mesh);
        }
        AssetDatabase.SaveAssets();
    }
}
