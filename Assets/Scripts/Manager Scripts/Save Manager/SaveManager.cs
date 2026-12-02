using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerAttack))]

[RequireComponent(typeof(PlayerDash))]
public class SaveManager : MonoBehaviour
{
    public static bool ShouldLoadSave = true;
    public static bool HasLoadedSave = false;


    private string saveFilePath;

    void Start()
    {
        saveFilePath = GetSaveFileLocation();

        if (ShouldLoadSave)
        {
            LoadGame();
            ShouldLoadSave = false;
        }
    }

    public void SaveGame(bool EndingPlayerRun = false)
    {
        bool canDash = GetComponent<PlayerDash>().IsDashUnlocked();
        bool canChargeAttack = GetComponent<PlayerAttack>().IsChargeAttackUnlocked();

        CrossRunData crossRun = new()
        {
            CanDash = canDash,
            CanChargeAttack = canChargeAttack,
            HasReturnToSender = PlayerParry.HasReturnToSender
        };

        string sceneToSave = SceneManager.GetActiveScene().name;

        if (EndingPlayerRun)
        {
            PlayerStats.ResetStats();
            sceneToSave = MainMenu.StartScene;

        }
        Debug.Log("GAME OVER RESET: HP = " + PlayerStats.CurrentHealth +
          " DEFENSE = " + PlayerStats.CurrentDefense);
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
        Debug.Log("GAME OVER SAVE COMPLETE");

    }

    public void LoadGame()
    {
        HasLoadedSave = false;

        if (!File.Exists(saveFilePath))
        {
            Debug.Log("No save file found.");
            HasLoadedSave = true;
            return;
        }


        SaveData saveData = GetSaveFile();

        RunData currentRun = saveData.CurrentRun;

        PlayerStats.LoadSaveData(currentRun.PlayerStats);

        CrossRunData crossRun = saveData.CrossRun;

        if (crossRun.CanChargeAttack)
            GetComponent<PlayerAttack>().UnlockChargedAttack();

        if (crossRun.CanDash)
            GetComponent<PlayerDash>().UnlockDash();

        PlayerParry.HasReturnToSender = crossRun.HasReturnToSender;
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
}
