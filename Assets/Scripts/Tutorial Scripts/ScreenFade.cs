using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Makes the screen go dark and come back when the player goes through a door
public class ScreenFade : MonoBehaviour
{
    [Header("Fades the screen at each door")]
    [SerializeField] private Image blackScreen;
    [SerializeField] private float fadeTime = 0.35f;
    [SerializeField] private float darkTime = 0.15f;

    private Coroutine currentFade;

    private void Start()
    {
        SetDarkness(0f);
    }

    // Rooms call this when the player walks in. It stops an old fade, then starts a new one
    public void PlayFade()
    {
        if (currentFade != null)
        {
            StopCoroutine(currentFade);
        }

        currentFade = StartCoroutine(FadeOutAndIn());
    }

    // Coroutine: go dark, stay dark for a moment, then come back
    private IEnumerator FadeOutAndIn()
    {
        yield return Fade(0f, 1f);
        yield return new WaitForSecondsRealtime(darkTime);
        yield return Fade(1f, 0f);
        currentFade = null;
    }

    private IEnumerator Fade(float from, float to)
    {
        float timer = 0f;

        // This loop runs every frame until the fade is done
        while (timer < fadeTime)
        {
            timer += Time.unscaledDeltaTime;
            // Lerp smoothly goes from one number to the other (0 = clear, 1 = black)
            SetDarkness(Mathf.Lerp(from, to, timer / fadeTime));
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
}
