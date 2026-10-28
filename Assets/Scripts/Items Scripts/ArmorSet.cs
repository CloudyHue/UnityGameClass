using UnityEngine;

public class ArmorSet : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.AddDefense(PlayerStats.MaxDefense);
            Destroy(gameObject);
        }
    }

}
