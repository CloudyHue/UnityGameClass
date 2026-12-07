using UnityEngine;

// Room 2: the room is done when every practice enemy is defeated
public class TutorialAttackCheck : MonoBehaviour
{
    [SerializeField] private TutorialRoom room;
    [SerializeField] private Transform practiceEnemies;

    private void Update()
    {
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
