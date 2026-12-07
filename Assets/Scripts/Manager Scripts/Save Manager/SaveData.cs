using System;

[Serializable]
public class SaveData {
    public RunData CurrentRun;
    public CrossRunData CrossRun;

}

[Serializable]
public class RunData {
    public PlayerStatsSaveData PlayerStats;
    public string CurrentScene;
}

[Serializable]
public class CrossRunData
{
    public bool CanDash;
    public bool CanChargeAttack;
    public bool HasReturnToSender;

    public int HighestFloorCompleted;
    public int UnspentPermanentCards;

}


