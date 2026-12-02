using UnityEngine;

public static class AnimationHelper
{
    public static bool IsAnimationFinished(Animator animator, string stateName)
    {
        if (animator == null)
        {
            return true;
        }

        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
        return info.IsName(stateName) && info.normalizedTime >= 1f;
    }
}