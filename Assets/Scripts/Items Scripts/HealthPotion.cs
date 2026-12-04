
using UnityEngine;

public class HealthPotion : Pickup
{
    protected override void ApplyEffect(GameObject player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();

        health.AddHealth(PlayerStats.MaxHealth);
    }
}
