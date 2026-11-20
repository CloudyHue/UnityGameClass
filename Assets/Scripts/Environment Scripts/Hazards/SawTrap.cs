using UnityEngine;

// Hurts the player while they touch the saw.
// The sliding and spinning are done by an animation (Saw Slide), not code.
public class SawTrap : MonoBehaviour
{
    [SerializeField] private float firstHitDamage = 5f;
    [SerializeField] private float repeatHitDamage = 10f;
    [SerializeField] private float hitCooldown = 0.75f;
    [SerializeField] private float resetAfter = 3f;

    private float lastHitTime = -999f;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || Time.time - lastHitTime < hitCooldown)
        {
            return;
        }

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            return;
        }

        bool isRepeatHit = Time.time - lastHitTime < resetAfter;
        playerHealth.TakeDamage(isRepeatHit ? repeatHitDamage : firstHitDamage);
        lastHitTime = Time.time;
    }
}
