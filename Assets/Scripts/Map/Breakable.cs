using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    public class Breakable : MonoBehaviour
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private BreakableData _data;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private Collider _body;

        private EffectPool _debris;
        private IRandomSource _random;

        public event Action<Breakable> Hit;

        public event Action<Breakable> Broken;

        public event Action<Breakable> Finished;

        public string BreakId => _id;

        public BreakableData Data => _data;

        public Vector3 Position => _body.bounds.center;

        public LootDrop Loot { get; private set; }

        public bool IsFinished { get; private set; }

        public void Bind(EffectPool debris, IRandomSource random)
        {
            _debris = debris;
            _random = random;
            _health.ResetHealth(_data.Health);
            _health.Health.Damaged += OnDamaged;
            _health.Health.Died += OnDied;
        }

        public void Restore()
        {
            IsFinished = true;
            Finished?.Invoke(this);
            gameObject.SetActive(false);
        }

        private void OnDamaged(DamageInfo info)
        {
            if (!_health.Health.IsDead)
            {
                Hit?.Invoke(this);
            }
        }

        private void OnDied()
        {
            Loot = _data.Drops.Roll(_random);
            _debris.Play(Position, Quaternion.identity);
            IsFinished = true;
            Broken?.Invoke(this);
            Finished?.Invoke(this);
            gameObject.SetActive(false);
        }
    }
}
