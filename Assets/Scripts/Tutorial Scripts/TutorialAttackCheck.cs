using UnityEngine;

// Checker script for Room 2: opens the door once every practice enemy is defeated
public class TutorialAttackCheck : MonoBehaviour
{
    // Set in the Inspector: the room and the object holding the practice enemies
    [Header("Room 2: defeat all practice enemies")]
    [SerializeField] private TutorialRoom room;
    [SerializeField] private Transform practiceEnemies;

    private void Update()
    {
        // Update runs every frame, but only checks once the player is in this room
        if (!room.PlayerEntered)
        {
            return;
        }

        // Each practice enemy destroys itself when it dies, so none left means they were all beaten
        if (practiceEnemies == null || practiceEnemies.childCount == 0)
        {
            room.FinishRoom();
        }
    }
}
