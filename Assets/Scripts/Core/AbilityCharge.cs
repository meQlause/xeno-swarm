using UnityEngine;

namespace ALS.Core
{
    public readonly struct AbilityCharge
    {
        public AbilityCharge(float secondsLeft, float totalSeconds, int usesLeft)
        {
            SecondsLeft = Mathf.Max(0f, secondsLeft);
            TotalSeconds = totalSeconds;
            UsesLeft = usesLeft;
        }

        public float SecondsLeft { get; }

        public float TotalSeconds { get; }

        public int UsesLeft { get; }

        public bool IsReady => SecondsLeft <= 0f;

        public bool CanUse => IsReady || UsesLeft > 0;

        public float Sweep => IsReady ? 0f : SecondsLeft / Mathf.Max(SecondsLeft, TotalSeconds);

        public bool IsSameAs(AbilityCharge other) =>
            Mathf.Approximately(SecondsLeft, other.SecondsLeft)
            && Mathf.Approximately(TotalSeconds, other.TotalSeconds)
            && IsReady == other.IsReady
            && UsesLeft == other.UsesLeft;
    }
}
