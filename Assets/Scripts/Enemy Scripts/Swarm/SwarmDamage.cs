using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SwarmDamage : MonoBehaviour
{
    public bool isColliding = false; 
    IEnumerator AttackPlayer(Collision2D collision)
    {
        while (isColliding)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();

                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(SwarmStats.Damage);
                    yield return new WaitForSeconds(1f);

                }
            }
        }
        yield break;
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        GetComponent<NavMeshAgent>().isStopped = true;
        isColliding = true;
        StartCoroutine(AttackPlayer(collision));
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        isColliding = false;
        GetComponent<NavMeshAgent>().isStopped = false;
    }

}
