using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Common Stats")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackSpeed = 2f;
    [SerializeField] private float moveSpeed = 5f;

    [Header("Rare Stats")]
    [SerializeField] private float attackHitboxDuration = 0.15f;

    public float MoveSpeed => moveSpeed;
    public float AttackSpeed => attackSpeed;
    public float AttackHitboxDuration => attackHitboxDuration;
}
