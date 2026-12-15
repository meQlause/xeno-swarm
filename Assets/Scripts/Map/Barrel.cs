using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    public class Barrel : MonoBehaviour
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private PropData _data;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private Collider _body;

        [SerializeField]
        private Transform _center;

        [SerializeField]
        private GameObject _model;

        private BarrelContext _context;
        private Fuse _fuse;
        private Collider[] _hits;
        private PropAuthority _authority;

        public event Action<Vector3> Exploded;

        public string BarrelId => _id ?? string.Empty;

        public void SetAuthority(PropAuthority authority)
        {
            _authority = authority;
        }

        public void Detonate()
        {
            if (!gameObject.activeSelf)
            {
                return;
            }

            var info = new DamageInfo(_data.Health, false, _center.position, Vector3.zero);
            _health.ReceiveDamage(info.WithKind(DamageKind.Fire));
        }

        public void Restore()
        {
            gameObject.SetActive(false);
        }

        public void Bind(BarrelContext context)
        {
            _context = context;
            _fuse = new Fuse(_data.ChainDelaySeconds);
            _hits = new Collider[_data.BlastCapacity];
            _health.ResetHealth(_data.Health);
            _health.Health.Died += OnDied;
        }

        private static DamageInfo BlastInfo(int amount, Vector3 center, Vector3 target)
        {
            var direction = target - center;
            direction.y = 0f;
            return new DamageInfo(amount, false, target, direction.normalized).WithKind(DamageKind.Fire);
        }

        private void Update()
        {
            if (_fuse.Tick(Time.deltaTime))
            {
                Explode();
            }
        }

        private void OnDied()
        {
            _model.SetActive(false);
            _body.enabled = false;
            _fuse.Arm();
        }

        private void Explode()
        {
            var center = _center.position;
            _context.Effects.Play(center, Quaternion.identity);
            ChainBarrels(center);
            if (PropRules.BlastsEnemies(_authority))
            {
                HurtEnemies(center);
                HurtBreakables(center);
            }

            if (PropRules.BlastsPlayers(_authority))
            {
                HurtPlayer(center);
            }

            Exploded?.Invoke(center);
            gameObject.SetActive(false);
        }

        private void HurtEnemies(Vector3 center)
        {
            var count = Physics.OverlapSphereNonAlloc(center, _data.BlastRadius, _hits, _data.EnemyMask);
            for (var index = 0; index < count; index++)
            {
                if (_hits[index].TryGetComponent<IDamageable>(out var target))
                {
                    target.ReceiveDamage(BlastInfo(_data.EnemyDamage, center, _hits[index].transform.position));
                }

                if (_hits[index].TryGetComponent<IStatusTarget>(out var statusTarget))
                {
                    statusTarget.ApplyElement(DamageKind.Fire, 1f);
                }
            }
        }

        private void ChainBarrels(Vector3 center)
        {
            var count = Physics.OverlapSphereNonAlloc(center, _data.BlastRadius, _hits, _data.PropMask);
            for (var index = 0; index < count; index++)
            {
                if (_hits[index].TryGetComponent<Barrel>(out var other))
                {
                    other._health.ReceiveDamage(BlastInfo(_data.EnemyDamage, center, other.transform.position));
                }
            }
        }

        private void HurtBreakables(Vector3 center)
        {
            var count = Physics.OverlapSphereNonAlloc(center, _data.BlastRadius, _hits, _data.BreakableMask);
            for (var index = 0; index < count; index++)
            {
                var isBarrel = _hits[index].TryGetComponent<Barrel>(out _);
                if (!isBarrel && _hits[index].TryGetComponent<IDamageable>(out var target))
                {
                    target.ReceiveDamage(BlastInfo(_data.EnemyDamage, center, _hits[index].transform.position));
                }
            }
        }

        private void HurtPlayer(Vector3 center)
        {
            var player = _context.Player.position;
            if (PropRules.IsWithin(center, player, _data.BlastRadius))
            {
                _context.Victim.ReceiveDamage(BlastInfo(_data.PlayerDamage, center, player));
            }
        }
    }
}
