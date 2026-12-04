
using UnityEngine;

public class HealthVial : Pickup
{
    protected override void ApplyEffect(GameObject player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();

        health.AddHealth(0.25f * PlayerStats.MaxHealth);
    }
}
