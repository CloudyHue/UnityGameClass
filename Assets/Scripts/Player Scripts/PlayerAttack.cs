using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private float attackCooldownTimer = 0f;
    private PlayerParry playerParry;

    [SerializeField] private LayerMask enemyLayer;

    [SerializeField] private LineRenderer attackArcVisual;
    [SerializeField] private int arcResolution = 20;
    [SerializeField] private PlayerAnimation playerAnimation;

    [SerializeField] private float damageIncreasePerStack = 0.25f;
    [SerializeField] private float rangeIncreasePerStack = 0.10f;
    [SerializeField] private float angleIncreasePerStack = 5f;
    [SerializeField] private float maxChargeTime = 1f;
    [SerializeField] private float maxChargeDamageMultiplier = 3f;
    [SerializeField] private float chargeMoveSpeedMultiplier = 0.5f;
    [SerializeField] private float chargedAttackRadius = 1.75f;
    [SerializeField] private LineRenderer chargedAttackVisual;
    [SerializeField] private int chargedCircleResolution = 40;
    [SerializeField] private float minimumChargeTime = 0.2f;
    [SerializeField] private SpriteRenderer chargedAttackFill;

    private PlayerMovement playerMovement;
    private PlayerSounds playerSounds;

    public bool IsChargeAttackUnlocked()
    {
        return chargedAttackUnlocked;
    }
    private bool chargedAttackUnlocked = false;
    private bool isCharging = false;
    private float chargeTimer = 0f;

    public bool IsCharging => isCharging;
    private void Awake()
    {
        playerParry = GetComponent<PlayerParry>();
        playerMovement = GetComponent<PlayerMovement>();
        playerSounds = GetComponent<PlayerSounds>();
    }
    public void UnlockChargedAttack()
    {
        chargedAttackUnlocked = true;
    }
    public void OnAttack(InputValue value)
    {
        if (!chargedAttackUnlocked)
        {
            if (value.isPressed)
            {
                TryNormalAttack();
            }

            return;
        }

        if (value.isPressed)
        {
            if (attackCooldownTimer > 0f || isCharging)
            {
                return;
            }

            BeginCharging();
        }
        else if (isCharging)
        {
            ReleaseCharge();
        }
    }

    private void TryNormalAttack()
    {
        if (attackCooldownTimer > 0f)
        {
            return;
        }

        PerformNormalAttack();
        attackCooldownTimer = 1f / PlayerStats.AttackSpeed;
    }

    private void PerformNormalAttack()
    {

        // Plays the sword swing animation in the direction the player is facing
        if (playerAnimation != null)
        {
            playerAnimation.PlayAttack();
        }

        if (playerSounds != null)
        {
            playerSounds.PlaySwing();
        }

        int stacks = playerParry.ConsumeParryStacks();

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
    }

    private void BeginCharging()
    {
        isCharging = true;
        chargeTimer = 0f;

        if (chargedAttackFill != null)
        {
            chargedAttackFill.transform.localScale = Vector3.zero;
            chargedAttackFill.enabled = true;
        }

        playerMovement.MoveSpeedMultiplier =
            chargeMoveSpeedMultiplier;

        chargedAttackVisual.enabled = true;
        DrawChargedAttackCircle();

        attackCooldownTimer =
            1f / PlayerStats.AttackSpeed;
    }

    private void ReleaseCharge()
    {
        float chargePercent =
            Mathf.Clamp01(chargeTimer / maxChargeTime);

        isCharging = false;
        playerMovement.MoveSpeedMultiplier = 1f;

        if (chargedAttackVisual != null)
        {
            chargedAttackVisual.enabled = false;
           
        }
        if (chargedAttackFill)
        {
            chargedAttackFill.enabled = false;
        }

        if (chargeTimer < minimumChargeTime)
        {
            PerformNormalAttack();
        }
        else
        {
            PerformChargedAttack(chargePercent);
        }

        chargeTimer = 0f;
    }

    private void PerformChargedAttack(float chargePercent)
    {

        if (playerAnimation != null)
        {
            playerAnimation.PlayAttack();
        }

        if (playerSounds != null)
        {
            playerSounds.PlayChargedAttack();
        }


        int stacks = playerParry.ConsumeParryStacks();

        float stackMultiplier =
            1f + damageIncreasePerStack * stacks;

        float chargeMultiplier =
            Mathf.Lerp(
                1f,
                maxChargeDamageMultiplier,
                chargePercent
            );

        float currentDamage =
            PlayerStats.SlashDamage *
            stackMultiplier *
            chargeMultiplier;

        StartCoroutine(
            AttackWindow(
                currentDamage,
                chargedAttackRadius,
                360f
            )
        );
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

                // Play the hit sound once per swing, on the first enemy hit
                if (attackedEnemies.Count == 0 && playerSounds != null)
                {
                    playerSounds.PlayHitEnemy();
                }

                attackedEnemies.Add(attackable);
            }

            timer += Time.deltaTime;

            yield return null;
        }

        attackArcVisual.enabled = false;
    }

    private void DrawAttackArc(float currentRange, float currentAngle)
    {
        bool fullCircle = currentAngle >= 359.9f;

        attackArcVisual.loop = fullCircle;

        if (fullCircle)
        {
            attackArcVisual.positionCount = arcResolution;

            float angleStep = 360f / arcResolution;

            for (int i = 0; i < arcResolution; i++)
            {
                float angle = angleStep * i;

                Vector2 direction =
                    Quaternion.Euler(0f, 0f, angle) * Vector2.up;

                attackArcVisual.SetPosition(
                    i,
                    direction * currentRange
                );
            }
        }
        else
        {
            int pointCount = arcResolution + 1;
            attackArcVisual.positionCount = pointCount;

            float startAngle = -currentAngle / 2f;
            float angleStep = currentAngle / arcResolution;

            for (int i = 0; i < pointCount; i++)
            {
                float angle = startAngle + angleStep * i;

                Vector2 direction =
                    Quaternion.Euler(0f, 0f, angle) * Vector2.up;

                attackArcVisual.SetPosition(
                    i,
                    direction * currentRange
                );
            }
        }
    }

    private void DrawChargedAttackCircle()
    {
        int pointCount = chargedCircleResolution + 1;
        chargedAttackVisual.positionCount = pointCount;

        float angleStep = 360f / chargedCircleResolution;

        for (int i = 0; i < pointCount; i++)
        {
            float angle = angleStep * i;

            Vector2 direction =
                Quaternion.Euler(0f, 0f, angle) * Vector2.up;

            Vector3 point =
                direction * chargedAttackRadius;

            chargedAttackVisual.SetPosition(i, point);
        }
    }

    private void Update()
    {
        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
        }

        if (isCharging)
        {
            chargeTimer += Time.deltaTime;

            float progress = Mathf.Clamp01(chargeTimer / maxChargeTime);
            float diameter = chargedAttackRadius * 2f * progress;

            if (chargedAttackFill != null)
            {
                chargedAttackFill.transform.localScale =
                Vector3.one * diameter;
            }
            

            if (chargeTimer >= maxChargeTime)
            {
                chargeTimer = maxChargeTime;
                ReleaseCharge();
            }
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