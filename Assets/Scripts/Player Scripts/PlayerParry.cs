using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerParry : MonoBehaviour
{
    [SerializeField] private Transform parryPoint;
    [SerializeField] private float parryRange = 1f;
    [SerializeField] private float parryCooldown = 0.75f;

    private float parryCooldownTimer = 0f;

    private void Update()
    {
        if (parryCooldownTimer > 0f)
        {
            parryCooldownTimer -= Time.deltaTime;
        }
    }

    public void OnParry(InputValue value)
    {
        // Cannot parry while on cooldown
        if (parryCooldownTimer > 0f)
        {
            return;
        }

        // Start cooldown immediately
        parryCooldownTimer = parryCooldown;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            parryPoint.position,
            parryRange
        );

        bool parrySuccessful = false;

        foreach (Collider2D hit in hits)
        {
            TestProjectile projectile =
                hit.GetComponentInParent<TestProjectile>();

            if (projectile != null)
            {
                projectile.Parry();

                parrySuccessful = true;
            }
        }

        // Successful parry immediately refreshes parry
        if (parrySuccessful)
        {
            parryCooldownTimer = 0f;

            Debug.Log("Parry successful!");
        }
        else
        {
            Debug.Log("Parry missed!");
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (parryPoint == null)
        {
            return;
        }

        Gizmos.DrawWireSphere(
            parryPoint.position,
            parryRange
        );
    }
}