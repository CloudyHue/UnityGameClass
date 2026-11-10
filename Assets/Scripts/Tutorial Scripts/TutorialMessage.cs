using System.Collections;
using TMPro;
using UnityEngine;

// Message system: shows each room's text one line at a time
public class TutorialMessage : MonoBehaviour
{
    // Set in the Inspector: the text box, the text, and how long each message stays
    [Header("Shows messages one after another")]
    [SerializeField] private GameObject messageBox;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float timePerMessage = 3.5f;

    private Coroutine currentMessages;

    private void Start()
    {
        messageBox.SetActive(false);
    }

    // Rooms call this. It stops old messages so two rooms don't mix
    public void ShowMessages(string[] messages)
    {
        if (currentMessages != null)
        {
            StopCoroutine(currentMessages);
        }

        currentMessages = StartCoroutine(PlayMessages(messages));
    }

    // A coroutine: a function that can pause and keep going later
    private IEnumerator PlayMessages(string[] messages)
    {
        messageBox.SetActive(true);

        // Do this for every message in the list
        foreach (string message in messages)
        {
            messageText.text = message;

            // Realtime so the messages keep going while the card menu pauses the game
            yield return new WaitForSecondsRealtime(timePerMessage);
        }

        messageBox.SetActive(false);
        currentMessages = null;
    }
}
