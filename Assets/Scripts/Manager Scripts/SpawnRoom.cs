using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnRoom : MonoBehaviour
{
    [SerializeField] GameObject SwarmPrefab;

    public int NumberOfEnemies = 5;
    public SpawnTimingType SpawnTiming = SpawnTimingType.Trickle;
    public float TrickleWait = 2f;
    private Transform spawnArea;
    public Transform SpawnAreaOverride;
    public enum SpawnTimingType {
        Trickle,
        Ambush,

    }

    public void Start()
    {
        if (SpawnAreaOverride == null)
        {
            spawnArea = transform.parent.GetChild(0).transform;
        } else
        {
            spawnArea = SpawnAreaOverride;
        }
    }

    public void SwarmSpawn(Vector3 pos)
    {
        GameObject swarm = Instantiate(SwarmPrefab, pos, Quaternion.identity);
        SwarmChase chase = swarm.GetComponent<SwarmChase>();
        chase.target = GameObject.FindGameObjectWithTag("Player").transform;

    }

    public Vector3 GetNextSpawnPosition()
    {
        BoxCollider2D boxCollider = spawnArea.GetComponent<BoxCollider2D>();
        Bounds bounds = boxCollider.bounds;
        Vector3 position = spawnArea.position;

        position = new Vector3(Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y), spawnArea.position.z);
        return position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }
        float adjustedNum = NumberOfEnemies * DifficultyManager.DifficultyModifier;
        int intNum = (int)adjustedNum;
        float fraction = adjustedNum - intNum;


        if (Random.value <= fraction)
        {
            intNum += 1;
        }

        StartCoroutine(SpawnEnemies(intNum));

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        GetComponent<BoxCollider2D>().enabled = false;
    }

    private IEnumerator SpawnEnemies(int numEnemies)
    {
        for (int i = 0; i < numEnemies; i++)
        {
            if (SpawnTiming == SpawnTimingType.Trickle)
            {
                yield return new WaitForSeconds(TrickleWait);
            }
            SwarmSpawn(GetNextSpawnPosition());

        }
        yield break;
    }

}
