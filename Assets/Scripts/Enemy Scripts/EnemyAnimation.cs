using UnityEngine;
using UnityEngine.AI;

// Picks which animation an enemy plays (idle, move or attack) and turns it to face the player
public class EnemyAnimation : MonoBehaviour
{
    [SerializeField] private string idleState = "Idle";
    [SerializeField] private string moveState = "Move";
    [SerializeField] private string attackState = "Attack";
    [SerializeField] private bool artFacesRight = true;

    private Animator animator;
    private SpriteRenderer body;
    private NavMeshAgent agent;
    private EnemyFeedback feedback;
    private EnemySounds sounds;
    private Transform player;
    private float attackTimer = 0f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        body = GetComponent<SpriteRenderer>();
        agent = GetComponent<NavMeshAgent>();
        feedback = GetComponent<EnemyFeedback>();
        sounds = GetComponent<EnemySounds>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    // Called by the enemy's attack script (SwarmDamage, SlimeDamage, SkeletonMage)
    public void PlayAttack()
    {
        if (animator == null || (feedback != null && feedback.IsBusy))
        {
            return;
        }

        FacePlayer();
        animator.Play(attackState, 0, 0f);

        if (sounds != null)
        {
            sounds.PlayAttack();
        }

        attackTimer = GetClipLength(attackState);
    }

    private void Update()
    {
        // EnemyFeedback is playing hurt or death, so don't override it
        if (feedback != null && feedback.IsBusy)
        {
            attackTimer = 0f;
            return;
        }

        // Let the attack finish before going back to idle or moving
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
            return;
        }

        FacePlayer();

        if (agent != null && agent.isActiveAndEnabled && agent.velocity.magnitude > 0.1f)
        {
            animator.Play(moveState);
        }
        else
        {
            animator.Play(idleState);
        }
    }

    private void FacePlayer()
    {
        if (player == null)
        {
            return;
        }

        bool playerOnLeft = player.position.x < transform.position.x;
        body.flipX = artFacesRight ? playerOnLeft : !playerOnLeft;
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
