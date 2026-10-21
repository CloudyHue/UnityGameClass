using UnityEngine;

public class TurretShooter : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float fireInterval = 2f;

    private float fireTimer;


    private void Update()
    {
        fireTimer -= Time.deltaTime;

        if (fireTimer <= 0f)
        {
            FireProjectile();

            fireTimer = fireInterval;
        }
    }


    private void FireProjectile()
    {
        Vector2 direction =
            (player.position - firePoint.position).normalized;

        GameObject projectileObject =
            Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        TestProjectile projectile =
            projectileObject.GetComponent<TestProjectile>();

        projectile.Initialize(direction);
    }
}