using UnityEngine;

public class ArmorShard : MonoBehaviour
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
            health.AddDefense(0.25f * PlayerStats.MaxDefense);
            Destroy(gameObject);
        }
    }

}
