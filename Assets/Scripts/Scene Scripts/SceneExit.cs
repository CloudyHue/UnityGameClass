using UnityEngine;

// Put this on an object with a trigger collider (like a doorway or stairs).
// When the player walks in, the screen fades and the next scene loads.
[RequireComponent(typeof(Collider2D))]
public class SceneExit : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "Floor 1";

    private bool used = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used || !other.CompareTag("Player"))
        {
            return;
        }

        used = true;
        SceneTransition.LoadScene(sceneToLoad);
    }
}
