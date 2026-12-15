using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public static class GhostRules
    {
        public static float Blend(float rate, float deltaTime) => 1f - Mathf.Exp(-rate * deltaTime);

        public static Vector3 Follow(Vector3 current, Vector3 target, float blend, float teleportDistance)
        {
            var flat = new Vector3(target.x - current.x, 0f, target.z - current.z);
            if (flat.sqrMagnitude > teleportDistance * teleportDistance)
            {
                return target;
            }

            return Vector3.Lerp(current, target, blend);
        }

        public static float FollowYaw(float current, float target, float blend)
        {
            return Mathf.LerpAngle(current, target, blend);
        }

        public static GhostState StateOf(bool isDead, AttackPhase phase)
        {
            if (isDead)
            {
                return GhostState.Dying;
            }

            return phase == AttackPhase.WindUp || phase == AttackPhase.Strike
                ? GhostState.Attacking
                : GhostState.Moving;
        }

        public static AttackPhase PhaseOf(GhostState state)
        {
            return state == GhostState.Attacking ? AttackPhase.WindUp : AttackPhase.Chase;
        }
    }
}
