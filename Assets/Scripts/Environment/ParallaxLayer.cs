using UnityEngine;

// One background layer. Far layers move almost with the camera (factor near 1),
// near layers move less (factor near 0). That difference gives a feeling of depth.
public class ParallaxLayer : MonoBehaviour
{
    [Range(0f, 1f)] public float factor = 0.5f;
    public float verticalFactor = 0.9f;

    Transform cam;
    Vector3 start;
    Vector3 camStart;

    void Start()
    {
        cam = Camera.main.transform;
        start = transform.position;
        camStart = cam.position;
    }

    void LateUpdate()
    {
        Vector3 moved = cam.position - camStart;
        transform.position = new Vector3(start.x + moved.x * factor,
                                         start.y + moved.y * verticalFactor,
                                         start.z);
    }
}
