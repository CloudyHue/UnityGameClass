using System.IO;
using UnityEngine;

[RequireComponent(typeof(PlayerAttack))]

[RequireComponent(typeof(PlayerDash))]
public class SaveManager : MonoBehaviour
{
    private string saveFilePath;

<<<<<<< Updated upstream
=======
    // Turn this off in scenes where the player should always start at the scene's spawn point
    // (like the dungeon floors), so loading a save doesn't teleport them into a wall.
    [SerializeField] private bool loadPlayerPosition = true;

>>>>>>> Stashed changes
    void Start()
    {
        saveFilePath = Path.Combine(Application.persistentDataPath, "saveFile.json");
        LoadGame();
    }

    public void SaveGame(bool EndingPlayerRun = false)
    {
        Vector3 playerPosition = transform.position;



        bool canDash = GetComponent<PlayerDash>().IsDashUnlocked();
        bool canChargeAttack = GetComponent<PlayerAttack>().IsChargeAttackUnlocked();

        CrossRunData crossRun = new()
        {
            CanDash = canDash,
            CanChargeAttack = canChargeAttack
        };

        if (EndingPlayerRun)
        {
            PlayerStats.ResetStats();
        }

        RunData runData = new()
        {
            PlayerPosition = playerPosition,
            PlayerStats = PlayerStats.GetSaveData()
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


        SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveFilePath));

        RunData currentRun = saveData.CurrentRun;

<<<<<<< Updated upstream
        transform.position = currentRun.PlayerPosition;
=======
        if (loadPlayerPosition)
        {
            transform.position = currentRun.PlayerPosition;
        }
>>>>>>> Stashed changes
        PlayerStats.LoadSaveData(currentRun.PlayerStats);

        CrossRunData crossRun = saveData.CrossRun;

        if (crossRun.CanChargeAttack)
            GetComponent<PlayerAttack>().UnlockChargedAttack();

        if (crossRun.CanDash)
            GetComponent<PlayerDash>().UnlockDash();

    }

}
