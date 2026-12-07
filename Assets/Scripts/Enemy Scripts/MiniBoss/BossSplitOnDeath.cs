using UnityEngine;

public class BossSplitOnDeath : MonoBehaviour
{
    [SerializeField] private GameObject slimePrefab;
    [SerializeField] private int pieces = 3;
    [SerializeField] private SlimeHealth.SlimeSize pieceSize = SlimeHealth.SlimeSize.Medium;
    [SerializeField] private float spread = 1.2f;

    private MiniBossHealth bossHealth;

    void Awake()
    {
        bossHealth = GetComponent<MiniBossHealth>();
    }

    void OnDestroy()
    {
        // Only split when the boss was killed, not when the scene is closing
        if (slimePrefab == null || bossHealth == null || !bossHealth.IsDead)
        {
            return;
        }

        if (!gameObject.scene.isLoaded)
        {
            return;
        }

        for (int i = 0; i < pieces; i++)
        {
            float angle = i * Mathf.PI * 2f / pieces;
            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * spread;

            GameObject piece = Instantiate(slimePrefab, transform.position + offset, Quaternion.identity);

            SlimeHealth slime = piece.GetComponent<SlimeHealth>();
            if (slime != null)
            {
                slime.Size = pieceSize;
            }
        }
    }
}
