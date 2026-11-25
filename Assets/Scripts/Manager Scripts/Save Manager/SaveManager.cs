using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerAttack))]

[RequireComponent(typeof(PlayerDash))]
public class SaveManager : MonoBehaviour
{
    private string saveFilePath;

    void Start()
    {
        saveFilePath = GetSaveFileLocation();
        LoadGame();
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
        if (!File.Exists(saveFilePath))
        {
            Debug.Log("No save file found.");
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
