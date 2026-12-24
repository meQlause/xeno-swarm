using UnityEngine;

namespace ALS.Core
{
    public static class LoadingRules
    {
        public const float ReadyProgress = 0.9f;

        private const float FillPerSecond = 1.8f;

        public static float Real(float operationProgress) => Mathf.Clamp01(operationProgress / ReadyProgress);

        public static float Advance(float shown, float real, float deltaSeconds) =>
            Mathf.Max(shown, Mathf.MoveTowards(shown, real, FillPerSecond * deltaSeconds));

        public static int Percent(float shown) => Mathf.FloorToInt((shown * 100f) + 0.001f);
    }
}
