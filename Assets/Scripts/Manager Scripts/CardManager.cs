using UnityEngine;

public class CardManager : MonoBehaviour
{
    [SerializeField] private Transform cardSlot1;
    [SerializeField] private Transform cardSlot2;
    [SerializeField] private Transform cardSlot3;

    [SerializeField] private GameObject cardPrefab;

    public void SpawnTestCards()
    {
        SpawnCard(cardSlot1);
        SpawnCard(cardSlot2);
        SpawnCard(cardSlot3);
    }

    private void SpawnCard(Transform slot)
    {
        GameObject newCard = Instantiate(cardPrefab, slot, false);

        RectTransform cardRect = newCard.GetComponent<RectTransform>();

        cardRect.offsetMin = Vector2.zero;
        cardRect.offsetMax = Vector2.zero;
    }
}