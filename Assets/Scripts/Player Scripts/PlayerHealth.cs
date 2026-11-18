using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public float health;
    public float defense;

    public bool IsDead { get; private set; }

    [SerializeField] TMP_Text healthText;
    [SerializeField] TMP_Text defenseText;
    [SerializeField] private GameObject deathUI;

    void Start()
    {
        health = PlayerStats.MaxHealth;
        defense = PlayerStats.MaxDefense;

        deathUI.SetActive(false);

        UpdateHealthText();
        UpdateDefenseText();
    }

    void Update()
    {
        if (!IsDead)
        {
            RegenHealth(PlayerStats.HealthRegen);
        }
    }

    public void FullHeal()
    {
        health = PlayerStats.MaxHealth;
        UpdateHealthText();
    }

    public void AddHealth(float amount)
    {
        if ((health + amount) > PlayerStats.MaxHealth)
        {
            health = PlayerStats.MaxHealth;
        }
        else
        {
            health += amount;
        }

        UpdateHealthText();
    }

    public void AddDefense(float amount)
    {
        if ((defense + amount) > PlayerStats.MaxDefense)
        {
            defense = PlayerStats.MaxDefense;
        }
        else
        {
            defense += amount;
        }

        UpdateDefenseText();
    }

    public void TakeDamage(float amount)
    {
        if (IsDead)
            return;

        float healthAmount = (1 / 3f) * amount;
        float defenseAmount = amount - healthAmount;

        defense -= defenseAmount;

        if (defense < 0)
        {
            health += defense;
            defense = 0;
        }

        health -= healthAmount;

        if (health <= 0)
        {
            health = 0;
            Die();
        }

        UpdateHealthText();
        UpdateDefenseText();
    }

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        deathUI.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("Player died");
    }

    public void RegenHealth(float healthRegen)
    {
        if (health < PlayerStats.MaxHealth)
        {
            health += healthRegen * Time.deltaTime;
            UpdateHealthText();
        }
        else if (health > PlayerStats.MaxHealth)
        {
            health = PlayerStats.MaxHealth;
            UpdateHealthText();
        }
        else
        {
            return;
        }
    }

    public void UpdateHealthText()
    {
        healthText.text = "Player HP: " + Mathf.RoundToInt(health) + " / " + Mathf.RoundToInt(PlayerStats.MaxHealth);
    }

    public void UpdateDefenseText()
    {
        defenseText.text = "Player DP: " + Mathf.RoundToInt(defense) + " / " + Mathf.RoundToInt(PlayerStats.MaxDefense);
    }
}