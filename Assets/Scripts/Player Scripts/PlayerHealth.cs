using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    private float health;
    private float defense;

    public bool IsDead { get; private set; }

    [SerializeField] TMP_Text healthText;
    [SerializeField] TMP_Text defenseText;
    private bool isInitialized = false;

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
        if (string.Equals(SceneManager.GetActiveScene().name, "MapLobby"))
        {
            health = PlayerStats.CurrentHealth;
            defense = PlayerStats.CurrentDefense;
            yield break;
        }

        yield return new WaitUntil(() => SaveManager.HasLoadedSave);

        health = PlayerStats.CurrentHealth;
        defense = PlayerStats.CurrentDefense;

        IsDead = false;

        deathUI.SetActive(false);

        UpdateHealthText();
        UpdateDefenseText();

        isInitialized = true;
    }

    void Update()
    {
        if (!isInitialized || IsDead)
            return;

        RegenHealth(PlayerStats.HealthRegen);
    }

    public void FullHeal()
    {
        if (!isInitialized)
            return;

        health = PlayerStats.MaxHealth;

        SaveCurrentHealth();
        UpdateHealthText();
    }

    public void AddHealth(float amount)
    {
        if (!isInitialized || IsDead)
            return;

        health = Mathf.Min(health + amount, PlayerStats.MaxHealth);

        SaveCurrentHealth();
        UpdateHealthText();
    }

    public void AddDefense(float amount)
    {
        if (!isInitialized || IsDead)
            return;

        defense = Mathf.Min(defense + amount, PlayerStats.MaxDefense);

        SaveCurrentDefense();
        UpdateDefenseText();
    }

    public void TakeDamage(float amount)
    {
        if (!isInitialized || IsDead)
            return;

        PlayerSounds sounds = GetComponent<PlayerSounds>();
        if (sounds != null) sounds.PlayHurt();

        FlashRed();

        float healthAmount = (1f / 3f) * amount;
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
        else
        {
            SaveCurrentHealthAndDefense();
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
        GetComponent<SaveManager>().SaveGame(true);

        Time.timeScale = 0f;
    }

    public void RegenHealth(float healthRegen)
    {
        if (!isInitialized || IsDead)
            return;

        if (health >= PlayerStats.MaxHealth)
            return;

        health += healthRegen * Time.deltaTime;
        health = Mathf.Min(health, PlayerStats.MaxHealth);

        SaveCurrentHealth();
        UpdateHealthText();
    }

    private void FlashRed()
    {
        if (playerSprite == null)
            return;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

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

    private void SaveCurrentHealth()
    {
        PlayerStats.CurrentHealth = health;
    }

    private void SaveCurrentDefense()
    {
        PlayerStats.CurrentDefense = defense;
    }

    private void SaveCurrentHealthAndDefense()
    {
        SaveCurrentHealth();
        SaveCurrentDefense();
    }
}
