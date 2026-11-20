using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject StartMenu;
    [SerializeField] GameObject OptionsMenu;

    // The scene the Start button fades into (must be in File > Build Profiles / Build Settings)
    [SerializeField] string startScene = "MapTesting";

    public void OnClickStart()
    {
        // Fades to black, loads the game, then fades back in
        SceneTransition.LoadScene(startScene);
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
