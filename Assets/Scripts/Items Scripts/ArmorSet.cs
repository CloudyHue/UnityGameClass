
using UnityEngine;

public class ArmorSet : Pickup
{
    protected override void ApplyEffect(GameObject player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();

        health.AddDefense(PlayerStats.MaxDefense);
    }
}
