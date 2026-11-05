using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "SpawnWaveConfig", menuName = "Spawn Wave Configuration")]
public class WaveConfig : ScriptableObject
{
    public List<SpawnWave> waves = new List<SpawnWave>();
}