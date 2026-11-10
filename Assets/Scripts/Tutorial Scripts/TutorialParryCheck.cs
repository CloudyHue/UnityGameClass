using UnityEngine;

// Checker script for Room 3: opens the door once the player lands a parry
public class TutorialParryCheck : MonoBehaviour
{
    [Header("Room 3: land one parry to finish")]
    [SerializeField] private TutorialRoom room;

    private int parriesWhenEntered = -1;   // -1 means "not saved yet"

    private void Update()
    {
        if (!room.PlayerEntered)
        {
            return;
        }

        // When the player walks in, save how many parries they have (using the counter added to PlayerParry)
        if (parriesWhenEntered < 0)
        {
            parriesWhenEntered = PlayerParry.SuccessfulParries;
        }

        // The number went up, so the player parried in this room
        if (PlayerParry.SuccessfulParries > parriesWhenEntered)
        {
            room.FinishRoom();
        }
    }
}
