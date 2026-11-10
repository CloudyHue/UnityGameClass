using UnityEngine;

// One shared script for every room (single responsibility):
// it shows the text and enemies and opens the door.
// Each room's task is checked by its own small checker script.
public class TutorialRoom : MonoBehaviour
{
    // Everything is set up in the Inspector, so nothing is hard-coded
    [Header("Shows text + enemies, opens the door when done")]
    [SerializeField] private TutorialMessage tutorialMessage;
    [SerializeField] [TextArea] private string[] roomMessages;
    [SerializeField] private string doneMessage = "Nice! The door is open.";
    [SerializeField] private GameObject door;
    [SerializeField] private GameObject enemies;
    [SerializeField] private ScreenFade screenFade;

    // true/false switches: has the player come in, and is the room done
    private bool playerEntered = false;
    private bool roomDone = false;

    // Lets the checker scripts ask if the player is in this room
    public bool PlayerEntered => playerEntered;

    // Hide the enemies when the game starts so they don't chase the player early
    private void Start()
    {
        if (enemies != null)
        {
            enemies.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Stop if this isn't the player (|| means OR, ! means NOT)
        if (playerEntered || !collision.CompareTag("Player"))
        {
            return;
        }

        // Show this room's text, fade the screen, and turn on the enemies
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

    // Called by the room's task script once the player has done the task
    public void FinishRoom()
    {
        // The checker scripts call this every frame, so only finish the room once
        if (roomDone)
        {
            return;
        }

        roomDone = true;

        // Open the door, remove any enemies left, and show the done message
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
