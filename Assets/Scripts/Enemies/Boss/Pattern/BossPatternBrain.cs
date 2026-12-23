using System;

namespace ALS.Enemies
{
    public sealed class BossPatternBrain
    {
        private readonly BossMove[] _moves;
        private readonly float[] _cooldowns;
        private readonly float _interval;
        private BossMove _current;
        private float _stageTimer;
        private float _gapTimer;
        private bool _isStopped;

        public BossPatternBrain(BossMove[] moves, float interval)
        {
            _moves = moves;
            _interval = interval;
            _cooldowns = new float[moves.Length];
        }

        public event Action<BossMove> Telegraphed;

        public event Action<BossMove> Struck;

        public event Action<BossMove> Settled;

        public BossStage Stage { get; private set; }

        public BossAttack Attack { get; private set; }

        public bool IsCommitted => Stage == BossStage.Telegraph || Stage == BossStage.Strike;

        public bool IsMoving => Stage == BossStage.Rest && !_isStopped;

        public void Stop()
        {
            _isStopped = true;
            Rest(0f);
        }

        public void Stagger(BossAttack attack, float seconds)
        {
            _current = null;
            Enter(BossStage.Recovery, attack, seconds);
        }

        public void Tick(float deltaTime, float distance, float healthShare)
        {
            if (_isStopped)
            {
                return;
            }

            for (var index = 0; index < _cooldowns.Length; index++)
            {
                _cooldowns[index] -= deltaTime;
            }

            if (Stage == BossStage.Rest)
            {
                _gapTimer -= deltaTime;
                TryBegin(distance, healthShare);
                return;
            }

            _stageTimer -= deltaTime;
            if (_stageTimer <= 0f)
            {
                Advance();
            }
        }

        private void TryBegin(float distance, float healthShare)
        {
            var next = _gapTimer <= 0f ? FindReady(distance, healthShare) : -1;
            if (next < 0)
            {
                return;
            }

            _current = _moves[next];
            _cooldowns[next] = _current.Timing.Cooldown;
            Enter(BossStage.Telegraph, _current.WindUp, _current.Timing.Telegraph);
            Telegraphed?.Invoke(_current);
        }

        private int FindReady(float distance, float healthShare)
        {
            var best = -1;
            for (var index = 0; index < _moves.Length; index++)
            {
                var isReady = _cooldowns[index] <= 0f && _moves[index].Gate.IsOpen(distance, healthShare);
                if (isReady && (best < 0 || _cooldowns[index] < _cooldowns[best]))
                {
                    best = index;
                }
            }

            return best;
        }

        private void Advance()
        {
            var move = _current;
            if (Stage == BossStage.Telegraph)
            {
                Enter(BossStage.Strike, move.Strike, move.Timing.Strike);
                Struck?.Invoke(move);
            }
            else if (Stage == BossStage.Strike)
            {
                Enter(BossStage.Recovery, move.Strike, move.Timing.Recovery);
                Settled?.Invoke(move);
            }
            else
            {
                Rest(move != null && move.Chains ? 0f : _interval);
            }
        }

        private void Rest(float gap)
        {
            _current = null;
            _gapTimer = gap;
            Enter(BossStage.Rest, BossAttack.None, 0f);
        }

        private void Enter(BossStage stage, BossAttack attack, float seconds)
        {
            Stage = stage;
            Attack = attack;
            _stageTimer = seconds;
        }
    }
}
