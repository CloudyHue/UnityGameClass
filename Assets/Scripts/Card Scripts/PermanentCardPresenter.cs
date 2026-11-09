using UnityEngine;

public class PermanentCardPresenter : MonoBehaviour
{
    [SerializeField] private Transform middleCardSlot;
    [SerializeField] private GameObject permanentCardPrefab;
    [SerializeField] private PermanentAbilityManager permanentAbilityManager;
    [SerializeField] private PermanentCardData testPermanentCard;

    private GameObject activeCard;

    public void ShowPermanentCard(PermanentCardData cardData)
    {
        if (activeCard != null)
        {
            Destroy(activeCard);
        }

        activeCard = Instantiate(
            permanentCardPrefab,
            middleCardSlot
        );

        RectTransform cardRect =
            activeCard.GetComponent<RectTransform>();

        cardRect.anchorMin = Vector2.zero;
        cardRect.anchorMax = Vector2.one;
        cardRect.offsetMin = Vector2.zero;
        cardRect.offsetMax = Vector2.zero;

        PermanentCardUI cardUI =
        activeCard.GetComponent<PermanentCardUI>();

        cardUI.Setup(cardData, this);

        CardAnimator cardAnimator =
            activeCard.GetComponent<CardAnimator>();

        cardAnimator.SetupAnimation();
        cardAnimator.PlaySlideAnimation();
    }

    public void PermanentCardSelected(
        PermanentCardData cardData)
    {
        permanentAbilityManager.GrantAbility(cardData);

        Destroy(activeCard);
        activeCard = null;
    }

    public void ShowTestCard()
    {
        if (testPermanentCard == null)
        {
            return;
        }

        ShowPermanentCard(testPermanentCard);
    }
}