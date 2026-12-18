using UnityEngine;
using UnityEngine.InputSystem;

internal readonly struct ExplorerInput
{
    public readonly Vector2 Move;
    public readonly bool Sprint, Jump, Crouch, Walk;

    public ExplorerInput(Keyboard keyboard, Gamepad pad)
    {
        Vector2 keys = Vector2.zero;
        if (keyboard != null)
        {
            float Axis(Key positive, Key alternate, Key negative, Key otherNegative)
            {
                float plus = keyboard[positive].isPressed || keyboard[alternate].isPressed ? 1f : 0f;
                float minus = keyboard[negative].isPressed || keyboard[otherNegative].isPressed ? 1f : 0f;
                return plus - minus;
            }
            keys.x = Axis(Key.D, Key.RightArrow, Key.A, Key.LeftArrow);
            keys.y = Axis(Key.W, Key.UpArrow, Key.S, Key.DownArrow);
        }
        Vector2 stick = pad?.leftStick.ReadValue() ?? Vector2.zero;
        Move = Vector2.ClampMagnitude(keys.sqrMagnitude > stick.sqrMagnitude ? keys : stick, 1);
        Walk = keyboard?.leftAltKey.isPressed == true || pad?.leftShoulder.isPressed == true;
        Sprint = keyboard?.leftShiftKey.isPressed == true || pad?.leftStickButton.isPressed == true;
        Jump = keyboard?.spaceKey.wasPressedThisFrame == true || pad?.buttonSouth.wasPressedThisFrame == true;
        Crouch = keyboard?.leftCtrlKey.isPressed == true || pad?.buttonEast.isPressed == true;
    }
}
