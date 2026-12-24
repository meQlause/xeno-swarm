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

        public static GhostState StateOf(bool isDead, bool isHidden, AttackPhase phase)
        {
            if (isDead)
            {
                return GhostState.Dying;
            }

            if (isHidden)
            {
                return phase == AttackPhase.WindUp ? GhostState.Telling : GhostState.Hidden;
            }

            return phase switch
            {
                AttackPhase.WindUp => GhostState.Attacking,
                AttackPhase.Strike => GhostState.Striking,
                _ => GhostState.Moving,
            };
        }

        public static bool IsInSight(GhostState state) => state != GhostState.Dying && state != GhostState.Hidden;

        public static AttackPhase PhaseOf(GhostState state)
        {
            return state switch
            {
                GhostState.Attacking => AttackPhase.WindUp,
                GhostState.Telling => AttackPhase.WindUp,
                GhostState.Striking => AttackPhase.Strike,
                _ => AttackPhase.Chase,
            };
        }

        internal static AlienForm FormOf(GhostState state, StoryEnemyKind kind)
        {
            if (state != GhostState.Hidden && state != GhostState.Telling)
            {
                return AlienForm.Plain;
            }

            return kind switch
            {
                StoryEnemyKind.Burrower => AlienForm.Buried,
                StoryEnemyKind.Stalker => AlienForm.Cloaked,
                StoryEnemyKind.Mimic => AlienForm.Disguised,
                _ => AlienForm.Plain,
            };
        }

        internal static AlienCue CueOf(AlienForm form)
        {
            return form switch
            {
                AlienForm.Buried => AlienCue.Submerge,
                AlienForm.Cloaked => AlienCue.Prowl,
                AlienForm.Disguised => AlienCue.Disguised,
                _ => AlienCue.None,
            };
        }
    }
}
