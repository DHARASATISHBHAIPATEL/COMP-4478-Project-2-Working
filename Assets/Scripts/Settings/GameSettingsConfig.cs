using UnityEngine;

// A small settings asset (Assets/Resources/GameSettingsConfig) that tells the game
// which pause menu prefab to add to every level.
[CreateAssetMenu(menuName = "Game/Settings Config")]
public class GameSettingsConfig : ScriptableObject
{
    public GameObject pauseMenuPrefab;
}
