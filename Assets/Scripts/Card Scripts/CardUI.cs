using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardUI : MonoBehaviour
{
    // Place to drag card features
    [SerializeField] private TMP_Text cardNameText;
    [SerializeField] private TMP_Text descriptionText;

    private CardData cardData;
    private CardManager cardManager;

    public void Setup(CardData newCardData, CardManager newCardManager)
    {
        cardData = newCardData;

        cardManager = newCardManager;

        // Updates text fields in the cards
        cardNameText.text = cardData.cardName;
        descriptionText.text = cardData.description;
    }

    public CardData GetCardData()
    {
        return cardData;
    }

    public void SelectCard()
    {
        cardManager.CardSelected(cardData);
    }

    public void DisableCard()
    {
        GetComponent<Button>().interactable = false;
    }
}