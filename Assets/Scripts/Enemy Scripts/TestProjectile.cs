using UnityEngine;

public class TestProjectile : MonoBehaviour, IParryable
{
    [SerializeField] private float moveSpeed = 5f;
    public float damage = 10f;
    [SerializeField] private float lifetime = 15f;
    [SerializeField] private float perfectParryDistance = 0.8f;
    private bool IsPlayerProjectile = false;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Initialize(Vector2 direction)
    {
        rb.linearVelocity = direction.normalized * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsPlayerProjectile)
        {
            IAttackble attackable = other.GetComponent<IAttackble>();
            if (attackable != null) {
                attackable.Attack(damage);
                Destroy(gameObject);
            }
        }
        else
        {
            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }
        }
        

        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }

    public ParryResult Parry(Vector2 playerPosition)
    {
        float distanceToPlayer =
            Vector2.Distance(transform.position, playerPosition);

        ParryResult result;

        if (distanceToPlayer <= perfectParryDistance)
        {
            result = ParryResult.Perfect;
            damage *= 2; // When the player perfect parries the projectile and they have the return to sender card, it should do more damage.
            Debug.Log("PERFECT PROJECTILE PARRY!");
        }
        else
        {
            result = ParryResult.Normal;
            Debug.Log("Normal projectile parry");
        }

        bool playerHasParryBackCard = PlayerParry.HasReturnToSender;
        if (playerHasParryBackCard)
        {
            rb.linearVelocity = -rb.linearVelocity;
            IsPlayerProjectile = true;
        }
        else
        {
            Destroy(gameObject);

        }

        return result;
    }
}