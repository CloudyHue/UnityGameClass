using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    [SerializeField] private Transform cardSlot1;
    [SerializeField] private Transform cardSlot2;
    [SerializeField] private Transform cardSlot3;

    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private List<CardData> cardList;

    private List<CardUI> spawnedCards = new List<CardUI>();

    public void SpawnTestCards()
    {
        List<CardData> availableCards = new List<CardData>(cardList);

        CardData card1 = GetRandomCard(availableCards);
        availableCards.Remove(card1);

        CardData card2 = GetRandomCard(availableCards);
        availableCards.Remove(card2);

        CardData card3 = GetRandomCard(availableCards);

        SpawnCard(cardSlot1, card1);
        SpawnCard(cardSlot2, card2);
        SpawnCard(cardSlot3, card3);
    }

    private CardData GetRandomCard(List<CardData> availableCards)
    {
        int cardRarity = Random.Range(0, 100);

        CardRarity chosenRarity;

        if (cardRarity > -1 && cardRarity < 21)
        {
            chosenRarity = CardRarity.Rare;
        }
        else
        {
            chosenRarity = CardRarity.Common;
        }

        List<CardData> matchingCards = availableCards.FindAll(
            card => card.rarity == chosenRarity);

        if (matchingCards.Count == 0)
        {
            return null;
        }

        int cardIndex = Random.Range(0, matchingCards.Count);
        return matchingCards[cardIndex];
    }

    private void SpawnCard(Transform slot, CardData cardData)
    {
        if (cardData == null)
        {
            return;
        }

        GameObject newCard = Instantiate(cardPrefab, slot, false);

        RectTransform cardRect = newCard.GetComponent<RectTransform>();

        cardRect.offsetMin = Vector2.zero;
        cardRect.offsetMax = Vector2.zero;

        CardUI cardUI = newCard.GetComponent<CardUI>();
        cardUI.Setup(cardData, this);

        spawnedCards.Add(cardUI);
    }

    public void CardSelected(CardData selectedCard)
    {
        Debug.Log("Card selected: " + selectedCard.cardName);

        foreach (CardUI card in spawnedCards)
        {
            card.DisableCard();
        }
    }
}