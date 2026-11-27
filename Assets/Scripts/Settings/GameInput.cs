using UnityEngine;
using UnityEngine.InputSystem;

// One place that answers "is the player pressing jump?" for keyboard AND controller.
// It follows the Input Device setting (GameSettings), so the same code works for both.
public static class GameInput
{
    public static bool UsingController { get; private set; }  // which device was used last (for button hints)

    static bool KeyboardAllowed => GameSettings.InputMode != InputDeviceMode.Controller || !GameSettings.ControllerConnected;
    static bool ControllerAllowed => GameSettings.InputMode != InputDeviceMode.KeyboardMouse;

    public static float MoveX()
    {
        float x = 0f;
        var kb = Keyboard.current;
        if (KeyboardAllowed && kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
            if (x != 0f) UsingController = false;
        }
        var pad = Gamepad.current;
        if (ControllerAllowed && pad != null)
        {
            float stick = pad.leftStick.x.ReadValue() + pad.dpad.x.ReadValue();
            if (Mathf.Abs(stick) > 0.3f) { x += Mathf.Sign(stick); UsingController = true; }
        }
        return Mathf.Clamp(x, -1f, 1f);
    }

    public static bool JumpPressed() =>
        Pressed(Keyboard.current?.spaceKey, Gamepad.current?.buttonSouth);

    public static bool RunHeld()
    {
        bool key = KeyboardAllowed && Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        bool pad = ControllerAllowed && Gamepad.current != null &&
                   (Gamepad.current.buttonWest.isPressed || Gamepad.current.rightTrigger.isPressed);
        return key || pad;
    }

    public static bool PausePressed() =>
        Pressed(Keyboard.current?.escapeKey, Gamepad.current?.startButton);

    public static bool BackPressed() =>
        Pressed(Keyboard.current?.escapeKey, Gamepad.current?.buttonEast);

    static bool Pressed(UnityEngine.InputSystem.Controls.ButtonControl key, UnityEngine.InputSystem.Controls.ButtonControl button)
    {
        if (KeyboardAllowed && key != null && key.wasPressedThisFrame) { UsingController = false; return true; }
        if (ControllerAllowed && button != null && button.wasPressedThisFrame) { UsingController = true; return true; }
        return false;
    }

    // Short control guide for the current device, shown in the settings menu.
    public static string ControlsHint()
    {
        bool pad = GameSettings.InputMode == InputDeviceMode.Controller ||
                   (GameSettings.InputMode == InputDeviceMode.Auto && UsingController);
        if (pad && GameSettings.ControllerConnected)
            return "Move: Left stick   Jump: A   Run: X / RT   Pause: Start   Back: B";
        if (GameSettings.InputMode == InputDeviceMode.Controller && !GameSettings.ControllerConnected)
            return "No controller found. The keyboard keeps working until one is plugged in.";
        return "Move: A / D   Jump: Space   Run: Shift   Pause: Esc";
    }
}
