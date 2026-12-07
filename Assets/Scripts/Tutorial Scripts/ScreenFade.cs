using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Fades the screen to black and back when the player goes through a tutorial door
public class ScreenFade : MonoBehaviour
{
    [SerializeField] private Image blackScreen;
    [SerializeField] private float fadeTime = 0.35f;
    [SerializeField] private float darkTime = 0.15f;

    private Coroutine currentFade;

    private void Start()
    {
        SetDarkness(0f);
    }

    // Stops any old fade first, then starts a new one
    public void PlayFade()
    {
        if (currentFade != null)
        {
            StopCoroutine(currentFade);
        }

        currentFade = StartCoroutine(FadeOutAndIn());
    }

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

        while (timer < fadeTime)
        {
            timer += Time.unscaledDeltaTime;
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
