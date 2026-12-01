using UnityEngine;
using UnityEngine.InputSystem;

internal readonly struct ExplorerInput
{
    public readonly Vector2 Move;
    public readonly bool Sprint, Jump, Crouch;

    public ExplorerInput(Keyboard keyboard, Gamepad pad)
    {
        Vector2 keys = Vector2.zero;
        if (keyboard != null)
        {
            keys.x = keyboard.dKey.ReadValue() - keyboard.aKey.ReadValue();
            keys.y = keyboard.wKey.ReadValue() - keyboard.sKey.ReadValue();
        }
        Vector2 stick = pad?.leftStick.ReadValue() ?? Vector2.zero;
        Move = Vector2.ClampMagnitude(keys.sqrMagnitude > stick.sqrMagnitude ? keys : stick, 1);
        Sprint = keyboard?.leftShiftKey.isPressed == true || pad?.leftStickButton.isPressed == true;
        Jump = keyboard?.spaceKey.wasPressedThisFrame == true || pad?.buttonSouth.wasPressedThisFrame == true;
        Crouch = keyboard?.leftCtrlKey.isPressed == true || pad?.buttonEast.isPressed == true;
    }
}
