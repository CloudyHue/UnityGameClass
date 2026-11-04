using UnityEngine;

public class ParryTwinkle : MonoBehaviour
{
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();

        float animationLength =
            animator.runtimeAnimatorController.animationClips[0].length;

        Destroy(gameObject, animationLength);
    }
}