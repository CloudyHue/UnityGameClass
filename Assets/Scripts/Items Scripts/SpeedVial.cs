using System.Collections;
using UnityEngine;

public class SpeedVial : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        StartCoroutine(SpeedBoost(collision.gameObject));

        Destroy(gameObject);
    }


    private IEnumerator SpeedBoost(GameObject player)
    {
        PlayerMovement pm = player.GetComponent<PlayerMovement>();
        pm.ActiveMoveSpeed = PlayerStats.MoveSpeed * 1.40f;
        yield return new WaitForSeconds(30f);
        pm.ActiveMoveSpeed = PlayerStats.MoveSpeed;

    }
}
