using System.Collections;
using UnityEngine;

public class SpeedVial : Pickup
{
    protected override void ApplyEffect(GameObject player)
    {

        StartCoroutine(SpeedBoost(player));
    }

    private IEnumerator SpeedBoost(GameObject player)
    {
        PlayerMovement pm = player.GetComponent<PlayerMovement>();
        pm.ActiveMoveSpeed = PlayerStats.MoveSpeed * 1.40f;
        yield return new WaitForSeconds(30f);
        pm.ActiveMoveSpeed = PlayerStats.MoveSpeed;

    }
}