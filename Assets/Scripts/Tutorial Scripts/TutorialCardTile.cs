using UnityEngine;

// Checker script for Room 4: stepping on the tile shows the cards
public class TutorialCardTile : MonoBehaviour
{
    [Header("Room 4: step here, then pick a card")]
    [SerializeField] private TutorialRoom room;
    [SerializeField] private CardManager cardManager;

    private bool cardsShown = false;
    private int cardsPickedBefore;

    // Player steps on the tile: remember the card count, then show 3 cards (only once)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (cardsShown || !collision.CompareTag("Player"))
        {
            return;
        }

        cardsShown = true;
        cardsPickedBefore = CardManager.CardsPicked;
        cardManager.SpawnTestCards();
    }

    private void Update()
    {
        // Every frame: if the card count went up, the player picked a card, so the room is done
        if (cardsShown && CardManager.CardsPicked > cardsPickedBefore)
        {
            room.FinishRoom();
        }
    }
}
