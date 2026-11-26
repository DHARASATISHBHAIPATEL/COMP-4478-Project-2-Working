using UnityEngine;

// Smoothly follows the player and never shows anything outside the level.
public class CameraFollow : MonoBehaviour
{
    public Transform target;                    // the player
    public Vector2 offset = new Vector2(2f, 1.5f); // look a bit ahead and above the player
    public float smoothTime = 0.15f;

    [Header("Level edges (world units)")]
    public float minX = 0f, maxX = 72f, minY = -2f, maxY = 12f;

    Vector3 velocity;
    Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (target == null)
        {
            var player = FindAnyObjectByType<PlayerMovement>();
            if (player != null) target = player.transform;
        }
        if (target != null) transform.position = Wanted();
    }

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = Vector3.SmoothDamp(transform.position, Wanted(), ref velocity, smoothTime);
    }

    // Where the camera wants to be: near the player, but clamped to the level edges.
    Vector3 Wanted()
    {
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        float x = Mathf.Clamp(target.position.x + offset.x, minX + halfWidth, maxX - halfWidth);
        float y = Mathf.Clamp(target.position.y + offset.y, minY + halfHeight, maxY - halfHeight);
        return new Vector3(x, y, transform.position.z);
    }
}
