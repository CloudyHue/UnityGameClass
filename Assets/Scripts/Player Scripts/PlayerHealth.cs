using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public float health = PlayerStats.MaxHealth;
    [SerializeField] TMP_Text healthText;
    void Start()
    {
        UpdateHealthText();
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
        health += amount;
        UpdateHealthText();
    }
    public void TakeDamage(float amount)
    {
        health -= amount;
        UpdateHealthText();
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
}
