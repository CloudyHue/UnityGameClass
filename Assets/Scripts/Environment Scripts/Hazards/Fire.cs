
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire : MonoBehaviour
{
    public GameObject FireEffectPrefab;
    private static bool IsPlayerOnFire = false;
    public static readonly float FireDamageCoolDown = 1f;
    public float BaseFireDamage = 5f;
    private float actualFireDamage
    {
        get
        {
            return BaseFireDamage * DifficultyManager.DifficultyModifier;
        }

    }
    public float FireStatusDuration = 4f;

    // for the elements we place in the map, they should not despawn. For dynamically created fire elements, they should probably despawn;
    public bool DoesFireDespawn = false;

    public float FireDespawnTimer = 10f;
    private static float remainingFireDuration;
    private GameObject fireEffect;

    private void Start()
    {
        if (DoesFireDespawn)
        {
            StartCoroutine(StartFireDespawnTimer());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        remainingFireDuration = float.MaxValue;
        if (!IsPlayerOnFire)
        {
            TakeFireDamage(collision.gameObject, actualFireDamage);

        }


    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        remainingFireDuration = FireStatusDuration - 1;
    }

    private void TakeFireDamage(GameObject player, float damage)
    {
        StartCoroutine(StartFireStatusTimer(player, damage));
    }

    private IEnumerator StartFireStatusTimer(GameObject player, float damage)
    {
        IsPlayerOnFire = true;
        fireEffect = Instantiate(FireEffectPrefab, player.transform);
        while (remainingFireDuration > 0 && fireEffect != null && gameObject != null)
        {
            remainingFireDuration -= FireDamageCoolDown;
            player.GetComponent<PlayerHealth>().TakeDamage(damage);
            yield return new WaitForSeconds(FireDamageCoolDown);
        }
        IsPlayerOnFire = false;

        if (fireEffect != null)
        {
            Destroy(fireEffect);
        }

        fireEffect = null;
    }

    private IEnumerator StartFireDespawnTimer()
    {
        yield return new WaitForSeconds(FireDespawnTimer);
        IsPlayerOnFire = false;
        remainingFireDuration = FireStatusDuration;
        Destroy(gameObject);
        yield break;
    }

    private void OnDestroy()
    {
        if (fireEffect != null)
        {
            Destroy(fireEffect);
            fireEffect = null;
        }

        IsPlayerOnFire = false;
    }

}
