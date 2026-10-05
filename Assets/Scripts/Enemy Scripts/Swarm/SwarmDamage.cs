using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwarmDamage : MonoBehaviour
{
    public bool hasCollided; 
    IEnumerator AttackPlayer(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {

                playerHealth.TakeDamage(SwarmStats.Damage);
                yield break;
            }
            yield break;
        }
        
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        Debug.LogWarning("collision stay called");
        StartCoroutine(AttackPlayer(collision));
    }

}
