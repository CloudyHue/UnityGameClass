using UnityEngine;
using UnityEngine.Tilemaps;

// Follows the player but never shows past the edge of the map
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0f; // 0 = stick to the player (smoothest with pixel art)

    private Camera cam;
    private Bounds mapBounds;
    private Vector3 velocity;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (target == null)
        {
            GameObject player = GameObject.Find("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }

        FindMapBounds();

        if (target != null)
        {
            transform.position = Clamp(target.position);
        }
    }

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 goal = Clamp(target.position);

        if (smoothTime > 0f)
        {
            transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime);
        }
        else
        {
            transform.position = goal;
        }
    }

    private void FindMapBounds()
    {
        // The map is every tilemap in the scene added together
        bool first = true;

        foreach (Tilemap map in FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
        {
            map.CompressBounds();
            if (map.cellBounds.size.x == 0)
            {
                continue;
            }

            Bounds bounds = map.GetComponent<TilemapRenderer>().bounds;
            if (first)
            {
                mapBounds = bounds;
                first = false;
            }
            else
            {
                mapBounds.Encapsulate(bounds);
            }
        }
    }

    private Vector3 Clamp(Vector3 pos)
    {
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float x = mapBounds.center.x;
        float y = mapBounds.center.y;

        if (mapBounds.size.x > halfWidth * 2)
        {
            x = Mathf.Clamp(pos.x, mapBounds.min.x + halfWidth, mapBounds.max.x - halfWidth);
        }

        if (mapBounds.size.y > halfHeight * 2)
        {
            y = Mathf.Clamp(pos.y, mapBounds.min.y + halfHeight, mapBounds.max.y - halfHeight);
        }

        return new Vector3(x, y, transform.position.z);
    }
}
