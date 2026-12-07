using UnityEngine;

public class BreakableVase : MonoBehaviour, IAttackble
{
    [SerializeField] private AudioClip breakSound;

    [SerializeField] private GameObject dropPrefab;
    [SerializeField, Range(0f, 1f)] private float dropChance = 1f;

    private Animator animator;
    private bool broken = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void Attack(float amount)
    {
        if (broken)
        {
            return;
        }

        broken = true;

        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        if (breakSound != null)
        {
            SoundManager.PlaySFXAt(breakSound, transform.position);
        }

        if (dropPrefab != null && Random.value <= dropChance)
        {
            DropItem();
        }

        // The break animation stays on its last frame so the pieces stay on the floor
        animator.SetTrigger("Break");
    }

    private void DropItem()
    {
        // Drop it just in front of the vase so the broken pieces don't cover it
        Vector3 dropPosition = transform.position + new Vector3(0f, -0.6f, 0f);
        GameObject drop = Instantiate(dropPrefab, dropPosition, Quaternion.identity);

        SpriteRenderer dropRenderer = drop.GetComponentInChildren<SpriteRenderer>();
        SpriteRenderer vaseRenderer = GetComponent<SpriteRenderer>();

        if (dropRenderer != null && vaseRenderer != null)
        {
            dropRenderer.sortingOrder = vaseRenderer.sortingOrder + 1;
        }
    }
}
