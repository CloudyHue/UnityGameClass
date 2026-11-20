using NUnit.Framework;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class SkeletonMage : MonoBehaviour
{
    public Transform target;
    public bool canAttack = true;
    private NavMeshAgent agent;
    [SerializeField] private GameObject projectilePrefab;
    private float coolDown;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = SkeletonMageStats.MoveSpeed;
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

        if (distance <= 10f)
        {
            FireProjectile();
            canAttack = false;
            coolDown = (0.7f) + (0.6f * distance);
            StartCoroutine(AttackCoolDown());
        }

    }
    private IEnumerator AttackCoolDown()
    {
        yield return new WaitForSeconds(coolDown);
        canAttack = true;
    }

    private void FireProjectile()
    {
        // Play the casting animation
        EnemyAnimation enemyAnimation = GetComponent<EnemyAnimation>();
        if (enemyAnimation != null) enemyAnimation.PlayAttack();

        Vector2 direction = (target.position - gameObject.transform.position).normalized;

        GameObject projectileObject = Instantiate(projectilePrefab, gameObject.transform.position, Quaternion.identity);

        TestProjectile projectile = projectileObject.GetComponent<TestProjectile>();

        projectile.Initialize(direction);
        projectile.damage = SkeletonMageStats.Damage;
    }
}