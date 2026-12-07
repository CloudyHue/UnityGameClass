using UnityEngine;

// Room 4: stepping on the tile shows the cards, and the room is done once one is picked
public class TutorialCardTile : MonoBehaviour
{
    [SerializeField] private TutorialRoom room;
    [SerializeField] private CardManager cardManager;

    private bool cardsShown = false;
    private int cardsPickedBefore;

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
        if (cardsShown && CardManager.CardsPicked > cardsPickedBefore)
        {
            room.FinishRoom();
        }
    }
}
