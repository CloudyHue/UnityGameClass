using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject StartMenu;
    [SerializeField] GameObject OptionsMenu;

    public void OnClickStart()
    {
        SceneManager.LoadScene("PlayerTesting");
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
