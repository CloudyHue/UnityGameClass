using UnityEngine;
using UnityEngine.AI;

// Picks which skeleton animation to play: idle, walk or attack.
// The sword swing itself lives in the 'Skeleton Attack' animation clip
// (open it in the Animation window to see or change the keyframes).
public class SkeletonAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private Transform swordHolder;

    private NavMeshAgent agent;
    private SkeletonChase skeletonChase;
    private EnemyFeedback feedback;
    private bool couldAttack = true;
    private float attackTimer = 0f;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        skeletonChase = GetComponent<SkeletonChase>();
        feedback = GetComponent<EnemyFeedback>();
    }

    private void Update()
    {
        // EnemyFeedback is playing hurt, parried or death frames, so don't override them
        if (feedback != null && feedback.IsBusy)
        {
            attackTimer = 0f;
            return;
        }

        // Practice enemies in the tutorial don't chase or attack, so they just stand still
        if (skeletonChase == null)
        {
            animator.Play("Skeleton Idle");
            return;
        }

        // SkeletonChase sets canAttack to false the moment the skeleton attacks
        if (couldAttack && !skeletonChase.canAttack)
        {
            FacePlayer();
            animator.Play("Skeleton Attack", 0, 0f);

            EnemySounds sounds = GetComponent<EnemySounds>();
            if (sounds != null) sounds.PlayAttack();
            attackTimer = GetClipLength("Skeleton Attack");
        }
        couldAttack = skeletonChase.canAttack;

        // Let the swing finish before walking again (the skeleton can't turn mid-swing)
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
            return;
        }

        FacePlayer();

        if (agent.velocity.magnitude > 0.1f)
        {
            animator.Play("Skeleton Walk");
        }
        else
        {
            animator.Play("Skeleton Idle");
        }
    }

    // Turns the skeleton and its sword toward the player
    private void FacePlayer()
    {
        if (skeletonChase.target == null)
        {
            return;
        }

        bool playerOnLeft = skeletonChase.target.position.x < transform.position.x;

        body.flipX = playerOnLeft;
        swordHolder.localScale = new Vector3(playerOnLeft ? -1f : 1f, 1f, 1f);
    }

    // How long an animation clip lasts, so we know when the swing is over
    private float GetClipLength(string clipName)
    {
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName) return clip.length;
        }
        return 0.5f;
    }
}
