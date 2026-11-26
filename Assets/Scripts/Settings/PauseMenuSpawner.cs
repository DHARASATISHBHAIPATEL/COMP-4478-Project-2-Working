using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

// Puts Zack's pause menu into every level automatically, so settings can be changed at any time
// without anyone having to add the pause menu to each scene by hand.
// The menu prefab is linked in Assets/Resources/GameSettingsConfig.
public static class PauseMenuSpawner
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Start()
    {
        SceneManager.sceneLoaded += (scene, mode) => AddPauseMenu(scene);
        AddPauseMenu(SceneManager.GetActiveScene());
    }

    static void AddPauseMenu(Scene scene)
    {
        if (scene.name == "MainMenuScene") return;                          // the main menu has its own settings
        if (Object.FindAnyObjectByType<PauseMenuManager>() != null) return; // this scene already has one

        var config = Resources.Load<GameSettingsConfig>("GameSettingsConfig");
        if (config == null || config.pauseMenuPrefab == null) return;
        Object.Instantiate(config.pauseMenuPrefab).name = "PauseCanvas";

        // Buttons only react to clicks and controllers when the scene has an EventSystem.
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }
    }
}
