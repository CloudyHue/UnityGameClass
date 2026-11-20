using UnityEngine;
using UnityEngine.Tilemaps;

// Follows the player but never shows past the edge of the map.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    [Tooltip("0 = stick to the player (smoothest with pixel art)")]
    public float smoothTime = 0f;

    Camera cam;
    Bounds mapBounds;
    Vector3 velocity;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (target == null)
        {
            GameObject player = GameObject.Find("Player");
            if (player != null) target = player.transform;
        }

        // The map is every tilemap in the scene added together
        bool first = true;
        foreach (Tilemap map in FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
        {
            map.CompressBounds();
            if (map.cellBounds.size.x == 0) continue;
            Bounds b = map.GetComponent<TilemapRenderer>().bounds;
            if (first) { mapBounds = b; first = false; }
            else mapBounds.Encapsulate(b);
        }

        if (target != null) transform.position = Clamp(target.position);
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 goal = Clamp(target.position);
        transform.position = smoothTime > 0f ? Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime) : goal;
    }

    Vector3 Clamp(Vector3 pos)
    {
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        float x = mapBounds.size.x > halfW * 2 ? Mathf.Clamp(pos.x, mapBounds.min.x + halfW, mapBounds.max.x - halfW) : mapBounds.center.x;
        float y = mapBounds.size.y > halfH * 2 ? Mathf.Clamp(pos.y, mapBounds.min.y + halfH, mapBounds.max.y - halfH) : mapBounds.center.y;
        return new Vector3(x, y, transform.position.z);
    }
}
