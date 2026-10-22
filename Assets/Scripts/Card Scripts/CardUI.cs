using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardUI : MonoBehaviour
{
    // Place to drag card features
    [SerializeField] private TMP_Text cardNameText;
    [SerializeField] private TMP_Text descriptionText;

    [SerializeField] private GameObject commonVisual;
    [SerializeField] private GameObject rareVisual;

    [SerializeField] private RectTransform commonShimmer;
    [SerializeField] private RectTransform rareShimmer;

    private CardData cardData;
    private CardManager cardManager;

    public void Setup(CardData newCardData, CardManager newCardManager)
    {
        cardData = newCardData;

        cardManager = newCardManager;

        // Selects correct visuals based on rarity
        commonVisual.SetActive(cardData.rarity == CardRarity.Common);
        rareVisual.SetActive(cardData.rarity == CardRarity.Rare);

        // Updates text fields in the cards
        cardNameText.text = cardData.cardName;
        descriptionText.text = cardData.description;

        CardAnimator animator = GetComponent<CardAnimator>();

        if (cardData.rarity == CardRarity.Common)
        {
            animator.SetShimmer(commonShimmer);
        }
        else if (cardData.rarity == CardRarity.Rare)
        {
            animator.SetShimmer(rareShimmer);
        }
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