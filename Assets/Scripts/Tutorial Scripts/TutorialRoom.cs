using UnityEngine;

// Shared script for every tutorial room: shows the text and enemies, and opens the door when done.
// Each room's task is checked by its own checker script (TutorialWalkGoal, TutorialAttackCheck, etc.).
public class TutorialRoom : MonoBehaviour
{
    [SerializeField] private TutorialMessage tutorialMessage;
    [SerializeField] [TextArea] private string[] roomMessages;
    [SerializeField] private string doneMessage = "Nice! The door is open.";
    [SerializeField] private GameObject door;
    [SerializeField] private GameObject enemies;
    [SerializeField] private ScreenFade screenFade;

    private bool playerEntered = false;
    private bool roomDone = false;

    public bool PlayerEntered
    {
        get { return playerEntered; }
    }

    private void Start()
    {
        // Hide the enemies so they don't chase the player early
        if (enemies != null)
        {
            enemies.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (playerEntered || !collision.CompareTag("Player"))
        {
            return;
        }

        playerEntered = true;
        tutorialMessage.ShowMessages(roomMessages);

        if (screenFade != null)
        {
            screenFade.PlayFade();
        }

        if (enemies != null)
        {
            enemies.SetActive(true);
        }
    }

    // Called by the room's checker script once the player has done the task
    public void FinishRoom()
    {
        // Checker scripts call this every frame, so only finish once
        if (roomDone)
        {
            return;
        }

        roomDone = true;

        if (door != null)
        {
            door.SetActive(false);
        }

        if (enemies != null)
        {
            Destroy(enemies);
        }

        tutorialMessage.ShowMessages(new string[] { doneMessage });
    }
}
