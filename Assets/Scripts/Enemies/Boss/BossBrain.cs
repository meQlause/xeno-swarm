using System;

namespace ALS.Enemies
{
    public class BossBrain
    {
        private readonly BossSettings _settings;
        private float _attackTimer;
        private float _attackClock;
        private float _stompCooldown;
        private bool _nextIsSpit = true;
        private bool _hasStomped;
        private bool _isStopped;

        public BossBrain(BossSettings settings)
        {
            _settings = settings;
            StartAttack(BossAttack.Roar, settings.RoarDuration);
        }

        public event Action StompTelegraphed;
        public event Action Stomped;
        public event Action Spat;
        public event Action Spawned;

        public BossAttack CurrentAttack { get; private set; }

        public bool IsMoving => CurrentAttack == BossAttack.None && !_isStopped;

        public void Stop()
        {
            _isStopped = true;
            CurrentAttack = BossAttack.None;
        }

        public void Tick(float deltaTime, float distanceToPlayer)
        {
            if (_isStopped)
            {
                return;
            }

            _stompCooldown -= deltaTime;
            _attackClock -= deltaTime;
            if (CurrentAttack == BossAttack.None)
            {
                ChooseAttack(distanceToPlayer);
                return;
            }

            _attackTimer -= deltaTime;
            if (_attackTimer <= 0f)
            {
                FinishPhase();
            }
        }

        private void ChooseAttack(float distanceToPlayer)
        {
            if (distanceToPlayer <= _settings.Stomp.Range && _stompCooldown <= 0f)
            {
                _hasStomped = false;
                StartAttack(BossAttack.Stomp, _settings.Stomp.Telegraph);
                StompTelegraphed?.Invoke();
            }
            else if (_attackClock <= 0f)
            {
                StartRangedAttack();
            }
        }

        private void StartRangedAttack()
        {
            _attackClock = _settings.Ranged.Interval;
            if (_nextIsSpit)
            {
                StartAttack(BossAttack.Spit, _settings.Ranged.SpitDuration);
                Spat?.Invoke();
            }
            else
            {
                StartAttack(BossAttack.Spawn, _settings.Ranged.SpawnDuration);
                Spawned?.Invoke();
            }

            _nextIsSpit = !_nextIsSpit;
        }

        private void FinishPhase()
        {
            if (CurrentAttack == BossAttack.Stomp && !_hasStomped)
            {
                _hasStomped = true;
                _stompCooldown = _settings.Stomp.Cooldown;
                _attackTimer = _settings.Stomp.Recovery;
                Stomped?.Invoke();
                return;
            }

            if (CurrentAttack == BossAttack.Roar)
            {
                _attackClock = _settings.Ranged.Interval;
            }

            CurrentAttack = BossAttack.None;
        }

        private void StartAttack(BossAttack attack, float duration)
        {
            CurrentAttack = attack;
            _attackTimer = duration;
        }
    }
}
