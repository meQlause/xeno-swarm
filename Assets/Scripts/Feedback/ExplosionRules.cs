using ALS.Core;
using UnityEngine;

namespace ALS.Feedback
{
    public static class ExplosionRules
    {
        private const float ReferenceRadius = 3.5f;
        private const float MinScale = 0.5f;
        private const float MaxScale = 2.5f;
        private const float FireDuration = 1.2f;
        private const float CryoDuration = 0.9f;
        private const float ShockDuration = 0.6f;
        private const float AcidDuration = 4.0f;
        private const float PlasmaDuration = 1.0f;

        public static float ShakeForRadius(float radius, float baseShake)
        {
            if (radius <= 0f || baseShake <= 0f)
            {
                return 0f;
            }

            return baseShake * Mathf.Clamp(radius / ReferenceRadius, MinScale, MaxScale);
        }

        public static Color ColorFor(DamageKind kind)
        {
            return kind switch
            {
                DamageKind.Fire => new Color(1f, 0.42f, 0.1f, 1f),
                DamageKind.Cryo => new Color(0.55f, 0.95f, 1f, 1f),
                DamageKind.Shock => new Color(0.75f, 0.55f, 1f, 1f),
                DamageKind.Acid => new Color(0.45f, 1f, 0.2f, 1f),
                _ => new Color(0.25f, 0.85f, 1f, 1f),
            };
        }

        public static bool HasFrostDecal(DamageKind kind) => kind == DamageKind.Cryo;

        public static bool HasScorchDecal(DamageKind kind) =>
            kind == DamageKind.Plasma || kind == DamageKind.Fire || kind == DamageKind.Shock;

        public static bool HasAcidPuddle(DamageKind kind) => kind == DamageKind.Acid;

        public static float DeathDuration(DamageKind kind)
        {
            return kind switch
            {
                DamageKind.Fire => FireDuration,
                DamageKind.Cryo => CryoDuration,
                DamageKind.Shock => ShockDuration,
                DamageKind.Acid => AcidDuration,
                _ => PlasmaDuration,
            };
        }
    }
}
