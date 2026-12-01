using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public sealed class IsometricCamera : ExplorerCamera
{
    public Transform target;
    [Range(0,360)] public float yaw = 45;
    [Range(15,75)] public float pitch = 35;
    [Min(2)] public float distance = 24;
    [Min(.01f)] public float followTime = .12f;
    public float size = 8, minimumSize = 4, maximumSize = 14;

    private Vector3 focus, velocity;
    protected override void OnEnable()
    {
        base.OnEnable();
        Lens.orthographic = true;
        if(target) focus = target.position + Vector3.up;
    }
    private void LateUpdate()
    {
        if (!target) return;
        bool paused = Time.timeScale == 0 || MarketMenuOpen();
        UpdateCursor(paused);
        if (paused) return;
        var mouse = Mouse.current;
        float scroll = mouse == null ? 0f : mouse.scroll.ReadValue().y;
        if (scroll != 0f)
            size = Mathf.Clamp(size - Mathf.Sign(scroll) * .65f * mouseSensitivity, minimumSize, maximumSize);
        Lens.orthographicSize = smoothCamera ? Mathf.Lerp(Lens.orthographicSize, size, 1-Mathf.Exp(-12*Time.deltaTime)) : size;
        focus = smoothCamera ? Vector3.SmoothDamp(focus,target.position+Vector3.up,ref velocity,followTime) : target.position + Vector3.up;
        transform.rotation = Quaternion.Euler(pitch,yaw,0);
        transform.position = focus - transform.forward * distance;
        // Move the near plane beyond an obstacle while keeping the explorer in frame.
        Vector3 point = target.position + Vector3.up;
        Vector3 ray = -transform.forward;
        float depth = Vector3.Dot(point-transform.position,transform.forward);
        Lens.nearClipPlane = Physics.SphereCast(point,.23f,ray,out var hit,distance,~0,QueryTriggerInteraction.Ignore)
            && !hit.transform.IsChildOf(target) ? Mathf.Clamp(depth-hit.distance+.35f,.1f,depth-.7f) : .1f;
    }
    private bool MarketMenuOpen() => target.TryGetComponent<MarketAdventure>(out var menu) && menu.BlocksInput;
    public override Vector3 GroundDirection(Vector2 input) =>
        Quaternion.Euler(0,yaw,0)*new Vector3(input.x,0,input.y);
}
