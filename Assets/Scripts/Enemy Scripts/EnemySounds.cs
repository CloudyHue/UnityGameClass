using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// All of an enemy's sounds in one place. Drag sound files into the slots in the Inspector.
// Each slot is a list: one is picked at random each time so it doesn't get repetitive.
// Footsteps play by themselves while the enemy moves. Attack, hurt and death are
// triggered by EnemyAnimation, SkeletonAnimation and EnemyFeedback.
public class EnemySounds : MonoBehaviour
{
    [Header("Sounds (one is picked at random)")]
    [SerializeField] private AudioClip[] footsteps;
    [SerializeField] private AudioClip[] attack;
    [SerializeField] private AudioClip[] hurt;
    [SerializeField] private AudioClip[] death;

    [Header("Settings")]
    [SerializeField] private float stepInterval = 0.35f;   // seconds between footsteps while moving
    [SerializeField] private float attackSoundDelay = 0f;   // wait this long after the attack starts (lines the swing sound up with the slash)
    [SerializeField, Range(0f, 1f)] private float footstepVolume = 0.35f;
    [SerializeField, Range(0f, 1f)] private float volume = 0.8f;
    [SerializeField] private float pitch = 1f;              // above 1 = higher (smaller enemy), below 1 = lower

    private NavMeshAgent agent;
    private EnemyFeedback feedback;
    private float stepTimer = 0f;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        feedback = GetComponent<EnemyFeedback>();
    }

    private void Update()
    {
        if (feedback != null && feedback.IsDying)
        {
            return;
        }

        bool moving = agent != null && agent.isActiveAndEnabled && agent.velocity.magnitude > 0.1f;
        if (!moving)
        {
            stepTimer = 0f;
            return;
        }

        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f)
        {
            Play(footsteps, footstepVolume);
            stepTimer = stepInterval;
        }
    }

    public void PlayAttack()
    {
        if (attackSoundDelay > 0f)
        {
            StartCoroutine(PlayAfterDelay(attack, attackSoundDelay));
        }
        else
        {
            Play(attack, volume);
        }
    }

    public void PlayHurt()
    {
        Play(hurt, volume);
    }

    public void PlayDeath()
    {
        Play(death, volume);
    }

    private IEnumerator PlayAfterDelay(AudioClip[] clips, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (feedback == null || !feedback.IsBusy)
        {
            Play(clips, volume);
        }
    }

    private void Play(AudioClip[] clips, float playVolume)
    {
        AudioClip clip = SoundManager.RandomClip(clips);
        if (clip == null)
        {
            return;
        }
        // Small random pitch change so the same sound doesn't feel robotic
        SoundManager.PlaySFXAt(clip, transform.position, playVolume, 0.06f, pitch);
    }
}
