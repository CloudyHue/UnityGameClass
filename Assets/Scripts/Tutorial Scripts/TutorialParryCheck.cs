using UnityEngine;

// Room 3: the room is done when the player lands a parry
public class TutorialParryCheck : MonoBehaviour
{
    [SerializeField] private TutorialRoom room;

    private int parriesWhenEntered = -1; // -1 means not saved yet

    private void Update()
    {
        if (!room.PlayerEntered)
        {
            return;
        }

        // Save how many parries the player had when they walked in
        if (parriesWhenEntered < 0)
        {
            parriesWhenEntered = PlayerParry.SuccessfulParries;
        }

        if (PlayerParry.SuccessfulParries > parriesWhenEntered)
        {
            room.FinishRoom();
        }
    }
}
