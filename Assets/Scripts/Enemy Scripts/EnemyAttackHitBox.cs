using System.Collections;
using UnityEngine;

public class EnemyAttackHitbox : MonoBehaviour
{
    public float AttackDuration = 0.1f;
    private bool hasHit = false;


    private void Start()
    {
        StartCoroutine(Attack());
    }

    private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        if (hasHit) 
        {
            return;
        }
        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            hasHit = true;
            playerHealth.TakeDamage(SkeletonStats.Damage);
            Destroy(gameObject);
        }
    }

    private IEnumerator Attack()
    {
        yield return new WaitForSeconds(AttackDuration);
        Destroy(gameObject);
    }
}