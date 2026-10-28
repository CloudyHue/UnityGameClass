using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Heals the player back to full HP
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            player.FullHeal();

            // Removes the potion
            Destroy(gameObject);
        }
    }
}
