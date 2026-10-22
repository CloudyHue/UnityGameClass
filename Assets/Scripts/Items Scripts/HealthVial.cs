using UnityEngine;

public class HealthVial : MonoBehaviour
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
            health.AddHealth(0.25f * PlayerStats.MaxHealth);
            Destroy(gameObject);
        }
    }

}
