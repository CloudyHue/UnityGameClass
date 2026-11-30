using UnityEngine;

// All of the player's sounds in one place. Drag sound files into the slots in the Inspector.
// Each slot is a list: one is picked at random each time so it doesn't get repetitive.
// Footsteps play by themselves while walking. The others are triggered by
// PlayerAttack, PlayerDash and PlayerHealth. (Parry sounds stay on PlayerParry.)
public class PlayerSounds : MonoBehaviour
{
    [Header("Sounds (one is picked at random)")]
    [SerializeField] private AudioClip[] footsteps;
    [SerializeField] private AudioClip[] swing;
    [SerializeField] private AudioClip[] chargedAttack;
    [SerializeField] private AudioClip[] hitEnemy;
    [SerializeField] private AudioClip[] dash;
    [SerializeField] private AudioClip[] hurt;

    [Header("Settings")]
    [SerializeField] private float stepInterval = 0.3f;
    [SerializeField, Range(0f, 1f)] private float footstepVolume = 0.2f;
    [SerializeField, Range(0f, 1f)] private float volume = 0.9f;
    [SerializeField] private float hurtCooldown = 0.25f; // stops the hurt sound stacking when lots of enemies hit at once

    private Rigidbody2D rb;
    private float stepTimer = 0f;
    private float hurtTimer = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (hurtTimer > 0f)
        {
            hurtTimer -= Time.deltaTime;
        }

        bool walking = rb != null && rb.linearVelocity.magnitude > 0.1f;
        if (!walking)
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

    public void PlaySwing() { Play(swing, volume); }
    public void PlayChargedAttack() { Play(chargedAttack, volume); }
    public void PlayHitEnemy() { Play(hitEnemy, volume); }
    public void PlayDash() { Play(dash, volume); }

    public void PlayHurt()
    {
        if (hurtTimer > 0f)
        {
            return;
        }
        hurtTimer = hurtCooldown;
        Play(hurt, volume);
    }

    private void Play(AudioClip[] clips, float playVolume)
    {
        SoundManager.PlaySFX(SoundManager.RandomClip(clips), playVolume, 0.05f);
    }
}
