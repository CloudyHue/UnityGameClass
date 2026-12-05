using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject StartMenu;
    [SerializeField] GameObject OptionsMenu;

    // The scene the Start button fades into (must be in File > Build Profiles / Build Settings)
    public static string StartScene = "Floor 1";
    private static string tutorialScene = "MapTesting";

    public void OnClickStart()
    {
        SaveManager.ShouldLoadSave = true;  
        SaveData saveFile = SaveManager.GetSaveFile();

        if (saveFile is null)
        {
            SceneTransition.LoadScene(tutorialScene);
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
