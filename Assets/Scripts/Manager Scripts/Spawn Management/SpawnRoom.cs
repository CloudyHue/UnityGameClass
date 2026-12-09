
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnRoom : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject SwarmPrefab;
    [SerializeField] private WaveConfig waveConfig;

    public int NumberOfEnemies = 5;
    public SpawnTimingType SpawnTiming = SpawnTimingType.Trickle;
    public float TrickleWait = 2f;

    private Transform spawnArea;

    public Transform SpawnAreaOverride;
    public GameObject TrapDoor;
    public GameObject LavaTrap;
    public event Action<int, float> OnWaveAboutToStart;
    public event Action<int> OnWaveStarted;
    public event Action OnWavesCompleted;

    // This is a static event because it is for ALL spawn rooms, not just the currently active one.
    public static event Action<SpawnRoom> OnRoomEntered;

    public enum SpawnTimingType
    {
        Trickle,
        Ambush,
        Wave
    }

    public void Start()
    {
        if (SpawnAreaOverride == null)
        {
            spawnArea = transform.parent.GetChild(0).transform;
        }
        else
        {
            spawnArea = SpawnAreaOverride;
        }
    }

    public void EnemySpawn(Vector3 pos)
    {
        Instantiate(SwarmPrefab, pos, Quaternion.identity);
    }

    public Vector3 GetNextSpawnPosition()
    {
        BoxCollider2D boxCollider = spawnArea.GetComponent<BoxCollider2D>();
        Bounds bounds = boxCollider.bounds;

        Vector3 position = new Vector3(
            UnityEngine.Random.Range(bounds.min.x, bounds.max.x),
            UnityEngine.Random.Range(bounds.min.y, bounds.max.y),
            spawnArea.position.z
        );

        return position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }
        OnRoomEntered?.Invoke(this);

        float adjustedNum = NumberOfEnemies * DifficultyManager.DifficultyModifier;
        int intNum = (int)adjustedNum;
        float fraction = adjustedNum - intNum;

        if (UnityEngine.Random.value <= fraction)
        {
            intNum += 1;
        }

        switch (SpawnTiming)
        {
            case SpawnTimingType.Trickle:
                StartCoroutine(SpawnEnemies(intNum));
                break;

            case SpawnTimingType.Ambush:
                StartCoroutine(SpawnAmbush(intNum));
                break;

            case SpawnTimingType.Wave:
                if (waveConfig != null)
                {
                    StartCoroutine(SpawnWaves());
                }
                else
                {
                    Debug.LogWarning("SpawnRoom has no WaveConfig assigned!!!", this);
                }
                break;
        }

        if (TrapDoor != null)
        {
            TrapDoor.SetActive(true);
        }

        if (LavaTrap != null)
        {
            LavaTrap.GetComponent<LavaTrap>().StartTrap();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        GetComponent<BoxCollider2D>().enabled = false;
    }

    private IEnumerator SpawnEnemies(int numEnemies)
    {
        for (int i = 0; i < numEnemies; i++)
        {
            yield return new WaitForSeconds(TrickleWait);
            EnemySpawn(GetNextSpawnPosition());
        }
    }

    private IEnumerator SpawnAmbush(int numEnemies)
    {
        for (int i = 0; i < numEnemies; i++)
        {
            EnemySpawn(GetNextSpawnPosition());
        }

        yield break;
    }

    private IEnumerator SpawnWaves()
    {
        for (int i = 0; i < waveConfig.waves.Count; i++)
        {
            SpawnWave wave = waveConfig.waves[i];

            int waveNumber = i + 1;

            OnWaveAboutToStart?.Invoke(waveNumber, wave.DelayBeforeWave);

            yield return new WaitForSeconds(wave.DelayBeforeWave);

            // Remembers the enemies already in the level so only new ones count for this wave
            HashSet<GameObject> enemiesBeforeWave = FindEnemies();

            List<GameObject> spawnedEnemies = new List<GameObject>();

            foreach (EnemyConfig enemy in wave.Enemies)
            {
                for (int j = 0; j < enemy.Amount; j++)
                {
                    GameObject spawnedEnemy = Instantiate(
                        enemy.EnemyPrefab,
                        GetNextSpawnPosition(),
                        Quaternion.identity
                    );

                    spawnedEnemies.Add(spawnedEnemy);
                }
            }

            OnWaveStarted?.Invoke(waveNumber);

            // Waits for all enemies to be dead (gameObject is null) and also for enemies that split off during the wave (like slimes) to be dead
            yield return new WaitUntil(() =>
                AllEnemiesDead(spawnedEnemies) &&
                !HasNewEnemies(enemiesBeforeWave)
            );
        }
        if (TrapDoor != null)
        {
            Destroy(TrapDoor);
        }
        OnWavesCompleted?.Invoke();
    }

    private bool AllEnemiesDead(List<GameObject> enemies)
    {
        bool allDead = true;
        foreach (GameObject enemyObject in enemies)
        {
            if (enemyObject != null)
                allDead = false;
        }
        return allDead;
    }

    private HashSet<GameObject> FindEnemies()
    {
        HashSet<GameObject> enemies = new HashSet<GameObject>();

        foreach (SlimeHealth slime in FindObjectsByType<SlimeHealth>(FindObjectsSortMode.None))
        {
            enemies.Add(slime.gameObject);
        }

        foreach (SwarmHealth swarm in FindObjectsByType<SwarmHealth>(FindObjectsSortMode.None))
        {
            enemies.Add(swarm.gameObject);
        }

        foreach (MiniBossHealth boss in FindObjectsByType<MiniBossHealth>(FindObjectsSortMode.None))
        {
            enemies.Add(boss.gameObject);
        }

        return enemies;
    }

    private bool HasNewEnemies(HashSet<GameObject> enemiesBeforeWave)
    {
        foreach (GameObject enemy in FindEnemies())
        {
            if (!enemiesBeforeWave.Contains(enemy))
            {
                return true;
            }
        }

        return false;
    }
}
