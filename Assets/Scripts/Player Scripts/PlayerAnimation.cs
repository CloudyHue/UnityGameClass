using UnityEngine;

// Picks which walk animation to play and plays the sword swing when the player attacks
public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Rigidbody2D player;

    private Animator animator;
    private PlayerMovement movement;

    private bool isAttacking = false;
    private float attackTimer = 0f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        movement = player.GetComponent<PlayerMovement>();
    }

    // Called by PlayerAttack when the player swings
    public void PlayAttack()
    {
        string clipName = "Attack " + DirectionName(movement.FacingDirection);

        animator.speed = 1;
        animator.Play(clipName, 0, 0f);
        isAttacking = true;
        attackTimer = GetClipLength(clipName);
    }

    private void Update()
    {
        // Let the swing finish before walking again
        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer > 0)
            {
                return;
            }

            // Go back to the standing frame, facing the same way
            isAttacking = false;
            animator.Play(WalkClipName(movement.FacingDirection), 0, 0f);
            animator.Update(0f);
        }

        Vector2 move = player.linearVelocity;

        if (move.magnitude < 0.1f)
        {
            animator.speed = 0;
            return;
        }

        animator.speed = 1;

        if (Mathf.Abs(move.x) > Mathf.Abs(move.y))
        {
            if (move.x > 0)
            {
                animator.Play("Walk Right");
            }
            else
            {
                animator.Play("Walk Left");
            }
        }
        else
        {
            if (move.y > 0)
            {
                animator.Play("Walk Up");
            }
            else
            {
                animator.Play("Player Walk");
            }
        }
    }

    private string DirectionName(Vector2 facing)
    {
        if (facing == Vector2.right)
        {
            return "Right";
        }
        if (facing == Vector2.left)
        {
            return "Left";
        }
        if (facing == Vector2.down)
        {
            return "Down";
        }
        return "Up";
    }

    private string WalkClipName(Vector2 facing)
    {
        string direction = DirectionName(facing);
        if (direction == "Down")
        {
            return "Player Walk";
        }
        return "Walk " + direction;
    }

    private float GetClipLength(string clipName)
    {
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName)
            {
                return clip.length;
            }
        }
        return 0.4f;
    }
}
