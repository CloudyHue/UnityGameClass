using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject StartMenu;
    [SerializeField] GameObject OptionsMenu;

    // The scene the Start button fades into (must be in File > Build Profiles / Build Settings)
    public static string StartScene = "Floor 1";

    public void OnClickStart()
    {
        SaveManager.ShouldLoadSave = true;  
        SaveData saveFile = SaveManager.GetSaveFile();

        if (saveFile is null)
        {
            SceneTransition.LoadScene(StartScene);
        } else
        {
            SceneTransition.LoadScene(saveFile.CurrentRun.CurrentScene);
        }
    }


    public void OnClickExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

    public void OnClickOptions()
    {
        StartMenu.SetActive(false);
        OptionsMenu.SetActive(true);
    }

    public void OnClickBack()
    {
        StartMenu.SetActive(true);
        OptionsMenu.SetActive(false);
    }
}
