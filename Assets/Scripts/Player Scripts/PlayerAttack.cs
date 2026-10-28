using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private float attackCooldownTimer = 0f;
    private PlayerParry playerParry;

<<<<<<< HEAD
    [SerializeField] private Transform attackPoint;
    [SerializeField] private GameObject swordHitboxPrefab;
    [SerializeField] private PlayerAnimation playerAnimation; // the Blue Player Art object
=======
    [SerializeField] private LayerMask enemyLayer;

    [SerializeField] private LineRenderer attackArcVisual;
    [SerializeField] private int arcResolution = 20;

    [SerializeField] private float damageIncreasePerStack = 0.25f;
    [SerializeField] private float rangeIncreasePerStack = 0.10f;
    [SerializeField] private float angleIncreasePerStack = 5f;

    private void Awake()
    {
        playerParry = GetComponent<PlayerParry>();
    }
>>>>>>> 99b7186587c799ee4992872877c50caa2a39d536

    public void OnAttack(InputValue value)
    {
        if (attackCooldownTimer > 0f)
        {
            return;
        }

<<<<<<< HEAD
        // Plays the sword swing animation in the direction the player is facing
        if (playerAnimation != null)
        {
            playerAnimation.PlayAttack();
        }

        // Creates sword hitbox at the game object attack point (attached to player)
        GameObject hitbox = Instantiate(swordHitboxPrefab, attackPoint);
=======
        int stacks = playerParry.ConsumeParryStacks();
>>>>>>> 99b7186587c799ee4992872877c50caa2a39d536

        float currentDamage =
            PlayerStats.SlashDamage *
            (1f + damageIncreasePerStack * stacks);

        float currentRange =
            PlayerStats.AttackReach *
            (1f + rangeIncreasePerStack * stacks);

        float currentAngle =
            Mathf.Min(
                PlayerStats.AttackDegrees +
                angleIncreasePerStack * stacks,
                360f
            );

        StartCoroutine(
            AttackWindow(
                currentDamage,
                currentRange,
                currentAngle
            )
        );

        attackCooldownTimer = 1f / PlayerStats.AttackSpeed;
    }

    private IEnumerator AttackWindow(
        float currentDamage,
        float currentRange,
        float currentAngle)
    {
        float timer = 0f;

        HashSet<IAttackble> attackedEnemies =
            new HashSet<IAttackble>();

        attackArcVisual.enabled = true;
        DrawAttackArc(currentRange, currentAngle);

        while (timer < PlayerStats.AttackHitboxDuration)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(
                transform.position,
                currentRange,
                enemyLayer
            );

            foreach (Collider2D hit in hits)
            {
                Vector2 directionToTarget =
                    (Vector2)hit.bounds.center -
                    (Vector2)transform.position;

                if (directionToTarget.sqrMagnitude == 0f)
                {
                    continue;
                }

                float angleFromFront = Vector2.Angle(
                    transform.up,
                    directionToTarget
                );

                if (angleFromFront > currentAngle / 2f)
                {
                    continue;
                }

                IAttackble attackable =
                    hit.GetComponentInParent<IAttackble>();

                if (attackable == null)
                {
                    continue;
                }

                if (attackedEnemies.Contains(attackable))
                {
                    continue;
                }

                attackable.Attack(currentDamage);

                attackedEnemies.Add(attackable);
            }

            timer += Time.deltaTime;

            yield return null;
        }

        attackArcVisual.enabled = false;
    }

    private void DrawAttackArc(
        float currentRange,
        float currentAngle)
    {
        int pointCount = arcResolution + 1;

        attackArcVisual.positionCount = pointCount;

        float startAngle = -currentAngle / 2f;
        float angleStep = currentAngle / arcResolution;

        for (int i = 0; i < pointCount; i++)
        {
            float angle =
                startAngle + angleStep * i;

            Vector2 direction =
                Quaternion.Euler(0f, 0f, angle)
                * Vector2.up;

            Vector3 point =
                direction * currentRange;

            attackArcVisual.SetPosition(i, point);
        }
    }

    private void Update()
    {
        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            PlayerStats.AttackReach
        );

        Vector3 leftEdge =
            Quaternion.Euler(
                0f,
                0f,
                PlayerStats.AttackDegrees / 2f
            )
            * transform.up
            * PlayerStats.AttackReach;

        Vector3 rightEdge =
            Quaternion.Euler(
                0f,
                0f,
                -PlayerStats.AttackDegrees / 2f
            )
            * transform.up
            * PlayerStats.AttackReach;

        Gizmos.DrawLine(
            transform.position,
            transform.position + leftEdge
        );

        Gizmos.DrawLine(
            transform.position,
            transform.position + rightEdge
        );
    }
}