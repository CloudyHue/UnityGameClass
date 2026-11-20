using UnityEngine;
using UnityEngine.UI;

// Put this on a volume Slider in the Options menu and pick which volume it controls.
// It shows the saved volume when the menu opens and updates the Sound Manager when dragged.
[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    public enum VolumeType
    {
        SoundEffects,
        Music
    }

    [SerializeField] private VolumeType controls = VolumeType.SoundEffects;
    [SerializeField] private AudioClip previewSound; // optional: plays while dragging so you can hear the new SFX volume

    private Slider slider;
    private float lastPreviewTime = -1f;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
    }

    private void OnEnable()
    {
        // Show the saved volume without triggering a change
        float saved = controls == VolumeType.SoundEffects ? SoundManager.SFXVolume : SoundManager.MusicVolume;
        slider.SetValueWithoutNotify(saved);
        slider.onValueChanged.AddListener(OnSliderChanged);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(OnSliderChanged);
    }

    private void OnSliderChanged(float value)
    {
        if (controls == VolumeType.SoundEffects)
        {
            SoundManager.SetSFXVolume(value);

            // Only a few previews per second, so dragging doesn't machine-gun the sound
            if (Time.unscaledTime - lastPreviewTime > 0.2f)
            {
                lastPreviewTime = Time.unscaledTime;
                SoundManager.PlaySFX(previewSound);
            }
        }
        else
        {
            SoundManager.SetMusicVolume(value);
        }
    }
}
