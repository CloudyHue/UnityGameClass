using UnityEngine;

public class HealthPotion: MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.AddHealth(PlayerStats.MaxHealth);
            Destroy(gameObject);
        }
    }

}
