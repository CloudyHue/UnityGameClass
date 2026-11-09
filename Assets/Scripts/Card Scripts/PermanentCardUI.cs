using TMPro;
using UnityEngine;

public class PermanentCardUI : MonoBehaviour
{
    [SerializeField] private TMP_Text cardNameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private RectTransform permanentShimmer;

    private CardAnimator cardAnimator;
    private PermanentCardData cardData;
    private PermanentCardPresenter presenter;


    public void Setup(
    PermanentCardData newCardData,
    PermanentCardPresenter newPresenter)
    {
        cardData = newCardData;
        presenter = newPresenter;

        cardNameText.text = cardData.cardName;
        descriptionText.text = cardData.description;

        cardAnimator = GetComponent<CardAnimator>();
        cardAnimator.SetShimmer(permanentShimmer);
    }

    public void SelectCard()
    {
        if (cardData == null || presenter == null)
        {
            return;
        }

        presenter.PermanentCardSelected(cardData);
    }
}