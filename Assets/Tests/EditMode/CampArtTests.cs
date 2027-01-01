using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class CampArtTests
{
    [Test]
    public void OnlyTheFlameDisappearsWhenRestoringACamp()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MainWorld.unity");
        var beds=Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include)
            .Where(f=>f.sharedMesh && f.sharedMesh.name=="Banked fire").ToArray();
        Assert.AreEqual(8,beds.Length);
        int usable=0;
        foreach(var bed in beds)
        {
            var flame=bed.transform.Find("Embers");
            Assert.IsTrue(flame && flame.Find("Firelight"),bed.name);
            var solid=bed.GetComponent<BoxCollider>();
            var surface=bed.GetComponent<MeshRenderer>();
            Assert.IsTrue(solid && solid.enabled && !solid.isTrigger && surface.enabled);
            Assert.Less(solid.bounds.max.y-surface.bounds.min.y,.25f);
            if(!bed.TryGetComponent<SupplyTarget>(out var target)) continue;
            usable++;
            Assert.AreSame(surface,target.focusRenderer);
            foreach(bool lit in new[]{false,true,false})
            {
                target.RestoreStoryNode(1,true,lit);
                Assert.AreEqual(lit,flame.gameObject.activeInHierarchy);
                Assert.IsTrue(bed.gameObject.activeInHierarchy && surface.enabled);
                Assert.IsTrue(surface.bounds.Contains(target.Point));
            }
        }
        Assert.AreEqual(2,usable);
    }
}
