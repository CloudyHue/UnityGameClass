using UnityEngine;

// Heals the player back to full HP when they walk over it
public class HealthPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player != null)
        {
            player.FullHeal();
        }

        Destroy(gameObject);
    }
}
