using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct BoltGround
    {
        private readonly LayerMask _mask;
        private readonly float _rise;
        private readonly float _range;

        public BoltGround(LayerMask mask, float rise, float range)
        {
            _mask = mask;
            _rise = rise;
            _range = range;
        }

        public float Height(Vector3 position, float fallbackHeight)
        {
            var start = position + (Vector3.up * _rise);
            var hasGround = Physics.Raycast(
                start,
                Vector3.down,
                out var hit,
                _range,
                _mask,
                QueryTriggerInteraction.Ignore
            );
            return hasGround ? hit.point.y : fallbackHeight;
        }
    }
}
