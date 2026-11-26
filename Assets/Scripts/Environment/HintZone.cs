using UnityEngine;

// Shows a short line of text at the bottom of the screen while the player is inside this area.
// Used to teach the time switch and to tell a little story about the place.
[RequireComponent(typeof(BoxCollider2D))]
public class HintZone : MonoBehaviour
{
    [TextArea] public string text;

    static HintZone current;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null) current = this;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null && current == this) current = null;
    }

    void OnGUI()
    {
        if (current != this || string.IsNullOrEmpty(text)) return;
        var style = new GUIStyle(GUI.skin.box) { fontSize = 20, wordWrap = true, alignment = TextAnchor.MiddleCenter };
        GUI.Box(new Rect(Screen.width / 2 - 360, Screen.height - 90, 720, 56), text, style);
    }
}
