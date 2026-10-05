using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public float health = 100f;
    [SerializeField] TMP_Text healthText;
    void Start()
    {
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
    public void UpdateHealthText()
    {
        healthText.text = "Player HP: " + health;
    }
}
