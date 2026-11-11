using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public float health;
    public float defense;

    [SerializeField] TMP_Text healthText;
    [SerializeField] TMP_Text defenseText;
    void Start()
    {
        health = PlayerStats.MaxHealth;
        defense = PlayerStats.MaxDefense;
        UpdateHealthText();
        UpdateDefenseText();
    }

    void Update()
    {
        RegenHealth(PlayerStats.HealthRegen);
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
        float healthAmount = (1 / 3f) * amount;
        float defenseAmount = amount - healthAmount;


        defense -= defenseAmount;
        if (defense < 0)
        {
            health += defense;
            defense = 0;
        }
        health -= healthAmount;
        UpdateHealthText();
        UpdateDefenseText();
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
