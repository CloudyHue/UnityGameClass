using UnityEngine;

// Put this on an object with a trigger collider (like a doorway or stairs).
// When the player walks in, the screen fades and the next scene loads.
[RequireComponent(typeof(Collider2D))]
public class SceneExit : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "Floor 1";

    [SerializeField, Min(0)] private int completedFloor = 0;

    private bool used = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used || !other.CompareTag("Player") ||
            SceneTransition.IsTransitioning)
        {
            return;
        }

        if (completedFloor > 0)
        {
            // Debug.Log("Scene exit triggered. Completed floor: " + completedFloor);
            SaveManager saveManager =
                other.GetComponentInParent<SaveManager>();

            if (saveManager == null)
            {
                // Debug.LogError("SaveManager not found!");
                return;
            }

            saveManager.RecordFloorCompleted(completedFloor);
            saveManager.SaveGame(false, sceneToLoad);
        }

        used = true;
        SceneTransition.LoadScene(sceneToLoad);
    }
}