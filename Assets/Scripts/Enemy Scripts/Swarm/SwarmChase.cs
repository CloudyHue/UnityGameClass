using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;

public class SwarmChase : MonoBehaviour{
    public Transform target;

    private NavMeshAgent agent;
    private SwarmHealth health;

    private bool touchingPlayer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<SwarmHealth>();
    }

    private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        agent.speed = SwarmStats.MoveSpeed;
        agent.acceleration = 100f;
    }

    private void Update()
    {
        if (target == null || touchingPlayer)
            return;

        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh)
        {
            return;
        }

        agent.SetDestination(target.position);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        touchingPlayer = true;
        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;

            agent.velocity = Vector3.zero;
        }

    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player") || health.IsDead)
        {
            return;
        }

        touchingPlayer = false;
        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.isStopped = false;
        }
    }
}