using UnityEngine;

public class AnimationHelper : MonoBehaviour
{
    public Animator animator;

    void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (animator == null)
        {
            Debug.LogError(name + ": AnimationHelper has no Animator.");
        }
    }

    public bool IsAnimationFinished(string stateName)
    {
        if (animator == null)
        {
            return true;
        }

        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
        return info.IsName(stateName) && info.normalizedTime >= 1f;
    }

    public bool IsPlaying(string stateName)
    {
        if (animator == null)
        {
            return false;
        }

        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
        return info.IsName(stateName);
    }
}
