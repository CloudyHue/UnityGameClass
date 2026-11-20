using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Fades the screen to black, loads a new scene, then fades back in.
// No setup needed: it creates its own black screen the first time it's used and
// stays alive between scenes. From any script, change scenes with:
//     SceneTransition.LoadScene("MapTesting");
public class SceneTransition : MonoBehaviour
{
    private const float FadeOutTime = 0.4f;
    private const float FadeInTime = 0.5f;

    private static SceneTransition instance;

    private Image blackScreen;
    private bool isLoading = false;

    // Call this instead of SceneManager.LoadScene to get the fade
    public static void LoadScene(string sceneName)
    {
        GetInstance().StartLoading(sceneName);
    }

    // True while the screen is fading or a scene is loading
    public static bool IsTransitioning
    {
        get { return instance != null && instance.isLoading; }
    }

    // Every time the game starts, fade in from black instead of popping in
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void FadeInOnGameStart()
    {
        SceneTransition transition = GetInstance();
        transition.SetDarkness(1f);
        transition.StartCoroutine(transition.Fade(1f, 0f, FadeInTime));
    }

    private static SceneTransition GetInstance()
    {
        if (instance == null)
        {
            GameObject holder = new GameObject("Scene Transition");
            instance = holder.AddComponent<SceneTransition>();
            instance.BuildBlackScreen();
            DontDestroyOnLoad(holder);
        }
        return instance;
    }

    private void StartLoading(string sceneName)
    {
        // Ignore extra clicks while a scene is already loading
        if (isLoading)
        {
            return;
        }

        StartCoroutine(LoadRoutine(sceneName));
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        isLoading = true;
        blackScreen.raycastTarget = true; // block clicks while changing scenes

        yield return Fade(0f, 1f, FadeOutTime);

        // The pause or card menu might have frozen time, so unfreeze it for the new scene
        Time.timeScale = 1f;

        AsyncOperation loading = SceneManager.LoadSceneAsync(sceneName);
        while (!loading.isDone)
        {
            yield return null;
        }

        // Wait one frame so the new scene has drawn before we start revealing it
        yield return null;

        yield return Fade(1f, 0f, FadeInTime);

        blackScreen.raycastTarget = false;
        isLoading = false;
    }

    private IEnumerator Fade(float from, float to, float time)
    {
        float timer = 0f;
        while (timer < time)
        {
            // Unscaled time so the fade still works when the game is paused.
            // Capped so one slow frame (like right after loading) can't skip the whole fade
            timer += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f);
            SetDarkness(Mathf.Lerp(from, to, timer / time));
            yield return null;
        }
        SetDarkness(to);
    }

    private void SetDarkness(float amount)
    {
        Color color = blackScreen.color;
        color.a = amount;
        blackScreen.color = color;
    }

    // Makes a full-screen black image on its own canvas, drawn on top of everything
    private void BuildBlackScreen()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        gameObject.AddComponent<GraphicRaycaster>();

        GameObject imageObject = new GameObject("Black Screen");
        imageObject.transform.SetParent(transform, false);

        blackScreen = imageObject.AddComponent<Image>();
        blackScreen.color = new Color(0f, 0f, 0f, 0f);
        blackScreen.raycastTarget = false;

        RectTransform rect = blackScreen.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
