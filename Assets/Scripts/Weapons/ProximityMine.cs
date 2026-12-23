using System;
using UnityEngine;

namespace ALS.Weapons
{
    public class ProximityMine : MonoBehaviour
    {
        private const float ArmDelaySeconds = 0.3f;
        private static readonly Vector3 _visualScale = new Vector3(0.45f, 0.08f, 0.45f);
        private static readonly Color _visualColor = new Color(1f, 0.25f, 0.15f, 1f);

        private HeavyWeaponData _data;
        private FireContext _context;
        private BoltBlast _blast;
        private Collider[] _hits;
        private Action<ProximityMine> _release;
        private Transform _visual;
        private float _damageBonus;

        public float Age { get; private set; }

        public void Initialize(HeavyWeaponData data, FireContext context, Action<ProximityMine> release)
        {
            _data = data;
            _context = context;
            _blast = new BoltBlast(data.Bolt, context.Services.Rules);
            _hits = new Collider[Math.Max(4, data.Bolt.BlastCapacity)];
            _release = release;
            if (_visual == null && !ShotBody.TryAttach(data.Look, context.Spawner, transform, out _visual))
            {
                _visual = WeaponFallbackVisual.Create(transform, PrimitiveType.Cylinder, _visualScale, _visualColor);
            }
        }

        public void Arm(Vector3 position, float damageBonus)
        {
            transform.position = position;
            Age = 0f;
            _damageBonus = damageBonus;
        }

        public bool Tick(float deltaTime)
        {
            Age += deltaTime;
            if (Age < ArmDelaySeconds)
            {
                return false;
            }

            var radius = _data.MineTriggerRadius;
            var count = Physics.OverlapSphereNonAlloc(transform.position, radius, _hits, _data.Bolt.EnemyMask);
            for (var index = 0; index < count; index++)
            {
                if (MineFieldRules.IsTriggered(transform.position, _hits[index].transform.position, radius))
                {
                    Detonate();
                    return true;
                }
            }

            return false;
        }

        public void Detonate()
        {
            _blast.Detonate(transform.position, _damageBonus);
            _context.Effects.Blast.Play(transform.position, Quaternion.identity);
            _release(this);
        }
    }
}
