using UnityEngine;

namespace ALS.Critters
{
    public class ScavengerRules
    {
        public const int DefaultScrap = 8;
        public const float DefaultFleeSpeed = 7f;
        public const float DefaultCatchRadius = 1.6f;
        public const float DefaultTimeoutSeconds = 60f;

        private readonly float _timeoutSeconds;
        private float _elapsed;

        public ScavengerRules(
            int scrapAmount = DefaultScrap,
            float fleeSpeed = DefaultFleeSpeed,
            float catchRadius = DefaultCatchRadius,
            float timeoutSeconds = DefaultTimeoutSeconds
        )
        {
            ScrapAmount = Mathf.Max(1, scrapAmount);
            FleeSpeed = Mathf.Max(0.1f, fleeSpeed);
            CatchRadius = Mathf.Max(0.1f, catchRadius);
            _timeoutSeconds = Mathf.Max(0.1f, timeoutSeconds);
        }

        public int ScrapAmount { get; }
        public float FleeSpeed { get; }
        public float CatchRadius { get; }
        public bool HasDropped { get; private set; }
        public bool IsExpired { get; private set; }
        public bool IsActive => !HasDropped && !IsExpired;

        public void Tick(float deltaTime)
        {
            if (!IsActive)
            {
                return;
            }

            _elapsed += Mathf.Max(0f, deltaTime);
            if (_elapsed >= _timeoutSeconds)
            {
                IsExpired = true;
            }
        }

        public bool TryCatch(Vector3 self, Vector3 player)
        {
            if (!IsActive || !CritterRules.IsThreatened(self, player, CatchRadius))
            {
                return false;
            }

            HasDropped = true;
            return true;
        }

        public int DropOnHit()
        {
            if (!IsActive)
            {
                return 0;
            }

            HasDropped = true;
            return ScrapAmount;
        }
    }
}
