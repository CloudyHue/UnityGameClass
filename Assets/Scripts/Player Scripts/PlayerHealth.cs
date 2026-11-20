using System.Collections;
using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public float health;
    public float defense;
<<<<<<< Updated upstream

    public bool IsDead { get; private set; }

    [SerializeField] TMP_Text healthText;
    [SerializeField] TMP_Text defenseText;
    [SerializeField] private GameObject deathUI;

=======

    [SerializeField] TMP_Text healthText;
    [SerializeField] TMP_Text defenseText;

    [Header("Hit Feedback")]
    [Tooltip("The player's visible sprite (Blue Player Art). Flashes red when hit.")]
    [SerializeField] SpriteRenderer playerSprite;
    [SerializeField] Color hitFlashColor = new Color(1f, 0.35f, 0.35f);
    [SerializeField] float hitFlashTime = 0.15f;

    private Coroutine flashRoutine;
>>>>>>> Stashed changes
    void Start()
    {
        health = PlayerStats.MaxHealth;
        defense = PlayerStats.MaxDefense;
<<<<<<< Updated upstream

        deathUI.SetActive(false);

=======
>>>>>>> Stashed changes
        UpdateHealthText();
        UpdateDefenseText();
    }

<<<<<<< Updated upstream
    void Update()
    {
        if (!IsDead)
        {
            RegenHealth(PlayerStats.HealthRegen);
        }
    }

=======
>>>>>>> Stashed changes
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
<<<<<<< Updated upstream
        if (IsDead)
            return;
=======
        PlayerSounds sounds = GetComponent<PlayerSounds>();
        if (sounds != null) sounds.PlayHurt();

        FlashRed();
>>>>>>> Stashed changes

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
<<<<<<< Updated upstream
=======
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
>>>>>>> Stashed changes

    public void UpdateHealthText()
    {
        healthText.text = "Player HP: " + Mathf.RoundToInt(health) + " / " + Mathf.RoundToInt(PlayerStats.MaxHealth);
    }

    public void UpdateDefenseText()
    {
        defenseText.text = "Player DP: " + Mathf.RoundToInt(defense) + " / " + Mathf.RoundToInt(PlayerStats.MaxDefense);
    }
}