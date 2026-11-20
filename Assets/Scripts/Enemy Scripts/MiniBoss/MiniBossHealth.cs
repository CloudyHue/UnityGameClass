using UnityEngine;
using UnityEngine.UI;

public class MiniBossHealth : MonoBehaviour, IAttackble
{
    public Slider healthBar;
    private const float bossHealthModifier = 5f;
    private float health = SkeletonStats.MaxHealth * bossHealthModifier;
    public bool IsDead = false;

    void Start()
    {
        healthBar.gameObject.SetActive(true);
        healthBar.minValue = 0f;
        healthBar.maxValue = 1f;
        healthBar.value = health / (SkeletonStats.MaxHealth * bossHealthModifier);
    }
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
        healthBar.value = health / (SkeletonStats.MaxHealth * bossHealthModifier);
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

    void Die()
    {
        IsDead = true;
        healthBar.gameObject.SetActive(false);
<<<<<<< Updated upstream
        PlayerXP.AwardXP(500);
        Destroy(gameObject);
=======

        PlayerXP.AwardXP(500);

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
