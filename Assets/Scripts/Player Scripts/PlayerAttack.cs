using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private PlayerStats playerStats;

    [SerializeField] private Transform attackPoint;
    [SerializeField] private GameObject swordHitboxPrefab;

    public void OnAttack(InputValue value)
    {
        // Creates sword hitbox at the game object attack point (attached to player)
        GameObject hitbox = Instantiate(swordHitboxPrefab, attackPoint);

        // Aligns the sword hitbox to the player's active rotation and movement
        hitbox.transform.localPosition = Vector3.zero;
        hitbox.transform.localRotation = Quaternion.identity;

        // Destroys the hitbox after the duration stored in PlayerStats
        Destroy(hitbox, playerStats.AttackHitboxDuration);
    }

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }
}