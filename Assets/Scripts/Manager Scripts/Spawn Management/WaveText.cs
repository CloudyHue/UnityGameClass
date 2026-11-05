using System.Collections;
using TMPro;
using UnityEngine;

public class WaveUI : MonoBehaviour
{
    private TextMeshProUGUI waveText;

    private SpawnRoom currentRoom;
    private void Start()
    {
        waveText = GetComponent<TextMeshProUGUI>();
        SpawnRoom.OnRoomEntered += HandleRoomEntered;
    }

    private void OnDisable()
    {
        SpawnRoom.OnRoomEntered -= HandleRoomEntered;

        UnsubscribeFromCurrentRoom();
    }

    private void HandleRoomEntered(SpawnRoom room)
    {
        UnsubscribeFromCurrentRoom();

        currentRoom = room;

        currentRoom.OnWaveAboutToStart += HandleWaveAboutToStart;
        currentRoom.OnWaveStarted += HandleWaveStarted;
        currentRoom.OnWavesCompleted += HandleWavesCompleted;
    }

    private void UnsubscribeFromCurrentRoom()
    {
        if (currentRoom == null)
        {
            return;
        }

        currentRoom.OnWaveAboutToStart -= HandleWaveAboutToStart;
        currentRoom.OnWaveStarted -= HandleWaveStarted;
        currentRoom.OnWavesCompleted -= HandleWavesCompleted;

        currentRoom = null;
    }

    private void HandleWaveAboutToStart(int waveNumber, float timeBeforeWaveStarts)
    {
        StartCoroutine(UpdateAboutToStartText(waveNumber, timeBeforeWaveStarts));
    }

    private IEnumerator UpdateAboutToStartText(int waveNumber, float timeBeforeWaveStarts)
    {
        while (timeBeforeWaveStarts > 0)
        {
            waveText.text = $"Wave {waveNumber} will start in {timeBeforeWaveStarts} seconds.";
            timeBeforeWaveStarts -= 1;
            yield return new WaitForSeconds(1f);
        }
    }

    private void DisplayWaveStatusText(string text)
    {
        StartCoroutine(DisplayWaveStatusTextAndHide(text));
    }
    private IEnumerator DisplayWaveStatusTextAndHide(string text)
    {
        waveText.text = text;
        yield return new WaitForSeconds(4f);
        waveText.text = string.Empty;
    }

    private void HandleWaveStarted(int waveNumber)
    {
        DisplayWaveStatusText($"Wave {waveNumber} started. Fight!");
    }

    private void HandleWavesCompleted()
    {
        DisplayWaveStatusText("Success! All waves are completed.");
    }

}