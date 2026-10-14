using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardUI : MonoBehaviour
{
    // Place to drag card features
    [SerializeField] private TMP_Text cardNameText;
    [SerializeField] private TMP_Text descriptionText;

    private CardData cardData;

    public void Setup(CardData newCardData)
    {
        cardData = newCardData;

        // Updates text fields in the cards
        cardNameText.text = cardData.cardName;
        descriptionText.text = cardData.description;
    }

    public CardData GetCardData()
    {
        return cardData;
    }

    public void selectCard()
    {
        Debug.Log("Card Selected:" + cardData.cardName);
    }
}