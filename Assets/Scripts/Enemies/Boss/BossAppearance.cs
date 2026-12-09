using UnityEngine;

namespace ALS.Enemies
{
    internal static class BossAppearance
    {
        internal static (Renderer Body, Animator Animator) Use(
            Transform parent,
            GameObject visual,
            Renderer body,
            RuntimeAnimatorController controller
        )
        {
            visual.transform.SetParent(parent, false);
            var replacement = visual.GetComponentInChildren<Renderer>();
            if (replacement == null)
            {
                Object.Destroy(visual);
                return (body, null);
            }

            body.enabled = false;
            var animator = visual.GetComponentInChildren<Animator>();
            if (controller != null && animator != null)
            {
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;
            }

            return (replacement, controller != null ? animator : null);
        }
    }
}
