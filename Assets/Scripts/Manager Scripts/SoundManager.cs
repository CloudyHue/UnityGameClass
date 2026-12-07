using System.Collections;
using UnityEngine;

// Plays every sound in the game: sound effects and background music.
// No setup needed: it creates itself the first time it's used and stays alive between scenes.
// Volumes are saved, so the Options sliders are remembered next time the game opens.
//
// From any script:
//     SoundManager.PlaySFX(myClip);          // play a sound effect
//     SoundManager.PlaySFXAt(myClip, transform.position);  // a sound that fades with distance
//     SoundManager.PlayMusic(myMusicClip);   // fade to a new song (or put a SceneMusic in the scene)
//     SoundManager.StopMusic();              // fade the music out
public class SoundManager : MonoBehaviour
{
    private const string SFXVolumeKey = "SFXVolume";
    private const string MusicVolumeKey = "MusicVolume";
    private const int SFXChannels = 10;        // how many sound effects can play at the same time
    private const float MusicFadeTime = 1f;
    private const float FullVolumeDistance = 4f;   // world sounds closer than this play at full volume
    private const float SilentDistance = 14f;      // and farther than this aren't heard at all
    private const float SFXVolumeMultiplier = 0.5f;
    private const float MusicVolumeMultiplier = 0.5f;

    private static SoundManager instance;

    private AudioSource[] sfxSources;
    private int nextSFXSource = 0;
    private AudioSource musicSource;
    private Coroutine musicFade;

    private float sfxVolume = 1f;
    private float musicVolume = 0.7f;

    public static float SFXVolume { get { return GetInstance().sfxVolume; } }
    public static float MusicVolume { get { return GetInstance().musicVolume; } }

    // ---------- Sound effects ----------

    // Plays a sound effect once. pitchVariation (like 0.05) makes repeated sounds less robotic.
    // startTime skips the start of the clip (the perfect parry sound uses this).
    public static void PlaySFX(AudioClip clip, float volume = 1f, float pitchVariation = 0f, float startTime = 0f, float basePitch = 1f)
    {
        if (clip == null)
        {
            return;
        }

        SoundManager manager = GetInstance();

        // Take turns between the channels so new sounds don't cut off the one that just started
        AudioSource source = manager.sfxSources[manager.nextSFXSource];
        manager.nextSFXSource = (manager.nextSFXSource + 1) % SFXChannels;

        source.clip = clip;
        source.volume = volume * manager.sfxVolume * SFXVolumeMultiplier;
        source.pitch = basePitch + Random.Range(-pitchVariation, pitchVariation);
        source.time = Mathf.Clamp(startTime, 0f, clip.length - 0.01f);
        source.Play();
    }

    // Plays a sound effect coming from somewhere in the world: it gets quieter the farther it is
    // from the camera, so a room full of enemies doesn't drown everything out
    public static void PlaySFXAt(AudioClip clip, Vector3 position, float volume = 1f, float pitchVariation = 0f, float basePitch = 1f)
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            float distance = Vector2.Distance(cam.transform.position, position);
            volume *= 1f - Mathf.InverseLerp(FullVolumeDistance, SilentDistance, distance);
            if (volume <= 0.01f)
            {
                return;
            }
        }
        PlaySFX(clip, volume, pitchVariation, 0f, basePitch);
    }

    // Picks one clip at random from a list, so repeated sounds (like footsteps) don't all sound the same
    public static AudioClip RandomClip(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0)
        {
            return null;
        }
        return clips[Random.Range(0, clips.Length)];
    }

    // ---------- Music ----------

    // Fades out the current song and fades in the new one. Does nothing if it's already playing.
    public static void PlayMusic(AudioClip song)
    {
        SoundManager manager = GetInstance();

        if (song == null || manager.musicSource.clip == song)
        {
            return;
        }

        manager.SwitchMusic(song);
    }

    public static void StopMusic()
    {
        GetInstance().SwitchMusic(null);
    }

    // ---------- Volume (used by the Options sliders) ----------

    public static void SetSFXVolume(float volume)
    {
        SoundManager manager = GetInstance();
        manager.sfxVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(SFXVolumeKey, manager.sfxVolume);
    }

    public static void SetMusicVolume(float volume)
    {
        SoundManager manager = GetInstance();
        manager.musicVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(MusicVolumeKey, manager.musicVolume);

        // Change the song's volume right away, unless it's in the middle of fading
        if (manager.musicFade == null)
        {
            manager.musicSource.volume = manager.musicVolume * MusicVolumeMultiplier;
        }
    }

    // ---------- Setup ----------

    private static SoundManager GetInstance()
    {
        if (instance == null)
        {
            GameObject holder = new GameObject("Sound Manager");
            instance = holder.AddComponent<SoundManager>();
            instance.Setup();
            DontDestroyOnLoad(holder);
        }
        return instance;
    }

    private void Setup()
    {
        sfxVolume = PlayerPrefs.GetFloat(SFXVolumeKey, 1f);
        musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 0.7f);

        sfxSources = new AudioSource[SFXChannels];
        for (int i = 0; i < SFXChannels; i++)
        {
            sfxSources[i] = gameObject.AddComponent<AudioSource>();
            sfxSources[i].playOnAwake = false;
        }

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = 0f;
    }

    private void SwitchMusic(AudioClip song)
    {
        if (musicFade != null)
        {
            StopCoroutine(musicFade);
        }
        musicFade = StartCoroutine(SwitchMusicRoutine(song));
    }

    private IEnumerator SwitchMusicRoutine(AudioClip song)
    {
        // Fade the old song out
        if (musicSource.isPlaying)
        {
            yield return FadeMusic(musicSource.volume, 0f);
            musicSource.Stop();
        }

        musicSource.clip = song;

        // Fade the new song in
        if (song != null)
        {
            musicSource.Play();
            yield return FadeMusic(0f, musicVolume * MusicVolumeMultiplier);
        }

        musicFade = null;
    }

    private IEnumerator FadeMusic(float from, float to)
    {
        float timer = 0f;
        while (timer < MusicFadeTime)
        {
            // Unscaled time so music still fades while the game is paused
            timer += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(from, to, timer / MusicFadeTime);
            yield return null;
        }
        musicSource.volume = to;
    }
}
