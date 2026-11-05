using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpawnWave
{
    public List<EnemyConfig> Enemies = new List<EnemyConfig>();
    public float DelayBeforeWave = 2f;
}

[System.Serializable]
public class EnemyConfig
{
    public GameObject EnemyPrefab;
    public int Amount = 1;
}