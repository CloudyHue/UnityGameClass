using UnityEngine;

public class Bat : MonoBehaviour, IAttackble
{
    private float health;

    public void Attack(float amount)
    {
        health -= amount;
        if (health <= 0)
        {
            Destroy(gameObject);
            PlayerXP.AwardXP(3f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        collision.gameObject.GetComponent<PlayerHealth>().TakeDamage(1f);
    }
}
