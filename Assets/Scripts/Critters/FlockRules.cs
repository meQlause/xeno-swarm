using UnityEngine;

namespace ALS.Critters
{
    public class FlockRules
    {
        public const int MinMembers = 6;
        public const int MaxMembers = 12;
        public const float DefaultScatterRadius = 8f;
        public const float RegroupSeconds = 10f;

        private const float OrbitAngularSpeed = 0.7f;
        private const float OrbitHeight = 2.8f;
        private const float BobAmplitude = 0.35f;
        private const float BobFrequency = 1.6f;

        private readonly float _scatterRadius;
        private readonly float _regroupSeconds;
        private readonly float _scatterDistance;
        private readonly float _orbitRadius;
        private float _scatterTimer;

        public FlockRules(
            float scatterRadius = DefaultScatterRadius,
            float regroupSeconds = RegroupSeconds,
            float scatterDistance = 9f,
            float orbitRadius = 3.5f
        )
        {
            _scatterRadius = Mathf.Max(0.5f, scatterRadius);
            _regroupSeconds = Mathf.Max(0.1f, regroupSeconds);
            _scatterDistance = Mathf.Max(1f, scatterDistance);
            _orbitRadius = Mathf.Max(0.5f, orbitRadius);
        }

        public bool IsScattered => _scatterTimer > 0f;

        public static int ClampMemberCount(int count)
        {
            return Mathf.Clamp(count, MinMembers, MaxMembers);
        }

        public bool ShouldScatter(Vector3 anchor, Vector3 player)
        {
            return CritterRules.IsThreatened(anchor, player, _scatterRadius);
        }

        public void Tick(float deltaTime, Vector3 anchor, Vector3 player)
        {
            if (ShouldScatter(anchor, player))
            {
                _scatterTimer = _regroupSeconds;
                return;
            }

            if (_scatterTimer > 0f)
            {
                _scatterTimer = Mathf.Max(0f, _scatterTimer - Mathf.Max(0f, deltaTime));
            }
        }

        public Vector3 ComputeTarget(Vector3 anchor, int memberIndex, int memberCount, float clock)
        {
            var safeCount = Mathf.Max(1, memberCount);
            var baseAngle = (memberIndex / (float)safeCount) * Mathf.PI * 2f;
            var radius = IsScattered ? _orbitRadius + _scatterDistance : _orbitRadius;
            var angle = IsScattered ? baseAngle : baseAngle + (clock * OrbitAngularSpeed);
            var target = CritterRules.OrbitPosition(anchor, radius, angle);
            target.y += OrbitHeight + CritterRules.Bob(BobAmplitude, BobFrequency, clock + memberIndex);
            return target;
        }
    }
}
