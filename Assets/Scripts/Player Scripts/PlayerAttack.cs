using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private PlayerStats playerStats;
    private float attackCooldownTimer = 0f;

    [SerializeField] private Transform attackPoint;
    [SerializeField] private GameObject swordHitboxPrefab;

    public void OnAttack(InputValue value)
    {
        if (attackCooldownTimer > 0)
        {
            return;
        }

        // Creates sword hitbox at the game object attack point (attached to player)
        GameObject hitbox = Instantiate(swordHitboxPrefab, attackPoint);

        // Aligns the sword hitbox to the player's active rotation and movement
        hitbox.transform.localPosition = Vector3.zero;
        hitbox.transform.localRotation = Quaternion.identity;

        // Destroys the hitbox after the duration stored in PlayerStats
        Destroy(hitbox, playerStats.AttackHitboxDuration);

        attackCooldownTimer = 1f / playerStats.AttackSpeed;
    }

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    private void Update()
    {
        if (attackCooldownTimer > 0)
        {
            attackCooldownTimer -= Time.deltaTime;
        }
    }
}