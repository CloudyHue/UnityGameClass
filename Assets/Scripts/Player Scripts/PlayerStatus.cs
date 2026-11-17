
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFireStatus : MonoBehaviour
{
    [Header("Fire Effect")]
    [SerializeField] private GameObject fireEffectPrefab;

    [Header("Damage Settings")]
    [SerializeField] private float damageCooldown = 1f;

    private readonly HashSet<Fire> activeFires = new HashSet<Fire>();

    private bool isBurning;
    private float remainingFireDuration;
    private float currentFireDamage;

    private GameObject fireEffect;
    private Coroutine fireCoroutine;

    public bool IsBurning => isBurning;

    public void EnterFire(Fire fire, float damage, float duration)
    {
        if (fire == null)
        {
            return;
        }

        activeFires.Add(fire);
        remainingFireDuration = duration;
        currentFireDamage = Mathf.Max(currentFireDamage, damage);

        if (!isBurning)
        {
            fireCoroutine = StartCoroutine(FireStatusRoutine());
        }
    }

    public void ExitFire(Fire fire)
    {
        if (fire == null)
        {
            return;
        }

        activeFires.Remove(fire);
    }

    private IEnumerator FireStatusRoutine()
    {
        isBurning = true;

        if (fireEffectPrefab != null)
        {
            fireEffect = Instantiate(fireEffectPrefab, transform);
        }

        while (activeFires.Count > 0 || remainingFireDuration > 0f)
        {
            PlayerHealth health = GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(currentFireDamage);
            }

            yield return new WaitForSeconds(damageCooldown);

            if (activeFires.Count == 0)
            {
                remainingFireDuration -= damageCooldown;
            }
        }

        ClearFireStatus();
    }

    private void ClearFireStatus()
    {
        isBurning = false;

        if (fireEffect != null)
        {
            Destroy(fireEffect);
            fireEffect = null;
        }

        fireCoroutine = null;
        currentFireDamage = 0f;
        remainingFireDuration = 0f;
    }

    private void OnDisable()
    {
        if (fireCoroutine != null)
        {
            StopCoroutine(fireCoroutine);
            fireCoroutine = null;
        }

        activeFires.Clear();
        ClearFireStatus();
    }
}
