using UnityEngine;
using UnityEngine.AI;

// Plays the skeleton's idle, walk and attack animations and swings its sword
public class SkeletonAnimation : MonoBehaviour
{
    [Header("Idle, walk, attack + sword swing")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private Transform swordHolder;
    [SerializeField] private Transform swordPivot;
    [SerializeField] private float swingTime = 0.3f;

    private NavMeshAgent agent;
    private SkeletonChase skeletonChase;
    private bool couldAttack = true;
    private float swingTimer = 0f;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        skeletonChase = GetComponent<SkeletonChase>();
    }

    private void Update()
    {
        // Practice enemies in the tutorial don't chase or attack, so they just stand still
        if (skeletonChase == null)
        {
            animator.Play("Skeleton Idle");
            return;
        }

        FacePlayer();

        // SkeletonChase sets canAttack to false the moment the skeleton attacks.
        // This only reads it, so the team's SkeletonChase script didn't need changes
        if (couldAttack && !skeletonChase.canAttack)
        {
            animator.Play("Skeleton Attack", 0, 0f);
            swingTimer = swingTime;
        }
        couldAttack = skeletonChase.canAttack;

        // While attacking, swing the sword from up high down to the front
        if (swingTimer > 0f)
        {
            swingTimer -= Time.deltaTime;
            float progress = 1f - swingTimer / swingTime;
            swordPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(80f, -90f, progress));
            return;
        }

        swordPivot.localRotation = Quaternion.Euler(0f, 0f, 20f);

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

        if (playerOnLeft)
        {
            swordHolder.localScale = new Vector3(-1f, 1f, 1f);
        }
        else
        {
            swordHolder.localScale = new Vector3(1f, 1f, 1f);
        }
    }
}
