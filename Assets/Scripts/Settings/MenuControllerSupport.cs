using UnityEngine;
using UnityEngine.EventSystems;

// Makes the menus usable with a controller (and the keyboard arrows):
//  - when a panel opens, its first button is selected, so the D-pad / stick can move between buttons
//  - B (or Esc in the main menu) goes back
//  - Start opens and closes the pause menu in a level
public class MenuControllerSupport : MonoBehaviour
{
    [System.Serializable]
    public class Panel
    {
        public GameObject panel;        // e.g. MainMenuPanel, SettingsPanel, PausePanel
        public GameObject firstButton;  // what gets selected when this panel opens
    }

    public Panel[] panels;
    GameObject lastActive;

    MenuManager mainMenu;       // Zack's main menu script (if this is the main menu)
    PauseMenuManager pauseMenu; // Zack's pause menu script (if this is the pause menu)

    void Awake()
    {
        mainMenu = GetComponent<MenuManager>();
        pauseMenu = GetComponent<PauseMenuManager>();
    }

    void Update()
    {
        // Select the first button of whichever panel is open, once, when it opens.
        GameObject active = null;
        foreach (var p in panels)
            if (p.panel != null && p.panel.activeInHierarchy) { active = p.panel; if (active != lastActive) Select(p.firstButton); break; }
        lastActive = active;

        // If the mouse clicked empty space, give the controller something to move from again.
        if (active != null && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null
            && UnityEngine.InputSystem.Gamepad.current != null && UnityEngine.InputSystem.Gamepad.current.wasUpdatedThisFrame)
            foreach (var p in panels) if (p.panel == active) Select(p.firstButton);

        var pad = UnityEngine.InputSystem.Gamepad.current;
        bool padAllowed = GameSettings.InputMode != InputDeviceMode.KeyboardMouse;

        if (mainMenu != null)
        {
            // Back from Settings with B or Esc.
            if (mainMenu.SettingsPanel.activeSelf && GameInput.BackPressed()) mainMenu.CloseSettings();
        }

        if (pauseMenu != null && padAllowed && pad != null)
        {
            // Zack's script already handles Esc, so only the controller buttons are added here.
            if (pad.startButton.wasPressedThisFrame)
            {
                if (pauseMenu.SettingsPanel.activeSelf || pauseMenu.PausePanel.activeSelf) pauseMenu.ResumeGame();
                else pauseMenu.PauseGame();
            }
            else if (pad.buttonEast.wasPressedThisFrame)
            {
                if (pauseMenu.SettingsPanel.activeSelf) pauseMenu.CloseSettings();
                else if (pauseMenu.PausePanel.activeSelf) pauseMenu.ResumeGame();
            }
        }
    }

    static void Select(GameObject go)
    {
        if (go == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(go);
    }
}
