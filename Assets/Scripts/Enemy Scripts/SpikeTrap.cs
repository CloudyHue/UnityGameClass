using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [SerializeField] private float damage = 20f;
    [SerializeField] private float upTime = 1.5f;    // seconds the spikes stay up
    [SerializeField] private float downTime = 2f;    // seconds the spikes stay down

    private bool spikesUp = false;
    private float timer;
    private PlayerHealth player;   // the player standing on the trap (empty if nobody)

    private void Start()
    {
        SetSpikes(false);
    }

    private void Update()
    {
        // Counts down, then flips the spikes up or down
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            SetSpikes(!spikesUp);
        }
    }

    private void SetSpikes(bool up)
    {
        spikesUp = up;

        if (up)
        {
            timer = upTime;
            transform.localScale = new Vector3(1f, 1f, 1f);     // spikes full size

            // Hurts the player if they're standing on the trap
            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }
        else
        {
            timer = downTime;
            transform.localScale = new Vector3(1f, 0.3f, 1f);   // spikes squashed down
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.GetComponent<PlayerHealth>();

            // Hurts the player if they walk onto spikes that are already up
            if (spikesUp && player != null)
            {
                player.TakeDamage(damage);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = null;
        }
    }
}
