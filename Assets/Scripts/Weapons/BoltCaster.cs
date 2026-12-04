using UnityEngine;

namespace ALS.Weapons
{
    public class BoltCaster
    {
        private const int BlockerCapacity = 8;

        private readonly WeaponData _data;
        private readonly RaycastHit[] _blockers = new RaycastHit[BlockerCapacity];

        public BoltCaster(WeaponData data)
        {
            _data = data;
        }

        public bool TryCast(BoltPath path, Transform shooter, out BoltHit result)
        {
            var hasBlocker = TryBlocker(path, shooter, out var blocker);
            var flat = new Vector3(path.Direction.x, 0f, path.Direction.z);
            var flatDistance = path.Distance * flat.magnitude;
            var hasEnemy = TryEnemy(path.Origin, flat.normalized, flatDistance, out var enemy);
            var enemyFraction = hasEnemy ? enemy.distance / flatDistance : float.MaxValue;
            var blockerFraction = hasBlocker ? blocker.distance / path.Distance : float.MaxValue;
            var enemyFirst = hasEnemy && BoltRules.IsEnemyFirst(enemyFraction, blockerFraction);
            var struck = enemyFirst ? enemy : blocker;
            var pathDistance = enemyFirst ? enemy.distance / flat.magnitude : blocker.distance;
            result = new BoltHit(struck, path.Direction * pathDistance);
            return hasEnemy || hasBlocker;
        }

        private bool TryEnemy(Vector3 origin, Vector3 flatDirection, float distance, out RaycastHit hit)
        {
            var reach = Vector3.up * _data.EnemyReach;
            return Physics.CapsuleCast(
                origin - reach,
                origin + reach,
                _data.BoltRadius,
                flatDirection,
                out hit,
                distance,
                _data.EnemyMask,
                QueryTriggerInteraction.Ignore
            );
        }

        private bool TryBlocker(BoltPath path, Transform shooter, out RaycastHit best)
        {
            var count = Physics.SphereCastNonAlloc(
                path.Origin,
                _data.BoltRadius,
                path.Direction,
                _blockers,
                path.Distance,
                _data.BlockMask,
                QueryTriggerInteraction.Ignore
            );
            best = default;
            var found = false;
            for (var index = 0; index < count; index++)
            {
                var candidate = _blockers[index];
                var isCloser = !found || candidate.distance < best.distance;
                if (isCloser && !candidate.collider.transform.IsChildOf(shooter))
                {
                    best = candidate;
                    found = true;
                }
            }

            return found;
        }
    }
}
