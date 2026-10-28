using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private float attackCooldownTimer = 0f;

    [SerializeField] private Transform attackPoint;
    [SerializeField] private GameObject swordHitboxPrefab;
    [SerializeField] private PlayerAnimation playerAnimation; // the Blue Player Art object

    public void OnAttack(InputValue value)
    {
        if (attackCooldownTimer > 0)
        {
            return;
        }

        // Plays the sword swing animation in the direction the player is facing
        if (playerAnimation != null)
        {
            playerAnimation.PlayAttack();
        }

        // Creates sword hitbox at the game object attack point (attached to player)
        GameObject hitbox = Instantiate(swordHitboxPrefab, attackPoint);

        // Aligns the sword hitbox to the player's active rotation and movement
        hitbox.transform.localPosition = Vector3.zero;
        hitbox.transform.localRotation = Quaternion.identity;

        // Destroys the hitbox after the duration stored in PlayerStats
        Destroy(hitbox, PlayerStats.AttackHitboxDuration);

        attackCooldownTimer = 1f / PlayerStats.AttackSpeed;
    }


    private void Update()
    {
        if (attackCooldownTimer > 0)
        {
            attackCooldownTimer -= Time.deltaTime;
        }
    }
}