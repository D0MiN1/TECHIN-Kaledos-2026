using UnityEngine;
using UnityEngine.Rendering;

// Draw only into the game camera. Its opaque depth tells the effect which pixels a wall covers.
[RequireComponent(typeof(IsometricCamera))]
[DefaultExecutionOrder(100)]
public sealed class TravellerMist : MonoBehaviour
{
    private IsometricCamera rig;
    private Camera lens;
    private Transform cachedTarget;
    private MeshFilter[] parts;
    private MeshRenderer[] renderers;
    private Mesh quad;
    private Material visibleMask, cloud, silhouette;

    private void OnEnable()
    {
        rig = GetComponent<IsometricCamera>();
        lens = GetComponent<Camera>();
        var shader = Resources.Load<Shader>("TravellerMist");
        visibleMask = MakeMaterial(shader, 3049, CompareFunction.LessEqual, CompareFunction.Always, StencilOp.Replace);
        visibleMask.SetInt("_ColorMask", 0);
        cloud = MakeMaterial(shader, 3050, CompareFunction.Greater, CompareFunction.NotEqual, StencilOp.Keep);
        cloud.SetFloat("_Cloud", 1);
        silhouette = MakeMaterial(shader, 3051, CompareFunction.Greater, CompareFunction.NotEqual, StencilOp.Invert);
        quad = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
    }

    private static Material MakeMaterial(Shader shader, int queue, CompareFunction depth,
        CompareFunction stencil, StencilOp pass)
    {
        var material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave, renderQueue = queue };
        material.SetInt("_DepthTest", (int)depth);
        material.SetInt("_StencilTest", (int)stencil);
        material.SetInt("_StencilPass", (int)pass);
        return material;
    }

    private void LateUpdate()
    {
        if (!rig.enabled || !rig.target) return;
        if (cachedTarget != rig.target)
        {
            cachedTarget = rig.target;
            parts = cachedTarget.GetComponentsInChildren<MeshFilter>();
            renderers = new MeshRenderer[parts.Length];
            for (int i = 0; i < parts.Length; i++) renderers[i] = parts[i].GetComponent<MeshRenderer>();
        }
        Bounds bounds = default;
        bool hasBounds = false;
        for (int index = 0; index < parts.Length; index++)
        {
            var part = parts[index];
            if (!renderers[index] || !renderers[index].enabled || !part || !part.gameObject.activeInHierarchy || !part.sharedMesh) continue;
            var mesh = part.sharedMesh;
            var matrix = part.transform.localToWorldMatrix;
            Bounds partBounds = renderers[index].bounds;
            if (hasBounds) bounds.Encapsulate(partBounds);
            else { bounds = partBounds; hasBounds = true; }
            for (int i = 0; i < mesh.subMeshCount; i++)
            {
                Draw(mesh, visibleMask, matrix, i);
                Draw(mesh, silhouette, matrix, i);
            }
        }
        if (!hasBounds) return;
        var forward = lens.transform.forward;
        float front = ProjectExtent(bounds.extents, forward);
        float width = ProjectExtent(bounds.extents, lens.transform.right) * 2 + .75f;
        float height = ProjectExtent(bounds.extents, lens.transform.up) * 2 + .55f;
        var center = bounds.center - forward * (front + .04f);
        Draw(quad, cloud, Matrix4x4.TRS(center, lens.transform.rotation, new Vector3(width, height, 1)), 0);
    }

    private static float ProjectExtent(Vector3 extent, Vector3 axis) =>
        extent.x * Mathf.Abs(axis.x) + extent.y * Mathf.Abs(axis.y) + extent.z * Mathf.Abs(axis.z);

    private void Draw(Mesh mesh, Material material, Matrix4x4 matrix, int submesh)
    {
        var settings = new RenderParams(material) { camera = lens, layer = cachedTarget.gameObject.layer,
            shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false };
        Graphics.RenderMesh(settings, mesh, submesh, matrix);
    }

    private void OnDisable()
    {
        Destroy(visibleMask);
        Destroy(cloud);
        Destroy(silhouette);
    }
}
