using UnityEngine;

// Put this on any object in a scene and drag in a song.
// When the scene starts, the Sound Manager fades to this song (and keeps it playing if it's the same one).
public class SceneMusic : MonoBehaviour
{
    [SerializeField] private AudioClip song;

    private void Start()
    {
        if (song != null)
        {
            SoundManager.PlayMusic(song);
        }
    }
}
