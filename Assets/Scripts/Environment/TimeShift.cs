using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

// "Same place, two times."
// The level exists twice in this scene: once as the PRESENT and once as the PAST.
// Only one of them is switched on at a time. Pressing Q (or Y on a controller)
// fades the screen and swaps which one is on. The player stays exactly where they are.
public class TimeShift : MonoBehaviour
{
    [Header("The two versions of the level")]
    public GameObject presentWorld;   // parent of everything that only exists in the present
    public GameObject pastWorld;      // parent of everything that only exists in the past
    public Tilemap presentTiles;      // used to check for walls before switching
    public Tilemap pastTiles;

    [Header("Look")]
    public SpriteRenderer[] backgroundLayers;              // parallax layers, recoloured per time
    public Color presentTint = new Color(0.55f, 0.52f, 0.6f);  // grey, ruined
    public Color pastTint = Color.white;                       // bright, alive
    public float fadeTime = 0.15f;

    public bool InPresent { get; private set; }

    Collider2D playerCollider;
    Image fadeImage;
    bool shifting;
    string message;
    float messageTimer;

    void Start()
    {
        var player = FindAnyObjectByType<PlayerMovement>();
        if (player != null) playerCollider = player.GetComponent<Collider2D>();
        CreateFadeScreen();
        SetTime(true); // the level starts in the present
    }

    void Update()
    {
        bool pressed = (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
                    || (Gamepad.current != null && Gamepad.current.buttonNorth.wasPressedThisFrame);
        if (pressed && !shifting) TryShift();

        if (messageTimer > 0) messageTimer -= Time.deltaTime;
    }

    // Switch to the other time, unless the player would end up inside a wall there.
    public bool TryShift()
    {
        if (BlockedInOtherTime())
        {
            ShowMessage("Something solid stands here in the other time.");
            return false;
        }
        StartCoroutine(ShiftRoutine());
        return true;
    }

    // Looks at every tile the player's body covers, in the time we want to go to.
    bool BlockedInOtherTime()
    {
        if (playerCollider == null) return false;
        Tilemap other = InPresent ? pastTiles : presentTiles;
        Bounds body = playerCollider.bounds;
        body.Expand(-0.08f); // a little forgiveness at the edges
        // Both times share the same grid: one tile = one world unit, starting at (0, 0).
        // The level can sit anywhere in the scene, so measure from the level's own starting corner.
        Vector3 origin = presentWorld.transform.parent != null ? presentWorld.transform.parent.position : Vector3.zero;
        int minX = Mathf.FloorToInt(body.min.x - origin.x), maxX = Mathf.FloorToInt(body.max.x - origin.x);
        int minY = Mathf.FloorToInt(body.min.y - origin.y), maxY = Mathf.FloorToInt(body.max.y - origin.y);
        for (int x = minX; x <= maxX; x++)
            for (int y = minY; y <= maxY; y++)
                if (other.HasTile(new Vector3Int(x, y, 0))) return true;
        return false;
    }

    IEnumerator ShiftRoutine()
    {
        shifting = true;
        yield return Fade(0f, 1f);
        if (!BlockedInOtherTime()) SetTime(!InPresent); // check again, the player may have moved
        else ShowMessage("Something solid stands here in the other time.");
        yield return Fade(1f, 0f);
        shifting = false;
    }

    public void SetTime(bool present)
    {
        InPresent = present;
        presentWorld.SetActive(present);
        pastWorld.SetActive(!present);
        foreach (var layer in backgroundLayers)
            if (layer != null) layer.color = present ? presentTint : pastTint;
    }

    public void ShowMessage(string text)
    {
        message = text;
        messageTimer = 2.5f;
    }

    // ---- simple full-screen fade, made in code so no extra prefab is needed ----

    void CreateFadeScreen()
    {
        var canvasObject = new GameObject("TimeShiftFade");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var imageObject = new GameObject("Fade");
        imageObject.transform.SetParent(canvasObject.transform, false);
        fadeImage = imageObject.AddComponent<Image>();
        fadeImage.color = new Color(1f, 1f, 1f, 0f);
        fadeImage.raycastTarget = false;
        var rect = fadeImage.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    IEnumerator Fade(float from, float to)
    {
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            fadeImage.color = new Color(1f, 1f, 1f, Mathf.Lerp(from, to, t / fadeTime));
            yield return null;
        }
        fadeImage.color = new Color(1f, 1f, 1f, to);
    }

    void OnGUI()
    {
        var label = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
        label.normal.textColor = Color.white;
        GUI.Label(new Rect(20, 14, 400, 34), InPresent ? "PRESENT" : "PAST", label);

        if (messageTimer > 0 && !string.IsNullOrEmpty(message))
        {
            var box = new GUIStyle(GUI.skin.box) { fontSize = 20, wordWrap = true };
            GUI.Box(new Rect(Screen.width / 2 - 300, 60, 600, 44), message, box);
        }
    }
}
