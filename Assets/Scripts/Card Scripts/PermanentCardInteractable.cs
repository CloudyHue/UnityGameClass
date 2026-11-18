using UnityEngine;

public class PermanentCardInteractable : MonoBehaviour
{
    [SerializeField] private PermanentCardData permanentCard;
    [SerializeField] private PermanentCardConfirmationUI confirmationUI;

    public void Interact()
    {
        confirmationUI.Open(permanentCard);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerInteraction>()?.SetInteractable(this);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerInteraction>()?.ClearInteractable(this);
        }
    }
}