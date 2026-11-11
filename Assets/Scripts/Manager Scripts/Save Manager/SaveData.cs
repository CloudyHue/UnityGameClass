using System;
using UnityEngine;

[Serializable]
public class SaveData {
    public RunData CurrentRun;
    public CrossRunData CrossRun;

}

[Serializable]
public class RunData {
    public Vector3 PlayerPosition;
    public PlayerStatsSaveData PlayerStats;
}

[Serializable]
public class CrossRunData
{
    public bool CanDash;
    public bool CanChargeAttack;

}


