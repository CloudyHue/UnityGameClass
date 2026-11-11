using UnityEngine;

public class SwarmHealth : MonoBehaviour, IAttackble
{
    private float health = SwarmStats.MaxHealth;
    public bool IsDead = false;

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
        IsDead = true;
        Destroy(gameObject);
        PlayerXP.AwardXP(10);
    }

}
