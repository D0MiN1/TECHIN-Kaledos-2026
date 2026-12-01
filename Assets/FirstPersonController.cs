using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class FirstPersonController : MonoBehaviour
{
    [SerializeField] private Transform view;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float lookSensitivity = 0.12f;

    private MarketAdventure adventure;
    private CharacterController controller;
    private Vector3 spawnPosition;
    private Vector3 eyePosition;
    private Vector2 travel;
    private float stride, roll, bob, speed;
    private bool running;
    private float pitch;
    private float verticalSpeed;

    private void Awake()
    {
        adventure = gameObject.AddComponent<MarketAdventure>();
        controller = GetComponent<CharacterController>();
        spawnPosition = transform.position;
        eyePosition = view.localPosition;
    }

    private void Update()
    {
        if (adventure.BlocksInput) { travel = Vector2.zero; return; }
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            return;
        }

        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.Locked;

        float turn = 0f;
        Vector2 movement = Vector2.zero;
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            if (mouse != null)
            {
                Vector2 look = mouse.delta.ReadValue() * lookSensitivity;
                transform.Rotate(0f, look.x, 0f);
                pitch = Mathf.Clamp(pitch - look.y, -85f, 85f);
                turn = look.x;
            }

            if (keyboard != null)
            {
                movement.x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
                movement.y = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
                movement = Vector2.ClampMagnitude(movement, 1f);
            }
        }

        verticalSpeed = controller.isGrounded ? -2f : verticalSpeed + Physics.gravity.y * Time.deltaTime;
        running = keyboard != null && keyboard.leftShiftKey.isPressed && movement.y > 0;
        Vector2 target = movement * moveSpeed * (running ? 1.45f : 1f);
        travel = Vector2.MoveTowards(travel, target, 23f * Time.deltaTime);
        Vector3 velocity = transform.right * travel.x + transform.forward * travel.y;
        velocity.y = verticalSpeed;
        Vector3 before = transform.position;
        controller.Move(velocity * Time.deltaTime);
        Vector3 displacement = transform.position - before;
        displacement.y = 0f;
        speed = displacement.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        stride += displacement.magnitude * 2.25f;
        float smooth = 1f - Mathf.Exp(-10f * Time.deltaTime);
        bob = Mathf.Lerp(bob, controller.isGrounded ? Mathf.Clamp01(speed / moveSpeed) : 0f, smooth);
        roll = Mathf.Lerp(roll, Mathf.Clamp(-travel.x * .27f - turn * .35f, -2f, 2f), smooth);
        view.localPosition = eyePosition + new Vector3(Mathf.Sin(stride) * .022f,
            Mathf.Sin(stride * 2f) * .029f, 0f) * bob;
        view.localRotation = Quaternion.Euler(pitch, 0f, roll);

        if (transform.position.y < spawnPosition.y - 10f)
        {
            controller.enabled = false;
            transform.position = spawnPosition;
            controller.enabled = true;
            verticalSpeed = 0f;
        }
    }

    private static readonly string[] Directions = { "Š", "ŠR", "R", "PR", "P", "PV", "V", "ŠV" };
    private static readonly string[] EnglishDirections = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };

    private void OnGUI()
    {
        if (adventure.BlocksMovement) return;
        WinterUI.Prepare();
        float heading = transform.eulerAngles.y;
        int segment = Mathf.RoundToInt(heading / 45f) % 8;
        string direction = adventure.T(Directions[segment], EnglishDirections[segment]);
        WinterUI.Badge(new Rect(Screen.width / 2f - 54f, 14f, 108f, 30f),
            direction + "   " + Mathf.RoundToInt(heading) % 360 + "°");
        bool locked = Cursor.lockState == CursorLockMode.Locked;
        string label = locked ? (speed < .1f ? adventure.T("Stovi","Idle") : running ? adventure.T("Bėgi","Running") : adventure.T("Eini","Walking"))
            : adventure.T("Spustelėk žaidimo langą","Click to explore");
        WinterUI.Badge(new Rect(16f, Screen.height - 48f, locked ? 380f : 222f, 32f),
            locked ? label + adventure.T("   ·   Shift  bėgti   ·   I  krepšys   ·   K  gebėjimai   ·   Esc  meniu","   ·   Shift  run   ·   I  bag   ·   K  skills   ·   Esc  menu") : label);
        if (locked)
        {
            GUI.color = new Color(1f, 1f, 1f, .8f);
            GUI.DrawTexture(new Rect(Screen.width / 2f - 1.5f, Screen.height / 2f - 1.5f, 3f, 3f), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
    }
}
