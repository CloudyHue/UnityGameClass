using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDash : MonoBehaviour
{
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 3f;

    private Rigidbody2D rb;
    private PlayerMovement playerMovement;

    private float dashCooldownTimer = 0f;
    private bool isDashing = false;
    public bool IsDashing()
    {
        return isDashing;
    }
    private bool dashUnlocked = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
    }

    public void OnDash(InputValue value)
    {
        if (!dashUnlocked || isDashing || dashCooldownTimer > 0f)
        {
            return;
        }

        Vector2 dashDirection;

        if (playerMovement.MoveInput.sqrMagnitude > 0.01f)
        {
            dashDirection = playerMovement.MoveInput.normalized;
        }
        else
        {
            dashDirection = transform.up;
        }

        StartCoroutine(Dash(dashDirection));
    }

    private IEnumerator Dash(Vector2 direction)
    {
        isDashing = true;
        playerMovement.MovementOverridden = true;

        PlayerSounds sounds = GetComponent<PlayerSounds>();
        if (sounds != null) sounds.PlayDash();
        dashCooldownTimer = dashCooldown;

        rb.linearVelocity = direction * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        rb.linearVelocity = Vector2.zero;

        playerMovement.MovementOverridden = false;
        isDashing = false;
    }

    public void UnlockDash()
    {
        dashUnlocked = true;
    }

    public bool IsDashUnlocked()
    {
        return dashUnlocked;
    }
}