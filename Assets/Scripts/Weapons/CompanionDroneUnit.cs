using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class CompanionDroneUnit : MonoBehaviour
    {
        private const float HoverHeight = 1.6f;
        private const float OrbitSpeedRadians = 2.2f;
        private static readonly Vector3 _visualScale = new Vector3(0.45f, 0.25f, 0.45f);
        private static readonly Color _visualColor = new Color(0.2f, 0.85f, 1f, 1f);

        private HeavyWeaponData _data;
        private BoltPool _bolts;
        private Action<CompanionDroneUnit> _release;
        private Collider[] _hits;
        private Vector3[] _positions;
        private FireTimer _timer;
        private Transform _owner;
        private Transform _visual;
        private float _remaining;
        private float _angle;

        public void Initialize(
            HeavyWeaponData data,
            BoltPool bolts,
            ISpawner spawner,
            Action<CompanionDroneUnit> release
        )
        {
            _data = data;
            _bolts = bolts;
            _release = release;
            var capacity = Math.Max(4, data.Bolt.BlastCapacity);
            _hits = new Collider[capacity];
            _positions = new Vector3[capacity];
            _timer = new FireTimer(Mathf.Max(0.5f, data.Bolt.FireRate));
            if (_visual == null && !ShotBody.TryAttach(data.Look, spawner, transform, out _visual))
            {
                _visual = WeaponFallbackVisual.Create(transform, PrimitiveType.Sphere, _visualScale, _visualColor);
            }
        }

        public void Deploy(Transform owner, float startAngle)
        {
            _owner = owner;
            _angle = startAngle;
            _remaining = _data.DroneDuration;
            transform.position = DroneRules.OrbitPosition(owner.position, _angle, _data.DroneOrbitRadius, HoverHeight);
        }

        public bool Tick(float deltaTime)
        {
            if (_owner == null || _remaining <= 0f)
            {
                _release(this);
                return false;
            }

            _remaining -= deltaTime;
            _angle = DroneRules.AdvanceAngle(_angle, OrbitSpeedRadians, deltaTime);
            transform.position = DroneRules.OrbitPosition(_owner.position, _angle, _data.DroneOrbitRadius, HoverHeight);
            if (_timer.TryFire(deltaTime, true))
            {
                TryShootNearest();
            }

            return true;
        }

        public void Recall()
        {
            _release(this);
        }

        private void TryShootNearest()
        {
            var count = Physics.OverlapSphereNonAlloc(
                transform.position,
                _data.DroneRange,
                _hits,
                _data.Bolt.EnemyMask
            );
            for (var index = 0; index < count; index++)
            {
                _positions[index] = _hits[index].transform.position;
            }

            var targetIndex = DroneRules.NearestTargetIndex(
                transform.position,
                new ReadOnlySpan<Vector3>(_positions, 0, count),
                _data.DroneRange
            );
            if (targetIndex < 0)
            {
                return;
            }

            var aim = _positions[targetIndex] - transform.position;
            aim.y = 0f;
            var direction = aim.sqrMagnitude > Mathf.Epsilon ? aim.normalized : transform.forward;
            transform.rotation = Quaternion.LookRotation(direction);
            _bolts.Launch(transform.position, direction, _owner);
        }
    }
}
