using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// All player options in one place: volume, window mode, resolution, monitor and input device.
// Values are saved with PlayerPrefs and applied again every time the game starts.
public enum InputDeviceMode { Auto = 0, KeyboardMouse = 1, Controller = 2 }

public static class GameSettings
{
    public static float Volume = 1f;
    public static FullScreenMode WindowMode = FullScreenMode.FullScreenWindow;
    public static int ResolutionWidth, ResolutionHeight;   // 0 = keep the current size
    public static int DisplayIndex;
    public static InputDeviceMode InputMode = InputDeviceMode.Auto;

    public static readonly string[] WindowModeNames = { "Fullscreen", "Borderless", "Windowed" };
    public static readonly FullScreenMode[] WindowModes =
        { FullScreenMode.ExclusiveFullScreen, FullScreenMode.FullScreenWindow, FullScreenMode.Windowed };
    public static readonly string[] InputModeNames = { "Auto (both)", "Keyboard & Mouse", "Controller" };

    // Runs once before the first scene loads, so the saved options are used from the start.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void LoadAndApplyOnStartup()
    {
        Load();
        AudioListener.volume = Volume;
        if (ResolutionWidth > 0) Screen.SetResolution(ResolutionWidth, ResolutionHeight, WindowMode);
        else Screen.fullScreenMode = WindowMode;
        ApplyInputDevices();
        InputSystem.onDeviceChange += (device, change) => ApplyInputDevices(); // a controller was plugged in or out
    }

    public static void Load()
    {
        Volume = PlayerPrefs.GetFloat("settings_volume", 1f);
        WindowMode = (FullScreenMode)PlayerPrefs.GetInt("settings_window_mode", (int)Screen.fullScreenMode);
        ResolutionWidth = PlayerPrefs.GetInt("settings_res_w", 0);
        ResolutionHeight = PlayerPrefs.GetInt("settings_res_h", 0);
        DisplayIndex = PlayerPrefs.GetInt("settings_display", 0);
        InputMode = (InputDeviceMode)PlayerPrefs.GetInt("settings_input", 0);
    }

    public static void Save()
    {
        PlayerPrefs.SetFloat("settings_volume", Volume);
        PlayerPrefs.SetInt("settings_window_mode", (int)WindowMode);
        PlayerPrefs.SetInt("settings_res_w", ResolutionWidth);
        PlayerPrefs.SetInt("settings_res_h", ResolutionHeight);
        PlayerPrefs.SetInt("settings_display", DisplayIndex);
        PlayerPrefs.SetInt("settings_input", (int)InputMode);
        PlayerPrefs.Save();
    }

    // ---------- volume ----------

    public static void SetVolume(float value)
    {
        Volume = value;
        AudioListener.volume = value;
        Save();
    }

    // ---------- window mode and resolution ----------

    public static void SetWindowMode(FullScreenMode mode)
    {
        WindowMode = mode;
        Screen.SetResolution(Screen.width, Screen.height, mode);
        Save();
    }

    // Every screen size the monitor supports, without duplicates (same size at other refresh rates).
    public static List<Vector2Int> AvailableResolutions()
    {
        var list = new List<Vector2Int>();
        foreach (var r in Screen.resolutions)
        {
            var size = new Vector2Int(r.width, r.height);
            if (!list.Contains(size)) list.Add(size);
        }
        if (list.Count == 0) list.Add(new Vector2Int(Screen.width, Screen.height));
        list.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
        return list;
    }

    public static void SetResolution(int width, int height)
    {
        ResolutionWidth = width;
        ResolutionHeight = height;
        Screen.SetResolution(width, height, WindowMode);
        Save();
    }

    // ---------- monitor ----------

    public static List<DisplayInfo> AvailableDisplays()
    {
        var list = new List<DisplayInfo>();
        Screen.GetDisplayLayout(list);
        return list;
    }

    public static void SetDisplay(int index)
    {
        var displays = AvailableDisplays();
        if (index < 0 || index >= displays.Count) return;
        DisplayIndex = index;
        // Put the window in the middle of the chosen monitor.
        var d = displays[index];
        var position = new Vector2Int((d.width - Screen.width) / 2, (d.height - Screen.height) / 2);
        if (Screen.fullScreenMode != FullScreenMode.Windowed) position = Vector2Int.zero;
        Screen.MoveMainWindowTo(d, position);
        Save();
    }

    // ---------- input device ----------

    public static void SetInputMode(InputDeviceMode mode)
    {
        InputMode = mode;
        ApplyInputDevices();
        Save();
    }

    // Turns devices on or off in the Input System, so the chosen device drives both the player and the menus.
    // Safety: "Controller" never switches the keyboard off when no controller is plugged in.
    public static void ApplyInputDevices()
    {
        bool hasGamepad = Gamepad.all.Count > 0;
        bool keyboardOn = InputMode != InputDeviceMode.Controller || !hasGamepad;
        bool gamepadOn = InputMode != InputDeviceMode.KeyboardMouse;

        foreach (var device in InputSystem.devices)
        {
            bool wanted = device is Gamepad ? gamepadOn : (device is Keyboard || device is Mouse) ? keyboardOn : true;
            if (wanted && !device.enabled) InputSystem.EnableDevice(device);
            if (!wanted && device.enabled) InputSystem.DisableDevice(device);
        }
    }

    public static bool ControllerConnected => Gamepad.all.Count > 0;
}
