using UnityEngine;

[RequireComponent(typeof(Camera))]
public abstract class ExplorerCamera : MonoBehaviour
{
    [Min(.05f)] public float mouseSensitivity = 1;
    [Range(40, 110)] public float perspectiveFov = 65;
    public bool smoothCamera = true;
    protected Camera Lens { get; private set; }

    protected virtual void OnEnable()
    {
        Lens = GetComponent<Camera>();
        Lens.fieldOfView = perspectiveFov;
    }

    protected virtual CursorLockMode GameplayCursor => CursorLockMode.None;

    protected void UpdateCursor(bool menuOpen)
    {
        var mode = menuOpen || !Application.isFocused ? CursorLockMode.None : GameplayCursor;
        if (Cursor.lockState != mode) Cursor.lockState = mode;
        Cursor.visible = mode != CursorLockMode.Locked;
    }

    public abstract Vector3 GroundDirection(Vector2 input);
}
