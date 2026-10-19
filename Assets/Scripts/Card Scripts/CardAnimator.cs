using System.Collections;
using UnityEngine;

public class CardAnimator : MonoBehaviour
{
    private RectTransform cardRect;

    private Vector2 targetPosition;
    private Vector2 startPosition;
    private RectTransform activeShimmer;

    [SerializeField] private float slideDuration = 0.9f;
    [SerializeField] private float slideStartOffset = 800f;

    private void Awake()
    {
        cardRect = GetComponent<RectTransform>();
    }

    public void SetupAnimation()
    {
        // targetposition in the end position for the card
        targetPosition = cardRect.anchoredPosition;

        // starting spot for animation
        startPosition = targetPosition + new Vector2(0f, slideStartOffset);

        cardRect.anchoredPosition = startPosition;
    }

    public void PlaySlideAnimation()
    {
        StartCoroutine(CardSlideAnimation());
    }

    private IEnumerator CardSlideAnimation()
    {
        float t = 0f;

        while (t < 1f)
        {
            cardRect.anchoredPosition =
                Vector2.Lerp(startPosition, targetPosition, t);

            t += Time.deltaTime / slideDuration;

            yield return null;


        }

        cardRect.anchoredPosition = targetPosition;

        PlayRevealAnimation();
    }

    private void PlayRevealAnimation()
    {
        Debug.Log("Reveal started");
    }

    public void SetShimmer(RectTransform shimmer)
    {
        activeShimmer = shimmer;
    }

}