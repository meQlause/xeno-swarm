using System;
using ALS.Combat;
using UnityEngine;

namespace ALS.Critters
{
    public class ScavengerCritter : CritterBase, IDamageable
    {
        private const float DefaultFleeRadius = 7f;
        private const float DefaultCalmSeconds = 3f;
        private const float DefaultTurnSharpness = 10f;

        [SerializeField]
        private int _scrapAmount = ScavengerRules.DefaultScrap;

        [SerializeField]
        private float _fleeSpeed = ScavengerRules.DefaultFleeSpeed;

        [SerializeField]
        private float _catchRadius = ScavengerRules.DefaultCatchRadius;

        [SerializeField]
        private float _timeoutSeconds = ScavengerRules.DefaultTimeoutSeconds;

        [SerializeField]
        private CritterAnimDriver _anim;

        private ScavengerRules _rules;
        private FleeTimer _flee;

        public event Action<Vector3, int> ScrapDropped;

        public void ReceiveDamage(DamageInfo info)
        {
            EnsureInitialized();
            DropAndDisable(_rules.DropOnHit());
        }

        protected override void Begin()
        {
            EnsureInitialized();
        }

        protected override void Tick(float deltaTime)
        {
            EnsureInitialized();
            _rules.Tick(deltaTime);
            if (_rules.IsExpired)
            {
                gameObject.SetActive(false);
                return;
            }

            if (Player != null && _rules.TryCatch(transform.position, Player.position))
            {
                DropAndDisable(_rules.ScrapAmount);
                return;
            }

            UpdateMovement(deltaTime);
        }

        private void EnsureInitialized()
        {
            if (_rules != null)
            {
                return;
            }

            _rules = new ScavengerRules(_scrapAmount, _fleeSpeed, _catchRadius, _timeoutSeconds);
            _flee = new FleeTimer(Data != null ? Data.CalmSeconds : DefaultCalmSeconds);
            if (_anim == null)
            {
                _anim = GetComponentInChildren<CritterAnimDriver>();
            }
        }

        private void UpdateMovement(float deltaTime)
        {
            var position = transform.position;
            var radius = Data != null ? Data.FleeRadius : DefaultFleeRadius;
            var threatened = Player != null && CritterRules.IsThreatened(position, Player.position, radius);
            _flee.Tick(deltaTime, threatened);
            if (_flee.IsFleeing && Player != null)
            {
                Move(CritterRules.FleeDirection(position, Player.position), _rules.FleeSpeed, deltaTime);
                _anim?.Apply(_rules.FleeSpeed, true, false);
                return;
            }

            _anim?.Apply(0f, false, false);
        }

        private void Move(Vector3 direction, float speed, float deltaTime)
        {
            transform.position += direction * (speed * deltaTime);
            var look = Quaternion.LookRotation(direction);
            var sharpness = Data != null ? Data.TurnSharpness : DefaultTurnSharpness;
            var blend = 1f - Mathf.Exp(-sharpness * deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, blend);
        }

        private void DropAndDisable(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            ScrapDropped?.Invoke(transform.position, amount);
            gameObject.SetActive(false);
        }
    }
}
