using System;
using UnityEngine;

public class PlayerXP : MonoBehaviour
{
    public static event Action XPChanged;
    public static event Action<float> GivePlayerXP;
    public static event Action LevelChanged;
    public static PlayerXP Instance;

    [SerializeField] private CardManager cardManager;
    private bool waitingForCardSelection = false;
    private float pendingXP = 0f;   

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        GivePlayerXP += AddXP;
        CardManager.CardSelectionCompleted += ContinueLeveling;
    }

    private void OnDisable()
    {
        GivePlayerXP -= AddXP;
        CardManager.CardSelectionCompleted -= ContinueLeveling;
    }

    public static void AwardXP(float amount)
    {
        GivePlayerXP?.Invoke(amount);
    }

    private void AddXP(float amount)
    {
        pendingXP += amount;
        ProcessXP();
    }

    private void ProcessXP()
    {
        if (waitingForCardSelection)
        {
            return;
        }
           

        while (pendingXP + PlayerStats.Xp >= PlayerStats.MaxXp - 0.001f)
        {
            float requiredXP = PlayerStats.MaxXp - PlayerStats.Xp;

            pendingXP -= requiredXP;
            PlayerStats.Xp = 0;

            LevelUp();

            waitingForCardSelection = true;
            return;
        }

        PlayerStats.Xp += pendingXP;
        pendingXP = 0;

        XPChanged?.Invoke();
    }

    private void ContinueLeveling()
    {
        waitingForCardSelection = false;
        ProcessXP();
    }

    private void LevelUp()
    {
        PlayerStats.MaxXp *= 1.2f;
        PlayerStats.Level += 1;

        cardManager.SpawnTestCards();

        LevelChanged?.Invoke();
    }
}