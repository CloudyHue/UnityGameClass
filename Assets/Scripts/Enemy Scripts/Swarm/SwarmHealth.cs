using UnityEngine;

public class SwarmHealth : MonoBehaviour, IAttackble
{
    private float health = SwarmStats.MaxHealth;

    void Start()
    {
        
    }
    public void Attack(float amount)
    {
        TakeDamage(amount);
    }
    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0)
        {
            Die();
        }
    }
    public void AddHealth(float amount)
    {
        health += amount;
    }

    void Die()
    {
        Destroy(gameObject);
    }

}
