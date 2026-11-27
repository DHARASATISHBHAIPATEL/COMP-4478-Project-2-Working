using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// A doorway: when the player walks into it, the screen fades and the player
// is moved to the start of the two-times level (used to leave the opening room).
[RequireComponent(typeof(BoxCollider2D))]
public class LevelEntrance : MonoBehaviour
{
    public Transform destination;   // where the player arrives
    public float fadeTime = 0.3f;

    bool used;

    void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerMovement>();
        if (player == null || used) return;
        used = true;
        StartCoroutine(Travel(player));
    }

    IEnumerator Travel(PlayerMovement player)
    {
        // simple black fade made in code
        var canvas = new GameObject("EntranceFade").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 101;
        var image = new GameObject("Fade").AddComponent<Image>();
        image.transform.SetParent(canvas.transform, false);
        image.rectTransform.anchorMin = Vector2.zero;
        image.rectTransform.anchorMax = Vector2.one;
        image.rectTransform.offsetMin = image.rectTransform.offsetMax = Vector2.zero;
        image.raycastTarget = false;

        player.canMove = false;
        for (float t = 0; t < fadeTime; t += Time.deltaTime) { image.color = new Color(0, 0, 0, t / fadeTime); yield return null; }
        image.color = Color.black;

        player.transform.position = destination.position;
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        if (LevelRespawn.Instance != null) LevelRespawn.Instance.SetRespawnPoint(destination.position);
        yield return new WaitForSeconds(0.15f);

        player.canMove = true;
        for (float t = 0; t < fadeTime; t += Time.deltaTime) { image.color = new Color(0, 0, 0, 1 - t / fadeTime); yield return null; }
        Destroy(canvas.gameObject);
    }
}
