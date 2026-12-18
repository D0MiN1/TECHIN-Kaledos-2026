using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class FoundationTests
{
    [SetUp] public void OpenLab() => EditorSceneManager.OpenScene("Assets/Scenes/IsometricLab.unity");
    [Test] public void CameraUsesOrthographicCameraRelativeMovement()
    {
        var rig=Camera.main.GetComponent<IsometricCamera>();
        Assert.IsTrue(Camera.main.orthographic);
        Assert.AreEqual(45,rig.yaw);
        Assert.That(Vector3.Dot(rig.GroundDirection(Vector2.up),new Vector3(1,0,1).normalized),Is.GreaterThan(.999f));
        Assert.IsNotNull(rig.target.GetComponent<CharacterController>());
    }
    [Test] public void NearbyVendorRequiresClearLineOfSight()
    {
        var vendor=Object.FindAnyObjectByType<MarketVendor>();
        var player=Object.FindAnyObjectByType<ExplorerController>().transform;
        var wall=GameObject.Find("Sightline wall").transform;
        player.position=vendor.transform.position+Vector3.back*3;
        Physics.SyncTransforms();
        Assert.IsNull(ProximityTarget.Nearest(player,new[]{vendor},4));
        wall.position+=Vector3.right*10;
        Physics.SyncTransforms();
        Assert.AreEqual(vendor,ProximityTarget.Nearest(player,new[]{vendor},4));
        Assert.IsNull(ProximityTarget.Nearest(player,new[]{vendor},2));
        var lens=Camera.main;
        lens.orthographic=false;
        lens.transform.SetPositionAndRotation(vendor.Point+Vector3.back*4,Quaternion.identity);
        Assert.AreSame(vendor,ProximityTarget.Nearest(player,new[]{vendor},4,lens));
        lens.transform.Rotate(0,180,0);
        Assert.IsNull(ProximityTarget.Nearest(player,new[]{vendor},4,lens));
    }
    [Test] public void MarketAndDieRemainAvailable()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        Assert.AreEqual(8,Object.FindObjectsByType<MarketVendor>(FindObjectsInactive.Exclude).Length);
        var die=new MarketDie();
        for(int i=1;i<=20;i++){die.Start(i);Assert.AreEqual(i,die.Value);}
        Assert.IsNotNull(RenderSettings.skybox);
    }
}
