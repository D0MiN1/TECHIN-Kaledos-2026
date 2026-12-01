using UnityEngine;
using UnityEngine.Rendering;

// A small orthographic view with the same projection scale supplies the scenery inside the opening.
// The main camera's depth buffer restricts the composite to surfaces in front of the traveller.
[RequireComponent(typeof(IsometricCamera))]
[DefaultExecutionOrder(100)]
public sealed class WallDissolve : MonoBehaviour
{
    [SerializeField, Range(1.35f, 3f)] private float radius = 1.65f;
    private Camera lens, window;
    private IsometricCamera rig;
    private Mesh quad;
    private Material dissolve;
    private RenderTexture view;
    private Transform cachedTarget;
    private CharacterController body;

    private void OnEnable()
    {
        rig = GetComponent<IsometricCamera>();
        lens = GetComponent<Camera>();
        view = new RenderTexture(256, 256, 24, RenderTextureFormat.DefaultHDR)
        {
            name = "Wall opening", hideFlags = HideFlags.HideAndDontSave,
            wrapMode = TextureWrapMode.Clamp
        };
        var cameraObject = new GameObject("Wall opening view") { hideFlags = HideFlags.HideAndDontSave };
        window = cameraObject.AddComponent<Camera>();
        window.enabled = false;
        window.orthographic = true;
        window.targetTexture = view;
        window.aspect = 1;
        window.useOcclusionCulling = false;
        dissolve = new Material(Resources.Load<Shader>("WallDissolve")) { hideFlags = HideFlags.HideAndDontSave };
        dissolve.mainTexture = view;
        quad = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
    }

    private void LateUpdate()
    {
        window.enabled = rig.isActiveAndEnabled && lens.enabled && rig.target != null;
        if (!window.enabled) return;
        if (cachedTarget != rig.target)
        {
            cachedTarget = rig.target;
            body = cachedTarget.GetComponent<CharacterController>();
        }

        var forward = lens.transform.forward;
        Vector3 center = body ? body.bounds.center : cachedTarget.position + Vector3.up;
        float halfHeight = body ? body.height * .5f : .9f;
        float capsuleRadius = body ? body.radius : .35f;
        float front = capsuleRadius + Mathf.Abs(forward.y) * Mathf.Max(0, halfHeight - capsuleRadius) + .16f;
        Vector3 plane = center - forward * front;
        float depth = Vector3.Dot(plane - lens.transform.position, forward);
        window.transform.SetPositionAndRotation(plane - forward * depth, lens.transform.rotation);
        window.nearClipPlane = Mathf.Max(.01f, depth);
        window.farClipPlane = Mathf.Max(window.nearClipPlane + 1, lens.farClipPlane);
        window.orthographicSize = radius;
        window.cullingMask = lens.cullingMask;
        window.clearFlags = lens.clearFlags;
        window.backgroundColor = lens.backgroundColor;
        window.depth = lens.depth - 1;

        var settings = new RenderParams(dissolve) { camera = lens, layer = cachedTarget.gameObject.layer,
            receiveShadows = false, shadowCastingMode = ShadowCastingMode.Off };
        Graphics.RenderMesh(settings, quad, 0,
            Matrix4x4.TRS(plane, lens.transform.rotation, new Vector3(2 * radius, 2 * radius, 1)));
    }

    private void OnDisable()
    {
        window.enabled = false;
        window.targetTexture = null;
        Destroy(window.gameObject);
        Destroy(dissolve);
        Destroy(view);
    }
}
