using TMPro;
using UnityEngine;

public class PermanentCardConfirmationUI : MonoBehaviour
{
    [SerializeField] private TMP_Text cardNameText;
    [SerializeField] private PermanentAbilityManager permanentAbilityManager;
    [SerializeField] private PermanentCardPresenter permanentCardPresenter;
    [SerializeField] private PauseManager pauseManager;

    private PermanentCardData currentCard;

    public bool IsOpen => gameObject.activeSelf;

    public void Open(PermanentCardData cardData)
    {
        currentCard = cardData;

        cardNameText.text = "Ability:\n" + cardData.cardName;

        gameObject.SetActive(true);
        pauseManager.SetCardMenuPaused(true);
    }

    public void AcceptCard()
    {
        if (currentCard == null)
            return;

        PermanentCardData acceptedCard = currentCard;

        if (permanentAbilityManager.IsAbilityOwned(acceptedCard))
        {
            cardNameText.text = "Ability already owned!";
            return;
        }

        if (SaveManager.UnspentPermanentCards <= 0)
        {
            cardNameText.text = "No permanent card unlocks available!";
            return;
        }

        if (!permanentAbilityManager.GrantAbility(acceptedCard))
            return;

        Close();

        permanentCardPresenter.ShowPermanentCard(acceptedCard);
    }

    public void Close()
    {
        currentCard = null;
        gameObject.SetActive(false);
        pauseManager.SetCardMenuPaused(false);
    }
}