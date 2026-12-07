using System.Collections;
using TMPro;
using UnityEngine;

// Shows a room's messages one at a time
public class TutorialMessage : MonoBehaviour
{
    [SerializeField] private GameObject messageBox;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float timePerMessage = 3.5f;

    private Coroutine currentMessages;

    private void Start()
    {
        messageBox.SetActive(false);
    }

    // Stops any old messages first so two rooms don't mix
    public void ShowMessages(string[] messages)
    {
        if (currentMessages != null)
        {
            StopCoroutine(currentMessages);
        }

        currentMessages = StartCoroutine(PlayMessages(messages));
    }

    private IEnumerator PlayMessages(string[] messages)
    {
        messageBox.SetActive(true);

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
