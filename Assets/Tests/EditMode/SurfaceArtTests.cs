using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class SurfaceArtTests
{
    [Test]
    public void PaintedFacesAreNondegenerateAndLitFromTheirVisibleSide()
    {
        int count=0, triangles=0;
        var files=AssetDatabase.FindAssets("t:Mesh",new[]{"Assets"})
            .Select(AssetDatabase.GUIDToAssetPath).Distinct();
        foreach(string path in files)
        foreach(var mesh in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>())
        {
            var p=mesh.vertices;
            var n=mesh.normals;
            var t=mesh.triangles;
            Assert.IsNotEmpty(t,mesh.name);
            Assert.AreEqual(p.Length,n.Length,mesh.name);
            for(int i=0;i<t.Length;i+=3)
            {
                int a=t[i], b=t[i+1], c=t[i+2];
                var face=Vector3.Cross(p[b]-p[a],p[c]-p[a]);
                if(!(face.sqrMagnitude>1e-17f && Vector3.Dot(face,n[a]+n[b]+n[c])>0))
                    Assert.Fail($"{mesh.name} triangle {i/3} has no area or faces away from the paint normal");
            }
            triangles+=t.Length/3;
            count++;
        }
        Assert.Positive(count);
        Debug.Log($"Art review: {count} mesh assets and {triangles} triangles.");
    }

    [Test]
    public void IllustratedPagesAndInventoryIconsKeepSourceResolution()
    {
        var images=Resources.Load<ItemCatalog>("WinterItems").items.Select(t=>t.icon)
            .Append(Resources.Load<Texture2D>("WinterMemories"));
        foreach(var image in images)
        {
            Assert.IsTrue(image);
            string path=AssetDatabase.GetAssetPath(image);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            importer.GetSourceTextureWidthAndHeight(out int width,out int height);
            Assert.AreEqual(width,image.width,path);
            Assert.AreEqual(height,image.height,path);
            Assert.AreEqual(TextureWrapMode.Clamp,image.wrapMode,path);
        }
    }
}
