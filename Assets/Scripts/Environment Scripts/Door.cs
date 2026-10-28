using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private Transform bars;             // the iron bars (child object)
    [SerializeField] private Collider2D solidCollider;   // blocks the doorway while the bars are up
    [SerializeField] private float openSpeed = 3f;       // how fast the bars sink into the floor

    private bool isOpen = false;
    private Vector3 barsStartPosition;

    private void Start()
    {
        barsStartPosition = bars.localPosition;
    }

    private void Update()
    {
        if (!isOpen)
        {
            return;
        }

        // Shrinks the bars toward 0 height so they sink into the floor
        float height = Mathf.MoveTowards(bars.localScale.y, 0f, openSpeed * Time.deltaTime);
        bars.localScale = new Vector3(1f, height, 1f);

        // Keeps the bottom of the bars on the floor while they shrink
        bars.localPosition = barsStartPosition + new Vector3(0f, (height - 1f) * 0.5f, 0f);
    }

    // Runs when something walks into the zone in front of the door
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isOpen || !other.CompareTag("Player"))
        {
            return;
        }

        // Opens the door so the player can walk through
        isOpen = true;
        solidCollider.enabled = false;
    }
}
