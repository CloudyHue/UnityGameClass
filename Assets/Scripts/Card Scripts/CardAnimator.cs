using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CardAnimator : MonoBehaviour
{
    private RectTransform cardRect;

    private Vector2 targetPosition;
    private Vector2 startPosition;
    private RectTransform activeShimmer;

    [SerializeField] private RectTransform revealMaskRect;
    [SerializeField] private RectTransform revealContentRect;

    [SerializeField] private float slideDuration = 0.9f;
    [SerializeField] private float slideStartOffset = 800f;

    [SerializeField] private float revealStartY = 190f;
    [SerializeField] private float revealEndY = -175f;
    [SerializeField] private float revealDuration = 0.35f;

    [SerializeField] private float shimmerYOffset = 0f;
    [SerializeField] private float shimmerExitDistance = 130f;
    private Mask revealMask;
    private Image revealMaskImage;


    private void Awake()
    {
        cardRect = GetComponent<RectTransform>();

        revealMask = revealMaskRect.GetComponent<Mask>();
        revealMaskImage = revealMaskRect.GetComponent<Image>();
    }


    public void SetupAnimation()
    {
        // targetPosition is the end position for the card
        targetPosition = cardRect.anchoredPosition;

        // Starting spot for animation
        startPosition = targetPosition + new Vector2(0f, slideStartOffset);

        cardRect.anchoredPosition = startPosition;

        revealMask.enabled = true;
        revealMaskImage.enabled = true;

        SetRevealPosition(revealStartY);

        if (activeShimmer != null)
        {
            activeShimmer.gameObject.SetActive(false);
        }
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

            t += Time.unscaledDeltaTime / slideDuration;

            yield return null;
        }

        cardRect.anchoredPosition = targetPosition;

        PlayRevealAnimation();
    }


    private void PlayRevealAnimation()
    {
        Debug.Log("Reveal started");

        if (activeShimmer != null)
        {
            activeShimmer.gameObject.SetActive(true);
        }

        StartCoroutine(RevealAnimation());
    }


    public void SetShimmer(RectTransform shimmer)
    {
        activeShimmer = shimmer;
    }


    private void SetRevealPosition(float maskY)
    {
        Vector2 maskPosition = revealMaskRect.anchoredPosition;
        maskPosition.y = maskY;
        revealMaskRect.anchoredPosition = maskPosition;


        Vector2 contentPosition = revealContentRect.anchoredPosition;
        contentPosition.y = -maskY;
        revealContentRect.anchoredPosition = contentPosition;


        if (activeShimmer != null)
        {
            Vector2 shimmerPosition = activeShimmer.anchoredPosition;

            shimmerPosition.y = maskY + shimmerYOffset;

            activeShimmer.anchoredPosition = shimmerPosition;
        }
    }


    private IEnumerator RevealAnimation()
    {
        float t = 0f;

        while (t < 1f)
        {
            float currentY =
                Mathf.Lerp(revealStartY, revealEndY, t);

            SetRevealPosition(currentY);

            t += Time.unscaledDeltaTime / revealDuration;

            yield return null;
        }


        // makes sure reveal ends at the exact target position
        SetRevealPosition(revealEndY);


        if (activeShimmer != null)
        {
            // this code calculatess how fast the shimmer is going so that it exits properly, honestly this is just a overcomplicated bug fix that took too many hours so i made this crap

            float revealDistance =
                Mathf.Abs(revealEndY - revealStartY);

            float revealSpeed =
                revealDistance / revealDuration;

            float shimmerExitDuration =
                shimmerExitDistance / revealSpeed;


            float startY =
                activeShimmer.anchoredPosition.y;

            float endY =
                startY - shimmerExitDistance;


            float shimmerT = 0f;

            while (shimmerT < 1f)
            {
                Vector2 position =
                    activeShimmer.anchoredPosition;

                position.y =
                    Mathf.Lerp(startY, endY, shimmerT);

                activeShimmer.anchoredPosition =
                    position;

                shimmerT +=
                    Time.unscaledDeltaTime / shimmerExitDuration;

                yield return null;
            }


            // makes sure the shimmer reaches its exact
            // final position before being disabled
            Vector2 finalPosition =
                activeShimmer.anchoredPosition;

            finalPosition.y = endY;

            activeShimmer.anchoredPosition =
                finalPosition;


            activeShimmer.gameObject.SetActive(false);

            revealMask.enabled = false;
            revealMaskImage.enabled = false;
        }
    }
}