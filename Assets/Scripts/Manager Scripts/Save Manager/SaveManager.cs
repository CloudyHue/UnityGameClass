using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerAttack))]

[RequireComponent(typeof(PlayerDash))]
public class SaveManager : MonoBehaviour
{
    public static bool ShouldLoadSave = true;
    public static bool HasLoadedSave = false;

    public static int HighestFloorCompleted { get; private set; }
    public static int UnspentPermanentCards { get; private set; }

    private const int floorsPerPermanentCard = 1;

    private string saveFilePath;

    void Start()
    {
        saveFilePath = GetSaveFileLocation();

        if (ShouldLoadSave)
        {
            LoadGame();
            ShouldLoadSave = false;
        }

        SaveData saveData = GetSaveFile();

        if (saveData == null)
        {
            HighestFloorCompleted = 0;
            UnspentPermanentCards = 0;
            return;
        }

        CrossRunData crossRun = saveData.CrossRun;

        HighestFloorCompleted = crossRun.HighestFloorCompleted;
        UnspentPermanentCards = crossRun.UnspentPermanentCards;

        if (crossRun.CanChargeAttack)
            GetComponent<PlayerAttack>().UnlockChargedAttack();

        if (crossRun.CanDash)
            GetComponent<PlayerDash>().UnlockDash();

        PlayerParry.HasReturnToSender = crossRun.HasReturnToSender;
    }

    public void SaveGame(bool EndingPlayerRun = false)
    {
        SaveGame(EndingPlayerRun, null);
    }

    public void SaveGame(bool EndingPlayerRun, string nextScene)
    {
        bool canDash = GetComponent<PlayerDash>().IsDashUnlocked();
        bool canChargeAttack = GetComponent<PlayerAttack>().IsChargeAttackUnlocked();

        CrossRunData crossRun = new()
        {
            CanDash = canDash,
            CanChargeAttack = canChargeAttack,
            HasReturnToSender = PlayerParry.HasReturnToSender,
            HighestFloorCompleted = HighestFloorCompleted,
            UnspentPermanentCards = UnspentPermanentCards
        };

        string sceneToSave = nextScene ?? SceneManager.GetActiveScene().name;

        if (EndingPlayerRun)
        {
            PlayerStats.ResetStats();
            sceneToSave = MainMenu.StartScene;

        }

        RunData runData = new()
        {
            PlayerStats = PlayerStats.GetSaveData(),
            CurrentScene = sceneToSave
        };

        SaveData saveData = new()
        {
            CrossRun = crossRun,
            CurrentRun = runData
        };

        File.WriteAllText(saveFilePath, JsonUtility.ToJson(saveData));

    }

    public void LoadGame()
    {
        HasLoadedSave = false;

        if (!File.Exists(saveFilePath))
        {
            HasLoadedSave = true;
            return;
        }


        SaveData saveData = GetSaveFile();

        RunData currentRun = saveData.CurrentRun;

        PlayerStats.LoadSaveData(currentRun.PlayerStats);

        HasLoadedSave = true;

    }
    public static string GetSaveFileLocation()
    {
        return Path.Combine(Application.persistentDataPath, "saveFile.json");
    }

    public static SaveData GetSaveFile()
    {
        string location = GetSaveFileLocation();
        if (string.IsNullOrEmpty(location) || !File.Exists(location))
        {
            return null;
        }
        return JsonUtility.FromJson<SaveData>(File.ReadAllText(location));
    }

    public void RecordFloorCompleted(int floorNumber)
    {
        Debug.Log("Recording completed floor: " + floorNumber);
        Debug.Log("Previous highest floor: " + HighestFloorCompleted);
        Debug.Log("Reward interval: " + floorsPerPermanentCard);

        if (floorNumber <= HighestFloorCompleted)
            return;

        int interval = Mathf.Max(1, floorsPerPermanentCard);

        int previousMilestones = HighestFloorCompleted / interval;
        int newMilestones = floorNumber / interval;

        HighestFloorCompleted = floorNumber;

        int earnedCards = newMilestones - previousMilestones;

        UnspentPermanentCards += earnedCards;

        if (earnedCards > 0)
        {
            Debug.Log("Permanent cards earned: " + earnedCards);
            Debug.Log("Available permanent cards: " + UnspentPermanentCards);
        }
    }
}
