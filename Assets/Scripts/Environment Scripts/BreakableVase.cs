using System.Collections;
using UnityEngine;

// A vase/pot the player can smash with the sword.
// Put this on an object on the Enemy layer (so the sword finds it) with a trigger collider.
// A child object with a solid collider blocks the player until the vase breaks.
public class BreakableVase : MonoBehaviour, IAttackble
{
    [Tooltip("Frames played when the vase breaks. The last frame stays on the floor.")]
    public Sprite[] breakFrames;
    public float frameTime = 0.07f;
    public AudioClip breakSound;

    [Tooltip("Item that pops out when the vase breaks (e.g. Health Potion).")]
    public GameObject dropPrefab;
    [Range(0f, 1f)] public float dropChance = 1f;

    private bool broken;

    public void Attack(float amount)
    {
        if (broken) return;
        broken = true;

        // Stop blocking and stop being hittable
        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        if (breakSound != null)
        {
            AudioSource.PlayClipAtPoint(breakSound, transform.position);
        }

        if (dropPrefab != null && Random.value <= dropChance)
        {
            // Drop it just in front of the vase so the broken pieces don't hide it
            GameObject drop = Instantiate(dropPrefab, transform.position + new Vector3(0f, -0.6f, 0f), Quaternion.identity);
            SpriteRenderer dropRenderer = drop.GetComponentInChildren<SpriteRenderer>();
            SpriteRenderer vaseRenderer = GetComponent<SpriteRenderer>();
            if (dropRenderer != null && vaseRenderer != null)
            {
                dropRenderer.sortingOrder = vaseRenderer.sortingOrder + 1;
            }
        }

        StartCoroutine(PlayBreak());
    }

    private IEnumerator PlayBreak()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null || breakFrames == null) yield break;

        foreach (Sprite frame in breakFrames)
        {
            sr.sprite = frame;
            yield return new WaitForSeconds(frameTime);
        }
    }
}
