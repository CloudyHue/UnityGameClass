using UnityEngine;

// Room 1: the room is done when the player walks into the glowing circle
public class TutorialWalkGoal : MonoBehaviour
{
    [SerializeField] private TutorialRoom room;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        room.FinishRoom();
    }
}
