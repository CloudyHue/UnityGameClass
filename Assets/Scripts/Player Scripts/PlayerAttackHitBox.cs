using UnityEngine;

public class PlayerAttackHitBox : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        SwarmHealth health = collision.GetComponent<SwarmHealth>();
        if(health != null)
        {
            health.Attack(PlayerStats.SlashDamage);
        }
    }
}
