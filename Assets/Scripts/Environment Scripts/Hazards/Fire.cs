
using System;
using System.Collections;
using UnityEngine;

public class Fire : MonoBehaviour
{
    [Header("Fire Settings")]
    [SerializeField] private float baseFireDamage = 5f;
    [SerializeField] private float fireStatusDuration = 4f;

    [Header("Despawn Settings")]
    [SerializeField] private bool doesFireDespawn = false;
    [SerializeField] private float fireDespawnTimer = 10f;

    private PlayerFireStatus playerInside;

    private float ActualFireDamage => baseFireDamage * DifficultyManager.DifficultyModifier;

    private void Start()
    {
        if (doesFireDespawn)
        {
            StartCoroutine(DespawnTimer());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }
        StartCoroutine(FireCheck(collision));
    }

    private IEnumerator FireCheck(Collider2D collision)
    {
        bool shouldStartFire = true;
        PlayerDash playerDash = collision.GetComponent<PlayerDash>();

        if (playerDash.IsDashing())
        {
            yield return new WaitUntil(() => playerDash.IsDashing() == false);

            Collider2D hit = Physics2D.OverlapBox(
                transform.position,
                GetComponent<Collider2D>().bounds.size,
                0f
             );

            if (hit != null && hit.CompareTag("Player"))
            {
                shouldStartFire = true;
            } else
            {
                shouldStartFire = false;
            }

        }

        if (shouldStartFire)
        {
            PlayerFireStatus fireStatus = collision.GetComponent<PlayerFireStatus>();

            if (fireStatus == null)
            {
                yield break;
            }

            playerInside = fireStatus;
            fireStatus.EnterFire(this, ActualFireDamage, fireStatusDuration);
        }

        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        PlayerFireStatus fireStatus = collision.GetComponent<PlayerFireStatus>();

        if (fireStatus == null)
        {
            return;
        }

        fireStatus.ExitFire(this);

        if (playerInside == fireStatus)
        {
            playerInside = null;
        }
    }

    private IEnumerator DespawnTimer()
    {
        yield return new WaitForSeconds(fireDespawnTimer);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (playerInside != null)
        {
            playerInside.ExitFire(this);
            playerInside = null;
        }
    }
}
