using TMPro;
using UnityEngine;

public class PermanentCardConfirmationUI : MonoBehaviour
{
    [SerializeField] private TMP_Text cardNameText;
    [SerializeField] private PermanentAbilityManager permanentAbilityManager;
    [SerializeField] private PermanentCardPresenter permanentCardPresenter;

    private PermanentCardData currentCard;

    public void Open(PermanentCardData cardData)
    {
        currentCard = cardData;

        cardNameText.text = "Ability:\n" + cardData.cardName;

        gameObject.SetActive(true);
    }

    public void AcceptCard()
    {
        if (currentCard == null)
            return;

        PermanentCardData acceptedCard = currentCard;

        currentCard = null;
        gameObject.SetActive(false);

        permanentAbilityManager.GrantAbility(acceptedCard);
        permanentCardPresenter.ShowPermanentCard(acceptedCard);
    }

    public void Close()
    {
        currentCard = null;
        gameObject.SetActive(false);
    }
}