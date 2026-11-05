using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class SkeletonChase : MonoBehaviour
{
    public Transform target;
    public GameObject ParryableAttackPrefab;
    public bool canAttack = true;
    private NavMeshAgent agent;
    public bool IsFastSkeletonVariant = false;
    public bool IsMiniBoss;


    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = SkeletonStats.MoveSpeed;
        if (IsFastSkeletonVariant)
        {
            agent.speed *= 2.3f;
        }
        agent.acceleration = 100f;
    }

    private void Update()
    {
        if (target == null)
            return;

        agent.SetDestination(target.position);

        if (!canAttack)
        {
            return;
        }

        float distance = Vector2.Distance(gameObject.transform.position, target.position);

        if (distance <= 2f)
        {
            GameObject hitbox = Instantiate(ParryableAttackPrefab, gameObject.transform);

            hitbox.transform.localPosition = Vector3.zero;
            hitbox.transform.localRotation = Quaternion.identity;
            canAttack = false;
            StartCoroutine(AttackCoolDown());
        }

    }
    private IEnumerator AttackCoolDown()
    {
        yield return new WaitForSeconds(1f);
        canAttack = true;
    }
}