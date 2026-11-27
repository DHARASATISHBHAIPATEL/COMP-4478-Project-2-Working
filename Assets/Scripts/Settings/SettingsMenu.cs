using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Sits on a Settings panel (main menu and pause menu both have one).
// Fills the dropdowns with the real options of this computer and saves every change straight away.
// Zack's volume slider and fullscreen toggle keep working and stay in sync with the new controls.
public class SettingsMenu : MonoBehaviour
{
    [Header("Zack's existing controls")]
    public Slider volumeSlider;
    public Toggle fullscreenToggle;

    [Header("New controls")]
    public TMP_Dropdown windowModeDropdown;
    public TMP_Dropdown resolutionDropdown;
    public TMP_Dropdown displayDropdown;
    public TMP_Dropdown inputDropdown;
    public TMP_Text controlsHint;

    List<Vector2Int> resolutions = new List<Vector2Int>();
    bool listening;

    void Awake()
    {
        volumeSlider?.onValueChanged.AddListener(GameSettings.SetVolume);
        fullscreenToggle?.onValueChanged.AddListener(OnFullscreenToggle);
        windowModeDropdown?.onValueChanged.AddListener(i => { GameSettings.SetWindowMode(GameSettings.WindowModes[i]); Refresh(); });
        resolutionDropdown?.onValueChanged.AddListener(i => GameSettings.SetResolution(resolutions[i].x, resolutions[i].y));
        displayDropdown?.onValueChanged.AddListener(GameSettings.SetDisplay);
        inputDropdown?.onValueChanged.AddListener(i => { GameSettings.SetInputMode((InputDeviceMode)i); Refresh(); });
    }

    // Every time the panel opens, show the current values.
    void OnEnable() { Refresh(); }

    void Update()
    {
        if (controlsHint != null) controlsHint.text = GameInput.ControlsHint();
    }

    public void Refresh()
    {
        if (volumeSlider) volumeSlider.SetValueWithoutNotify(GameSettings.Volume);
        if (fullscreenToggle) fullscreenToggle.SetIsOnWithoutNotify(GameSettings.WindowMode != FullScreenMode.Windowed);

        if (windowModeDropdown)
        {
            windowModeDropdown.ClearOptions();
            windowModeDropdown.AddOptions(new List<string>(GameSettings.WindowModeNames));
            windowModeDropdown.SetValueWithoutNotify(System.Array.IndexOf(GameSettings.WindowModes, GameSettings.WindowMode) is int m && m >= 0 ? m : 1);
        }

        if (resolutionDropdown)
        {
            resolutions = GameSettings.AvailableResolutions();
            var names = new List<string>();
            int current = 0;
            for (int i = 0; i < resolutions.Count; i++)
            {
                names.Add(resolutions[i].x + " x " + resolutions[i].y);
                if (resolutions[i].x == Screen.width && resolutions[i].y == Screen.height) current = i;
            }
            resolutionDropdown.ClearOptions();
            resolutionDropdown.AddOptions(names);
            resolutionDropdown.SetValueWithoutNotify(current);
        }

        if (displayDropdown)
        {
            var displays = GameSettings.AvailableDisplays();
            var names = new List<string>();
            for (int i = 0; i < displays.Count; i++) names.Add("Display " + (i + 1));
            if (names.Count == 0) names.Add("Display 1");
            displayDropdown.ClearOptions();
            displayDropdown.AddOptions(names);
            int current = Mathf.Max(0, displays.FindIndex(d => d.Equals(Screen.mainWindowDisplayInfo)));
            displayDropdown.SetValueWithoutNotify(current);
            displayDropdown.interactable = names.Count > 1; // nothing to choose with one monitor
        }

        if (inputDropdown)
        {
            inputDropdown.ClearOptions();
            inputDropdown.AddOptions(new List<string>(GameSettings.InputModeNames));
            inputDropdown.SetValueWithoutNotify((int)GameSettings.InputMode);
        }
    }

    void OnFullscreenToggle(bool on)
    {
        // Zack's toggle: on = borderless fullscreen, off = windowed (same as his original behaviour).
        GameSettings.SetWindowMode(on ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        if (windowModeDropdown) windowModeDropdown.SetValueWithoutNotify(on ? 1 : 2);
    }
}
