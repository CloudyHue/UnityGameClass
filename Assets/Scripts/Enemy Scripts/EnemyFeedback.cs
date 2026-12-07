using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Shows what an enemy is doing so the player can read it:
//  - Wind-up: glows yellow while its attack can be parried, then cyan in the perfect-parry moment
//  - Hurt:    flashes red and plays the hurt frames
//  - Parried: gets knocked back and is stunned for a moment
//  - Death:   plays the collapse animation before disappearing
public class EnemyFeedback : MonoBehaviour
{
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private Animator animator;

    [Header("Animator States")]
    [SerializeField] private string hurtState = "Skeleton Hurt";
    [SerializeField] private string deathState = "Skeleton Death";

    [Header("Wind-up")]
    [SerializeField] private Color windUpColor = new Color(1f, 0.85f, 0.25f);
    [SerializeField] private Color perfectParryColor = new Color(0.45f, 1f, 1f);

    [Header("Hurt")]
    [SerializeField] private Color hurtColor = new Color(1f, 0.25f, 0.25f);
    [SerializeField] private float hurtTime = 0.2f;

    [Header("Parried")]
    [SerializeField] private Color parriedColor = new Color(0.6f, 0.8f, 1f);
    [SerializeField] private float stunTime = 0.8f;
    [SerializeField] private float perfectStunMultiplier = 1.5f;
    [SerializeField] private float knockbackDistance = 0.7f;

    [Header("Death")]
    [SerializeField] private float lingerAfterDeath = 0.4f;

    // While true, the animation scripts let this script control the animation
    public bool IsBusy { get; private set; }
    public bool IsDying { get; private set; }

    private Color baseColor;
    private NavMeshAgent agent;
    private SkeletonChase chase;
    private EnemySounds sounds;
    private Coroutine busyRoutine;

    private float windUpTimer;
    private float windUpLength;
    private float perfectLength;

    private void Awake()
    {
        if (body == null)
        {
            body = GetComponent<SpriteRenderer>();
        }
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        agent = GetComponent<NavMeshAgent>();
        chase = GetComponent<SkeletonChase>();
        sounds = GetComponent<EnemySounds>();
        baseColor = body.color;
    }

    private void Update()
    {
        if (IsDying || windUpTimer <= 0f)
        {
            return;
        }

        // Keep counting while hurt, so the glow comes back if the attack is still coming
        windUpTimer -= Time.deltaTime;

        if (IsBusy)
        {
            return;
        }

        if (windUpTimer <= perfectLength)
        {
            body.color = perfectParryColor;
        }
        else
        {
            float progress = 1f - (windUpTimer - perfectLength) / Mathf.Max(0.01f, windUpLength - perfectLength);
            body.color = Color.Lerp(baseColor, windUpColor, progress);
        }

        if (windUpTimer <= 0f)
        {
            body.color = baseColor;
        }
    }

    // Called by EnemyParryableHitbox when the attack starts
    public void StartWindUp(float parryWindow, float perfectWindow)
    {
        if (IsDying)
        {
            return;
        }

        windUpLength = parryWindow;
        perfectLength = perfectWindow;
        windUpTimer = parryWindow;
    }

    // Called by the health script when the enemy takes damage but survives
    public void PlayHurt()
    {
        if (IsDying)
        {
            return;
        }

        if (sounds != null)
        {
            sounds.PlayHurt();
        }

        StartBusy(HurtRoutine());
    }

    // Called by EnemyParryableHitbox when the player parries this enemy's attack
    public void PlayParried(Vector2 playerPosition, bool perfect)
    {
        if (IsDying)
        {
            return;
        }

        windUpTimer = 0f;

        if (sounds != null)
        {
            sounds.PlayHurt();
        }

        StartBusy(ParriedRoutine(playerPosition, perfect));
    }

    // Called by the health script instead of destroying the enemy right away
    public void PlayDeath()
    {
        if (IsDying)
        {
            return;
        }

        IsDying = true;

        if (sounds != null)
        {
            sounds.PlayDeath();
        }

        if (busyRoutine != null)
        {
            StopCoroutine(busyRoutine);
        }

        StartCoroutine(DeathRoutine());
    }

    private void StartBusy(IEnumerator routine)
    {
        if (busyRoutine != null)
        {
            StopCoroutine(busyRoutine);
        }

        busyRoutine = StartCoroutine(routine);
    }

    private IEnumerator HurtRoutine()
    {
        IsBusy = true;
        PlayClip(hurtState);
        body.color = hurtColor;

        yield return new WaitForSeconds(hurtTime);

        body.color = baseColor;
        IsBusy = false;
        busyRoutine = null;
    }

    private IEnumerator ParriedRoutine(Vector2 playerPosition, bool perfect)
    {
        IsBusy = true;
        float stun = perfect ? stunTime * perfectStunMultiplier : stunTime;

        // Stop chasing and attacking while stunned
        if (chase != null)
        {
            chase.enabled = false;
        }
        StopAgent();

        PlayClip(hurtState);

        // Knock the enemy back, away from the player
        Vector2 away = ((Vector2)transform.position - playerPosition).normalized;
        float distance = perfect ? knockbackDistance * 1.5f : knockbackDistance;
        float knockTime = 0.12f;
        float timer = 0f;

        while (timer < knockTime)
        {
            float step = Time.deltaTime / knockTime;
            if (AgentReady())
            {
                agent.Move(away * distance * step);
            }

            timer += Time.deltaTime;
            body.color = Color.Lerp(Color.white, parriedColor, timer / knockTime);
            yield return null;
        }

        // Blink while stunned so it's obvious the enemy is open to attack
        float elapsed = 0f;
        while (elapsed < stun)
        {
            body.color = (Mathf.FloorToInt(elapsed / 0.1f) % 2 == 0) ? parriedColor : baseColor;
            elapsed += Time.deltaTime;
            yield return null;
        }

        body.color = baseColor;

        if (AgentReady())
        {
            agent.isStopped = false;
        }
        if (chase != null)
        {
            chase.enabled = true;
        }

        IsBusy = false;
        busyRoutine = null;
    }

    private IEnumerator DeathRoutine()
    {
        IsBusy = true;
        windUpTimer = 0f;
        body.color = baseColor;

        // Stop everything so a dying enemy can't move, attack or be hit again
        foreach (EnemyParryableHitbox attack in GetComponentsInChildren<EnemyParryableHitbox>())
        {
            Destroy(attack.gameObject);
        }

        if (chase != null)
        {
            chase.enabled = false;
        }
        StopAgent();

        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            col.enabled = false;
        }

        // Hide the sword so only the collapsing body is left
        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>())
        {
            if (sr != body)
            {
                sr.enabled = false;
            }
        }

        float length = PlayClip(deathState);
        yield return new WaitForSeconds(length + lingerAfterDeath);

        Destroy(gameObject);
    }

    // Plays a clip from the start and returns how long it lasts
    private float PlayClip(string clipName)
    {
        // Some enemies don't have every animation, so skip it
        if (animator == null || animator.runtimeAnimatorController == null || !animator.HasState(0, Animator.StringToHash(clipName)))
        {
            return 0f;
        }

        animator.speed = 1f;
        animator.Play(clipName, 0, 0f);

        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName)
            {
                return clip.length;
            }
        }
        return 0f;
    }

    private void StopAgent()
    {
        if (AgentReady())
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
    }

    private bool AgentReady()
    {
        return agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh;
    }
}
