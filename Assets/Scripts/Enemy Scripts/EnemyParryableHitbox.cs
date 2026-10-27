using System.Collections;
using UnityEngine;

public class EnemyParryableHitbox : MonoBehaviour, IParryable
{
    public float ParraybleWindow = 0.3f;
    public GameObject AttackHitBoxPrefab;

    private bool parried = false;

    private void Start()
    {
        StartCoroutine(StartParryWindow());
    }

    private IEnumerator StartParryWindow()
    {
        yield return new WaitForSeconds(ParraybleWindow);
        if (parried)
        {
            yield break;

        }
        if (AttackHitBoxPrefab != null)
        {
            Instantiate(AttackHitBoxPrefab, transform.position, transform.rotation);
        }
        Destroy(gameObject);
    }

    public void Parry()
    {
        if (parried)
        {
            return;
        }

        parried = true;
        Destroy(gameObject);
    }

}