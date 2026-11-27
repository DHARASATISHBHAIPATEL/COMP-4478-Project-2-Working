using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Adds the new settings rows (window mode, resolution, display, input device) to BOTH settings panels:
// the one in MainMenuScene and the one inside the PauseCanvas prefab.
// Zack's volume slider, fullscreen toggle and back button are kept and lined up in the same column.
// Menu: Tools > Settings > Add Settings Controls   (safe to run again, it replaces its own rows)
public static class SettingsMenuBuilder
{
    const string MainMenuScene = "Assets/Scenes/MainMenuScene.unity";
    const string PausePrefab = "Assets/PauseCanvas.prefab";
    const string ConfigPath = "Assets/Resources/GameSettingsConfig.asset";

    [MenuItem("Tools/Settings/Add Settings Controls")]
    public static void Build()
    {
        // 1. The config asset that lets every level spawn the pause menu.
        if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
        var config = AssetDatabase.LoadAssetAtPath<GameSettingsConfig>(ConfigPath);
        if (config == null) { config = ScriptableObject.CreateInstance<GameSettingsConfig>(); AssetDatabase.CreateAsset(config, ConfigPath); }
        config.pauseMenuPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PausePrefab);
        EditorUtility.SetDirty(config);

        // 2. Main menu.
        var scene = EditorSceneManager.OpenScene(MainMenuScene, OpenSceneMode.Single);
        var menu = Object.FindAnyObjectByType<MenuManager>();
        AddRows(menu.SettingsPanel, menu.VolumeSlider, menu.FullScreenToggle);
        var mainSupport = menu.GetComponent<MenuControllerSupport>();
        if (mainSupport == null) mainSupport = menu.gameObject.AddComponent<MenuControllerSupport>();
        mainSupport.panels = new[]
        {
            new MenuControllerSupport.Panel { panel = menu.MainMenuPanel, firstButton = Find(menu.MainMenuPanel, "PlayButton") },
            new MenuControllerSupport.Panel { panel = menu.SettingsPanel, firstButton = menu.VolumeSlider.gameObject },
        };
        EditorSceneManager.SaveScene(scene);

        // 3. Pause menu prefab.
        var root = PrefabUtility.LoadPrefabContents(PausePrefab);
        var pause = root.GetComponent<PauseMenuManager>();
        AddRows(pause.SettingsPanel, pause.VolumeSlider, pause.FullScreenToggle);
        var pauseSupport = root.GetComponent<MenuControllerSupport>();
        if (pauseSupport == null) pauseSupport = root.AddComponent<MenuControllerSupport>();
        pauseSupport.panels = new[]
        {
            new MenuControllerSupport.Panel { panel = pause.PausePanel, firstButton = Find(pause.PausePanel, "ResumeButton") },
            new MenuControllerSupport.Panel { panel = pause.SettingsPanel, firstButton = pause.VolumeSlider.gameObject },
        };
        PrefabUtility.SaveAsPrefabAsset(root, PausePrefab);
        PrefabUtility.UnloadPrefabContents(root);

        AssetDatabase.SaveAssets();
        Debug.Log("[Settings] Settings controls added to the main menu and the pause menu.");
    }

    // Lays out one settings panel as a single column: label on the left, control on the right.
    static void AddRows(GameObject panel, Slider volume, Toggle fullscreen)
    {
        var old = panel.transform.Find("AddedSettings");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var added = new GameObject("AddedSettings", typeof(RectTransform));
        added.transform.SetParent(panel.transform, false);
        Stretch((RectTransform)added.transform);
        added.transform.SetAsFirstSibling(); // behind Zack's controls, so it never covers them

        var res = new TMP_DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
            inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd"),
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"),
            checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd"),
            dropdown = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd"),
            mask = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UIMask.psd"),
        };

        Text(added, "Title", "Settings", 0, 205, 300, 40, 28, TextAlignmentOptions.Center);

        float y = 155, step = 40;
        Label(added, "Volume", y); Place(volume.transform, y); y -= step;
        Label(added, "Window mode", y); var windowMode = Dropdown(added, res, "WindowModeDropdown", y); y -= step;
        Label(added, "Fullscreen", y); Place(fullscreen.transform, y); y -= step;
        Label(added, "Resolution", y); var resolution = Dropdown(added, res, "ResolutionDropdown", y); y -= step;
        Label(added, "Display", y); var display = Dropdown(added, res, "DisplayDropdown", y); y -= step;
        Label(added, "Input device", y); var input = Dropdown(added, res, "InputDeviceDropdown", y); y -= step;
        var hint = Text(added, "ControlsHint", "", 0, y - 5, 460, 40, 14, TextAlignmentOptions.Center);
        hint.color = new Color(0.85f, 0.85f, 0.85f);

        var back = panel.transform.Find("BackButton");
        if (back != null) ((RectTransform)back).anchoredPosition = new Vector2(0, y - 60);

        var settings = panel.GetComponent<SettingsMenu>();
        if (settings == null) settings = panel.AddComponent<SettingsMenu>();
        settings.volumeSlider = volume;
        settings.fullscreenToggle = fullscreen;
        settings.windowModeDropdown = windowMode;
        settings.resolutionDropdown = resolution;
        settings.displayDropdown = display;
        settings.inputDropdown = input;
        settings.controlsHint = hint;
    }

    static void Place(Transform control, float y)
    {
        var rt = (RectTransform)control;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(70, y);
        rt.sizeDelta = new Vector2(220, rt.sizeDelta.y);
    }

    static void Label(GameObject parent, string text, float y)
    {
        Text(parent, "Label " + text, text, -115, y, 150, 30, 16, TextAlignmentOptions.Right);
    }

    static TextMeshProUGUI Text(GameObject parent, string name, string text, float x, float y, float w, float h, float size, TextAlignmentOptions align)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent.transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.alignment = align; t.color = Color.white;
        t.textWrappingMode = TextWrappingModes.Normal;
        return t;
    }

    static TMP_Dropdown Dropdown(GameObject parent, TMP_DefaultControls.Resources res, string name, float y)
    {
        var go = TMP_DefaultControls.CreateDropdown(res);
        go.name = name;
        go.transform.SetParent(parent.transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(70, y);
        rt.sizeDelta = new Vector2(220, 28);
        foreach (var t in go.GetComponentsInChildren<TextMeshProUGUI>(true)) t.fontSize = 14;
        return go.GetComponent<TMP_Dropdown>();
    }

    static GameObject Find(GameObject parent, string child)
    {
        var t = parent.transform.Find(child);
        return t != null ? t.gameObject : null;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    public static void BuildAndQuit() { Build(); EditorApplication.Exit(0); }
}
