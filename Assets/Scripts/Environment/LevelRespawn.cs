using UnityEngine;

// If the player falls into a pit, put them back at the last checkpoint they touched.
public class LevelRespawn : MonoBehaviour
{
    public static LevelRespawn Instance;

    public float fallLimitY = -6f;  // below this height the player has fallen out of the level

    Transform player;
    Rigidbody2D body;
    Vector3 respawnPoint;

    void Awake() { Instance = this; }

    void Start()
    {
        var movement = FindAnyObjectByType<PlayerMovement>();
        if (movement == null) return;
        player = movement.transform;
        body = movement.GetComponent<Rigidbody2D>();
        respawnPoint = player.position;
    }

    public void SetRespawnPoint(Vector3 point) { respawnPoint = point; }

    void Update()
    {
        if (player == null || player.position.y > fallLimitY) return;
        player.position = respawnPoint;
        body.linearVelocity = Vector2.zero;
    }
}
