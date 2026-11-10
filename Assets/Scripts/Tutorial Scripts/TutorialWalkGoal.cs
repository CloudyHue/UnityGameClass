using UnityEngine;

// Checker script for Room 1: the glowing circle in the walking room
public class TutorialWalkGoal : MonoBehaviour
{
    [Header("Room 1: touch this circle to finish")]
    [SerializeField] private TutorialRoom room;

    // Trigger: runs when something walks into the circle
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        // The player walked to the circle, so the walking room is done
        room.FinishRoom();
    }
}
