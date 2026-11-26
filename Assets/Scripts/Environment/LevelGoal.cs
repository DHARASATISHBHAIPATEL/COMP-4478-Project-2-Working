using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// The end of the level. Touching it stops the player, shows a message,
// and goes back to the main menu after a few seconds.
[RequireComponent(typeof(BoxCollider2D))]
public class LevelGoal : MonoBehaviour
{
    public string nextScene = "MainMenuScene";
    public string message = "Level complete! You crossed the same place in two times.";

    bool reached;

    void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerMovement>();
        if (player == null || reached) return;
        reached = true;
        player.canMove = false;
        StartCoroutine(Finish());
    }

    IEnumerator Finish()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(nextScene);
    }

    void OnGUI()
    {
        if (!reached) return;
        var style = new GUIStyle(GUI.skin.box) { fontSize = 26, alignment = TextAnchor.MiddleCenter };
        GUI.Box(new Rect(Screen.width / 2 - 380, Screen.height / 2 - 40, 760, 80), message, style);
    }
}
