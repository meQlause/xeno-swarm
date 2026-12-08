using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public static class SignatureRules
    {
        public const float ChargedShotDamageMultiplier = 2.2f;
        public const int ChargedShotPierce = 2;
        public const int RifleBonusPierce = 2;
        public const int ClusterCount = 3;
        public const float ClusterRadiusFraction = 0.55f;
        public const float ClusterDamageFraction = 0.4f;
        public const float ChainArcRange = 12f;
        public const int ChainArcTargets = 2;
        public const float LingeringFireSeconds = 3f;
        public const float LingeringFireRadius = 2.2f;
        public const float LingeringFireTickSeconds = 0.5f;

        public static int BonusPierce(SignatureMod mod)
        {
            return mod switch
            {
                SignatureMod.ChargedShot => ChargedShotPierce,
                SignatureMod.PiercingRounds => RifleBonusPierce,
                _ => 0,
            };
        }

        public static float DamageMultiplier(SignatureMod mod, bool isCharged)
        {
            return mod == SignatureMod.ChargedShot && isCharged ? ChargedShotDamageMultiplier : 1f;
        }

        public static DamageKind HitKind(SignatureMod mod)
        {
            return mod switch
            {
                SignatureMod.IncendiaryPellets => DamageKind.Fire,
                SignatureMod.LingeringFire => DamageKind.Fire,
                SignatureMod.ChainArc => DamageKind.Shock,
                _ => DamageKind.Plasma,
            };
        }

        public static Vector3[] ClusterOffsets(Vector3 center, float radius)
        {
            var results = new Vector3[ClusterCount];
            FillClusterOffsets(center, radius, results);
            return results;
        }

        public static void FillClusterOffsets(Vector3 center, float radius, Vector3[] results)
        {
            var count = Mathf.Min(ClusterCount, results.Length);
            var step = (Mathf.PI * 2f) / count;
            var distance = radius * ClusterRadiusFraction;
            for (var index = 0; index < count; index++)
            {
                var angle = step * index;
                results[index] = center + new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
            }
        }

        public static float ChainArcRangeFor(bool hasChainArc) => hasChainArc ? ChainArcRange : 0f;

        public static int ChainArcCountFor(bool hasChainArc) => hasChainArc ? ChainArcTargets : 0;

        public static float LingeringDurationFor(bool hasLingeringFire) => hasLingeringFire ? LingeringFireSeconds : 0f;
    }
}
