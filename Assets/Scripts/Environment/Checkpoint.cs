using UnityEngine;

// An invisible trigger. When the player walks through it, this becomes the respawn point.
[RequireComponent(typeof(BoxCollider2D))]
public class Checkpoint : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() == null) return;
        if (LevelRespawn.Instance != null) LevelRespawn.Instance.SetRespawnPoint(transform.position);
    }
}
