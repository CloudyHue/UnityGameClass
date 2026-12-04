
using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        ApplyEffect(collision.gameObject);
        Destroy(gameObject);
    }

    protected abstract void ApplyEffect(GameObject player);
}
