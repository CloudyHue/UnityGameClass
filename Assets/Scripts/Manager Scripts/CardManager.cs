using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    [SerializeField] private PauseManager pauseManager;
    [SerializeField] private Transform cardSlot1;
    [SerializeField] private Transform cardSlot2;
    [SerializeField] private Transform cardSlot3;

    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private CardPool cardPool;

    [SerializeField] private PlayerHealth playerHealth;

    // static = one shared number that any script can read (the tutorial reads it)
    public static int CardsPicked = 0; // used by the tutorial to know the player picked a card
    
    public static event System.Action CardSelectionCompleted;
    private List<CardUI> spawnedCards = new List<CardUI>();

    public void SpawnTestCards()
    {
        pauseManager.SetCardMenuPaused(true);

        List<CardData> availableCards = new List<CardData>(cardPool.cards);

        CardData card1 = GetRandomCard(availableCards);
        availableCards.Remove(card1);

        CardData card2 = GetRandomCard(availableCards);
        availableCards.Remove(card2);

        CardData card3 = GetRandomCard(availableCards);

        CardAnimator animator1 = SpawnCard(cardSlot1, card1);
        CardAnimator animator2 = SpawnCard(cardSlot2, card2);
        CardAnimator animator3 = SpawnCard(cardSlot3, card3);

        StartCoroutine(PlayCardSequence(animator1, animator2, animator3));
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

    private CardAnimator SpawnCard(Transform slot, CardData cardData)
    {
        if (cardData == null)
        {
            return null;
        }

        GameObject newCard = Instantiate(cardPrefab, slot, false);

        RectTransform cardRect = newCard.GetComponent<RectTransform>();

        cardRect.offsetMin = Vector2.zero;
        cardRect.offsetMax = Vector2.zero;

        CardUI cardUI = newCard.GetComponent<CardUI>();
        cardUI.Setup(cardData, this);

        spawnedCards.Add(cardUI);

        CardAnimator cardAnimator = newCard.GetComponent<CardAnimator>();
        cardAnimator.SetupAnimation();

        return cardAnimator;
    }

    public void CardSelected(CardData selectedCard)
    {
        Debug.Log("Card selected: " + selectedCard.cardName);
        CardsPicked++;
        // Point where card stats actually modifies the player stats file
        // One case is needed for each card, can support special conditions (i.e health cards healing the player)
        switch (selectedCard.cardStat)
        {
            case CardStat.MaxHealth:
                PlayerStats.MaxHealth += selectedCard.cardValue;
                playerHealth.FullHeal();
                Debug.Log("Max Health is now: " + PlayerStats.MaxHealth);
                break;

            case CardStat.SlashDamage:
                PlayerStats.SlashDamage += selectedCard.cardValue;
                break;

            case CardStat.AttackSpeed:
                PlayerStats.AttackSpeed += selectedCard.cardValue;
                break;

            case CardStat.MoveSpeed:
                PlayerStats.MoveSpeed += selectedCard.cardValue;
                break;

            case CardStat.AttackHitboxDuration:
                PlayerStats.AttackHitboxDuration += selectedCard.cardValue;
                break;

            case CardStat.HealthRegen:
                PlayerStats.HealthRegen += selectedCard.cardValue;
                break;

            case CardStat.AttackReach:
                PlayerStats.AttackReach += selectedCard.cardValue;
                break;

            case CardStat.AttackDegrees:
                PlayerStats.AttackDegrees += selectedCard.cardValue;
                break;
            case CardStat.ArmorOnParry:
                PlayerStats.ArmorOnParry += selectedCard.cardValue;
                break;
            case CardStat.MaxHealthAndArmor:
                PlayerStats.MaxHealth += selectedCard.cardValue;
                PlayerStats.MaxDefense += selectedCard.cardValue;

                playerHealth.AddHealth(selectedCard.cardValue);
                playerHealth.AddDefense(selectedCard.cardValue);
                break;
            case CardStat.MaxDefense:
                PlayerStats.MaxDefense += selectedCard.cardValue;
                playerHealth.AddDefense(selectedCard.cardValue);
                break;
        }



        foreach (CardUI card in spawnedCards)
        {
            Destroy(card.gameObject);
        }

        spawnedCards.Clear();

        pauseManager.SetCardMenuPaused(false);
        CardSelectionCompleted?.Invoke();
    }

    // staggers animations
    private IEnumerator PlayCardSequence(
    CardAnimator card1,
    CardAnimator card2,
    CardAnimator card3)
    {
        card1.PlaySlideAnimation();

        yield return new WaitForSecondsRealtime(0.2f);

        card2.PlaySlideAnimation();

        yield return new WaitForSecondsRealtime(0.2f);

        card3.PlaySlideAnimation();
    }
}