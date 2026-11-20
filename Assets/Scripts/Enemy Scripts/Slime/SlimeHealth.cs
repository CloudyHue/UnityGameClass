using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class SlimeHealth : MonoBehaviour, IAttackble
{
    public enum SlimeSize {
        Small,
        Medium,
        Large
    }
    public GameObject SlimePrefab;

    public SlimeSize Size = SlimeSize.Large;

    public float SizeStatModifier {
        get
        {
            if (Size == SlimeSize.Large)
            {
                return 2f;
            } 
            else if (Size == SlimeSize.Medium)
            {
                return 1f;
            }
            else
            {
                return 0.5f;
            }
        }
    
    }


    private float health;
    public bool IsDead = false;
    public void Start()
    {
        health = SlimeStats.MaxHealth * SizeStatModifier;
        transform.localScale = new Vector3(SizeStatModifier, SizeStatModifier, SizeStatModifier);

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
        if (IsDead)
        {
            return;
        }

        if (Size != SlimeSize.Small)
        {
            // instantiate all three slimes
            Vector3 currentPos = gameObject.transform.position;

            Vector3 pos1 = currentPos;
            pos1.x += SizeStatModifier / 2; 
            Vector3 pos2 = currentPos;
            pos2.x -= SizeStatModifier / 2; 
            Vector3 pos3 = currentPos;
            pos3.y -= SizeStatModifier / 2;

            GameObject slime1 = Instantiate(SlimePrefab, pos1, Quaternion.identity);
            GameObject slime2 = Instantiate(SlimePrefab, pos2, Quaternion.identity);
            GameObject slime3 = Instantiate(SlimePrefab, pos3, Quaternion.identity);

            SlimeSize nextSize = (SlimeSize)((int) Size - 1);

            slime1.GetComponent<SlimeHealth>().Size = nextSize;
            slime2.GetComponent<SlimeHealth>().Size = nextSize;
            slime3.GetComponent<SlimeHealth>().Size = nextSize;

        }
        IsDead = true;
<<<<<<< Updated upstream
        Destroy(gameObject);
        PlayerXP.AwardXP(15 * SizeStatModifier);
=======

        PlayerXP.AwardXP(15 * SizeStatModifier);

        // Play the melt animation first if this slime has EnemyFeedback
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
