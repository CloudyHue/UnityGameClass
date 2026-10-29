using UnityEngine;

// Picks which walk animation to play based on how the player is moving.
public class PlayerAnimation : MonoBehaviour
{
    public Rigidbody2D player;   // drag the Player here in the Inspector
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        Vector2 move = player.linearVelocity;

        // 1. Not moving -> stop the animation
        if (move.magnitude < 0.1f)
        {
            animator.speed = 0;
            return;
        }
        animator.speed = 1;

        // 2. Moving more sideways than up/down -> left or right
        if (Mathf.Abs(move.x) > Mathf.Abs(move.y))
        {
            if (move.x > 0) animator.Play("Walk Right");
            else animator.Play("Walk Left");
        }
        // 3. Otherwise -> up or down
        else
        {
            if (move.y > 0) animator.Play("Walk Up");
            else animator.Play("Player Walk");
        }
    }
}
