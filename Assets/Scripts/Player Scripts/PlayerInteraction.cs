using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    private PermanentCardInteractable currentInteractable;

    public void OnInteract(InputValue value)
    {
        // Debug.Log("Interact input received");

        if (!value.isPressed)
            return;

        if (currentInteractable != null)
        {
            // .Log("Current interactable found");
            currentInteractable.Interact();
        }
    }

    public void SetInteractable(PermanentCardInteractable interactable)
    {
        currentInteractable = interactable;
    }

    public void ClearInteractable(PermanentCardInteractable interactable)
    {
        if (currentInteractable == interactable)
        {
            currentInteractable = null;
        }
    }
}