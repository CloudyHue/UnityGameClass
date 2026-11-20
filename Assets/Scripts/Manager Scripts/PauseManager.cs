using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private PermanentCardConfirmationUI permanentCardConfirmationUI;

    private bool pauseMenuOpen = false;
    private bool cardMenuOpen = false;

    public void OnPause(InputValue value)
    {
        if (permanentCardConfirmationUI != null &&
            permanentCardConfirmationUI.IsOpen)
        {
            permanentCardConfirmationUI.Close();
            return;
        }

        if (cardMenuOpen)
        {
            return;
        }

        if (pauseMenuOpen)
        {
            ClosePauseMenu();
        }
        else
        {
            OpenPauseMenu();
        }
    }

    public void OpenPauseMenu()
    {
        pauseMenuOpen = true;
        pauseMenuUI.SetActive(true);

        UpdatePauseState();
    }

    public void ClosePauseMenu()
    {
        pauseMenuOpen = false;
        pauseMenuUI.SetActive(false);

        UpdatePauseState();
    }

    public void SetCardMenuPaused(bool paused)
    {
        cardMenuOpen = paused;

        UpdatePauseState();
    }

    private void UpdatePauseState()
    {
        if (pauseMenuOpen || cardMenuOpen)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    public void OnClickExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}