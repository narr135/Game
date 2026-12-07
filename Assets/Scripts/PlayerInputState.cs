using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerInputState
{
    private InputAction move;
    private InputAction jump;
    private InputAction fire;

    private float keyboardMove;
    private bool keyboardJumpPressed;
    private bool keyboardFirePressed;
    private bool keyboardFireHeld;

    private float gamepadMove;
    private bool gamepadJumpPressed;
    private bool gamepadFirePressed;
    private bool gamepadFireHeld;

    public float Move => Mathf.Abs(gamepadMove) > 0.01f ? gamepadMove : keyboardMove;
    public bool JumpPressed => keyboardJumpPressed || gamepadJumpPressed;
    public bool FirePressed => keyboardFirePressed || gamepadFirePressed;
    public bool FireHeld => keyboardFireHeld || gamepadFireHeld;

    public void Bind(InputActionMap map)
    {
        move = map.FindAction("Move", throwIfNotFound: true);
        jump = map.FindAction("Jump", throwIfNotFound: true);
        fire = map.FindAction("Fire", throwIfNotFound: true);

        move.performed += OnMovePerformed;
        move.canceled += OnMoveCanceled;
        jump.performed += OnJumpPerformed;
        fire.performed += OnFirePerformed;
        fire.canceled += OnFireCanceled;
    }

    public void Unbind()
    {
        if (move != null)
        {
            move.performed -= OnMovePerformed;
            move.canceled -= OnMoveCanceled;
        }

        if (jump != null)
            jump.performed -= OnJumpPerformed;

        if (fire != null)
        {
            fire.performed -= OnFirePerformed;
            fire.canceled -= OnFireCanceled;
        }

        move = jump = fire = null;
    }

    /// <summary>Applies fixed gamepad bindings for this player.</summary>
    public void ApplyGamepad(Gamepad gamepad)
    {
        if (gamepad == null)
            return;

        float x = gamepad.leftStick.ReadValue().x;
        gamepadMove = Mathf.Abs(x) < 0.2f ? 0f : x;

        if (gamepad.buttonSouth.wasPressedThisFrame)
            gamepadJumpPressed = true;

        if (gamepad.buttonWest.wasPressedThisFrame)
            gamepadFirePressed = true;

        gamepadFireHeld = gamepad.buttonWest.isPressed;
    }

    public void ClearGamepadInput()
    {
        gamepadMove = 0f;
        gamepadJumpPressed = false;
        gamepadFirePressed = false;
        gamepadFireHeld = false;
    }

    /// <summary>Clears one-frame button presses at the end of the frame.</summary>
    public void ClearFrameFlags()
    {
        keyboardJumpPressed = false;
        keyboardFirePressed = false;
        gamepadJumpPressed = false;
        gamepadFirePressed = false;
    }

    private void OnMovePerformed(InputAction.CallbackContext context) => keyboardMove = context.ReadValue<float>();
    private void OnMoveCanceled(InputAction.CallbackContext context) => keyboardMove = 0f;
    private void OnJumpPerformed(InputAction.CallbackContext context) => keyboardJumpPressed = true;

    private void OnFirePerformed(InputAction.CallbackContext context)
    {
        keyboardFirePressed = true;
        keyboardFireHeld = true;
    }

    private void OnFireCanceled(InputAction.CallbackContext context) => keyboardFireHeld = false;
}
