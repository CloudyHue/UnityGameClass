using System.Collections;
using UnityEngine;

public class EnemyParryableHitbox : MonoBehaviour, IParryable
{
    public float ParryableWindow = 0.3f;
    public float PerfectParryWindow = 0.07f;
    public GameObject AttackHitBoxPrefab;

    private bool parried = false;
    private float parryWindowStartTime;

    private void Start()
    {
        parryWindowStartTime = Time.time;
        StartCoroutine(StartParryWindow());

        // Make the enemy glow while this attack can be parried
        EnemyFeedback feedback = GetComponentInParent<EnemyFeedback>();
        if (feedback != null)
        {
            feedback.StartWindUp(ParryableWindow, PerfectParryWindow);
        }
    }

    private IEnumerator StartParryWindow()
    {
        yield return new WaitForSeconds(ParryableWindow);
        if (parried)
        {
            yield break;

        }
        if (AttackHitBoxPrefab != null)
        {
            Instantiate(AttackHitBoxPrefab, transform.position, transform.rotation);
        }
        Destroy(gameObject);
    }

    public ParryResult Parry(Vector2 playerPosition)
    {
        if (parried)
        {
            return ParryResult.None;
        }

        parried = true;

        float elapsedTime = Time.time - parryWindowStartTime;
        float remainingTime = ParryableWindow - elapsedTime;

        ParryResult result = ParryResult.Normal;

        if (remainingTime <= PerfectParryWindow)
        {
            result = ParryResult.Perfect;
        }

        // Stagger the enemy that was parried
        EnemyFeedback feedback = GetComponentInParent<EnemyFeedback>();
        if (feedback != null)
        {
            feedback.PlayParried(playerPosition, result == ParryResult.Perfect);
        }

        Destroy(gameObject);

        return result;
    }

}