using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerParry : MonoBehaviour
{
    [SerializeField] private float parryRange = 1.5f;
    public static bool HasReturnToSender = false;

    [SerializeField, Range(1f, 360f)]
    private float parryAngle = 180f;
    private int normalParryStacks = 1;
    private int perfectParryStacks = 3;

    private int parryStacks = 0;

    // static = one shared number that any script can read (the tutorial reads it)
    public static int SuccessfulParries = 0; // used by the tutorial to know the player parried
    [SerializeField] private float parryCooldown = 0.75f;
    [SerializeField] private LineRenderer parryArcVisual;
    [SerializeField] private int arcResolution = 25;
    [SerializeField] private float parryVisualDuration = 0.15f;
    [SerializeField] private GameObject normalParryTwinklePrefab;
    [SerializeField] private GameObject perfectParryTwinklePrefab;
    [SerializeField] private AudioClip normalParrySound;
    [SerializeField] private AudioClip perfectParrySound;
    [SerializeField] private float perfectParrySoundOffset = 0.03f;

    private float parryCooldownTimer = 0f;

    private PlayerAttack playerAttack;
    private PlayerHealth playerHealth;

    private void Update()
    {
        if (parryCooldownTimer > 0f)
        {
            parryCooldownTimer -= Time.deltaTime;
        }
    }

    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();
        playerHealth = GetComponent<PlayerHealth>();
    }
    public void OnParry(InputValue value)
    {
        if (playerAttack.IsCharging)
        {
            return;
        }

        if (parryCooldownTimer > 0f)
        {
            return;
        }

        StartCoroutine(ShowParryVisual());

        parryCooldownTimer = parryCooldown;

        // find all parriables
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            parryRange
        );

        ParryResult bestResult = ParryResult.None;

        HashSet<IParryable> parriedObjects = new HashSet<IParryable>();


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

            if (angleFromFront > parryAngle / 2f)
            {
                continue;
            }


            IParryable parryable = hit.GetComponentInParent<IParryable>();

            if (parryable == null) continue;
            if (parriedObjects.Contains(parryable)) continue;

            parriedObjects.Add(parryable);

            Vector2 contactPoint = hit.ClosestPoint(transform.position);

            ParryResult result = parryable.Parry(transform.position);

            // Only spawn a twinkle if one is assigned. An empty slot here used to throw an error
            // and cancel the rest of the parry (no stacks, no sound, tutorial never counted it)
            GameObject twinkle = null;
            if (result == ParryResult.Perfect)
            {
                twinkle = perfectParryTwinklePrefab;
            }
            else if (result == ParryResult.Normal)
            {
                twinkle = normalParryTwinklePrefab;
            }

            if (twinkle != null)
            {
                Instantiate(twinkle, contactPoint, Quaternion.identity);
            }

            if (result == ParryResult.Perfect)
            {
                bestResult = ParryResult.Perfect;
            }
            else if (result == ParryResult.Normal && bestResult == ParryResult.None)
            {
                bestResult = ParryResult.Normal;
            }
        }

        if (bestResult != ParryResult.None && PlayerStats.ArmorOnParry > 0f)
        {
            playerHealth.AddDefense(PlayerStats.ArmorOnParry);
        }

        if (bestResult == ParryResult.Perfect)
        {
            parryStacks += perfectParryStacks;
            parryCooldownTimer = 0f;
            SuccessfulParries++;

            SoundManager.PlaySFX(perfectParrySound, 1f, 0f, perfectParrySoundOffset);

            Debug.Log("Perfect Parry | Stacks: " + parryStacks);
        }
        else if (bestResult == ParryResult.Normal)
        {
            parryStacks += normalParryStacks;
            parryCooldownTimer = 0f;
            SuccessfulParries++;

            SoundManager.PlaySFX(normalParrySound);

            Debug.Log("Normal Parry | Stacks: " + parryStacks);
        }
        else
        {
            Debug.Log("Parry missed!");
        }
    }

    public int ConsumeParryStacks()
    {
        int stacks = parryStacks;
        parryStacks = 0;

        return stacks;
    }
    private void DrawParryArc()
    {
        int pointCount = arcResolution + 1;

        parryArcVisual.positionCount = pointCount;

        float startAngle = -parryAngle / 2f;
        float angleStep = parryAngle / arcResolution;

        for (int i = 0; i < pointCount; i++)
        {
            float currentAngle =
                startAngle + (angleStep * i);

            Vector2 direction =
                Quaternion.Euler(0f, 0f, currentAngle)
                * Vector2.up;

            Vector3 point =
                direction * parryRange;

            parryArcVisual.SetPosition(i, point);
        }
    }

    private IEnumerator ShowParryVisual()
    {
        if (parryArcVisual == null)
        {
            yield break;
        }

        parryArcVisual.enabled = true;

        DrawParryArc();

        yield return new WaitForSeconds(parryVisualDuration);

        parryArcVisual.enabled = false;
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            parryRange
        );

        // Show the edges of the parry arc
        Vector3 leftEdge =
            Quaternion.Euler(0f, 0f, parryAngle / 2f) *
            transform.up *
            parryRange;

        Vector3 rightEdge =
            Quaternion.Euler(0f, 0f, -parryAngle / 2f) *
            transform.up *
            parryRange;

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