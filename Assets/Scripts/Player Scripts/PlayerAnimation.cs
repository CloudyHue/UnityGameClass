using UnityEngine;

// Picks which walk animation to play based on how the player is moving,
// and plays the sword swing when the player attacks.
public class PlayerAnimation : MonoBehaviour
{
    public Rigidbody2D player;   // drag the Player here in the Inspector
    Animator animator;
    PlayerMovement movement;

    bool isAttacking = false;
    float attackTimer = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
        movement = player.GetComponent<PlayerMovement>();
    }

    // Called by PlayerAttack when the player swings
    public void PlayAttack()
    {
        string clipName = "Attack " + DirectionName(movement.FacingDirection);

        animator.speed = 1;
        animator.Play(clipName, 0, 0f); // start the swing from the first frame
        isAttacking = true;
        attackTimer = GetClipLength(clipName);
    }

    void Update()
    {
        // 1. While swinging, let the attack animation finish before walking again
        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer > 0) return;

            // Swing finished -> go back to the standing frame, facing the same way
            isAttacking = false;
            animator.Play(WalkClipName(movement.FacingDirection), 0, 0f);
            animator.Update(0f);
        }

        Vector2 move = player.linearVelocity;

        // 2. Not moving -> stop the animation
        if (move.magnitude < 0.1f)
        {
            animator.speed = 0;
            return;
        }
        animator.speed = 1;

        // 3. Moving more sideways than up/down -> left or right
        if (Mathf.Abs(move.x) > Mathf.Abs(move.y))
        {
            if (move.x > 0) animator.Play("Walk Right");
            else animator.Play("Walk Left");
        }
        // 4. Otherwise -> up or down
        else
        {
            if (move.y > 0) animator.Play("Walk Up");
            else animator.Play("Player Walk");
        }
    }

    // Turns a facing direction into "Up", "Down", "Left" or "Right"
    string DirectionName(Vector2 facing)
    {
        if (facing == Vector2.right) return "Right";
        if (facing == Vector2.left) return "Left";
        if (facing == Vector2.down) return "Down";
        return "Up";
    }

    // The walk animation that matches a facing direction
    string WalkClipName(Vector2 facing)
    {
        string dir = DirectionName(facing);
        if (dir == "Down") return "Player Walk";
        return "Walk " + dir;
    }

    // How long an animation clip lasts, so we know when the swing is over
    float GetClipLength(string clipName)
    {
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName) return clip.length;
        }
        return 0.4f;
    }
}
