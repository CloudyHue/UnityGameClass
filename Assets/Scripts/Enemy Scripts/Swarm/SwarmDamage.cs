using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class SwarmDamage : MonoBehaviour
{
    private SwarmHealth health;

    private NavMeshAgent agent;
    private Coroutine attackCoroutine;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<SwarmHealth>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;


        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }
        

        if (attackCoroutine == null)
        {
            attackCoroutine = StartCoroutine(AttackPlayer(collision.gameObject));
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player") || health.IsDead)
        {
            return;
        }
        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.isStopped = false;
        }
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
    }

    private IEnumerator AttackPlayer(GameObject player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();

        if (health == null)
            yield break;

        EnemyAnimation enemyAnimation = GetComponent<EnemyAnimation>();

        // Stop hitting the player once this enemy has died
        while (!this.health.IsDead)
        {
            if (enemyAnimation != null) enemyAnimation.PlayAttack();
            health.TakeDamage(SwarmStats.Damage);
            yield return new WaitForSeconds(1f);
        }
    }
}