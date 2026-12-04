
using UnityEngine;

public class ArmorShard : Pickup
{
    protected override void ApplyEffect(GameObject player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();

        health.AddDefense(0.25f * PlayerStats.MaxDefense);
    }
}
