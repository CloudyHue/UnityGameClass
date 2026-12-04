using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float health;
    public float defense;

    public bool IsDead { get; private set; }

    [SerializeField] TMP_Text healthText;
    [SerializeField] TMP_Text defenseText;

    [SerializeField] private Image healthFill;
    [SerializeField] private Image armorFill;

    [SerializeField, Range(0f, 1f)] private float healthFillMax = 0.78f;
    [SerializeField, Range(0f, 1f)] private float armorFillMax = 0.62f;

    [SerializeField] private GameObject deathUI;

    [Header("Hit Feedback")]
    [Tooltip("The player's visible sprite (Blue Player Art). Flashes red when hit.")]
    [SerializeField] SpriteRenderer playerSprite;
    [SerializeField] Color hitFlashColor = new Color(1f, 0.35f, 0.35f);
    [SerializeField] float hitFlashTime = 0.15f;

    private Coroutine flashRoutine;
    IEnumerator Start()
    {
        yield return new WaitUntil(() => SaveManager.HasLoadedSave);

        health = PlayerStats.CurrentHealth;
        defense = PlayerStats.CurrentDefense;

        deathUI.SetActive(false);

        SaveCurrentHealthAndDefense();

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
        SaveCurrentHealthAndDefense();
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
        SaveCurrentHealthAndDefense();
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
        SaveCurrentHealthAndDefense();

        UpdateDefenseText();
    }

    public void TakeDamage(float amount)
    {
        if (IsDead)
            return;
        PlayerSounds sounds = GetComponent<PlayerSounds>();
        if (sounds != null) sounds.PlayHurt();

        FlashRed();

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

        SaveCurrentHealthAndDefense();

        UpdateHealthText();
        UpdateDefenseText();
    }

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        deathUI.SetActive(true);
        GetComponent<SaveManager>().SaveGame(true);

        Time.timeScale = 0f;

        Debug.Log("Player died");
    }

    public void RegenHealth(float healthRegen)
    {
        if (health < PlayerStats.MaxHealth)
        {
            health += healthRegen * Time.deltaTime;
            SaveCurrentHealthAndDefense();
            UpdateHealthText();
        }
        else if (health > PlayerStats.MaxHealth)
        {
            health = PlayerStats.MaxHealth;
            SaveCurrentHealthAndDefense();
            UpdateHealthText();
        }
        else
        {
            return;
        }
    }
    private void FlashRed()
    {
        if (playerSprite == null)
        {
            return;
        }

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        playerSprite.color = hitFlashColor;
        yield return new WaitForSeconds(hitFlashTime);
        playerSprite.color = Color.white;
        flashRoutine = null;
    }

    public void UpdateHealthText()
    {
        healthText.text = $"{Mathf.RoundToInt(health)}/{Mathf.RoundToInt(PlayerStats.MaxHealth)}";

        if (healthFill != null)
        {
            healthFill.fillAmount = PlayerStats.MaxHealth > 0f
                ? Mathf.Clamp01(health / PlayerStats.MaxHealth) * healthFillMax
                : 0f;
        }
    }

    public void UpdateDefenseText()
    {
        defenseText.text = $"{Mathf.RoundToInt(defense)}/{Mathf.RoundToInt(PlayerStats.MaxDefense)}";

        if (armorFill != null)
        {
            armorFill.fillAmount = PlayerStats.MaxDefense > 0f
                ? Mathf.Clamp01(defense / PlayerStats.MaxDefense) * armorFillMax
                : 0f;
        }
    }

    private void SaveCurrentHealthAndDefense()
    {
        PlayerStats.CurrentHealth = health;
        PlayerStats.CurrentDefense = defense;
    }
}