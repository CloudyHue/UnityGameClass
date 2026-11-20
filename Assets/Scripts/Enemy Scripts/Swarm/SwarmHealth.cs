using UnityEngine;

public class SwarmHealth : MonoBehaviour, IAttackble
{
    private float health = SwarmStats.MaxHealth;
    public bool IsDead = false;

    public void Attack(float amount)
    {
        TakeDamage(amount);
    }
    public void TakeDamage(float amount)
    {
        if (IsDead)
        {
            return;
        }

        health -= amount;
        if (health <= 0)
        {
            Die();
        }
        else
        {
            EnemyFeedback feedback = GetComponent<EnemyFeedback>();
            if (feedback != null) feedback.PlayHurt();
        }
    }
    public void AddHealth(float amount)
    {
        health += amount;
    }

    void Die()
    {
        IsDead = true;
<<<<<<< Updated upstream
        Destroy(gameObject);
        PlayerXP.AwardXP(10);
=======

        PlayerXP.AwardXP(10);

        // Enemies with EnemyFeedback play their death animation first, then destroy themselves
        EnemyFeedback feedback = GetComponent<EnemyFeedback>();
        if (feedback != null)
        {
            feedback.PlayDeath();
        }
        else
        {
            Destroy(gameObject);
        }
>>>>>>> Stashed changes
    }

}
