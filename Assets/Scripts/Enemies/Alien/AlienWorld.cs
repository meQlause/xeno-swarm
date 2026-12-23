using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public sealed class AlienWorld
    {
        private const int TellCapacity = 8;
        private const int CloudCapacity = 24;
        private const float NoiseSeconds = 0.2f;

        private readonly AlienTuning _tuning;
        private readonly PlayerTargets _targets;
        private readonly IRandomSource _random;
        private readonly StepNoise _steps;
        private readonly PoisonField _poison;
        private readonly TimedEffects _tells;
        private readonly TimedEffects _clouds;

        public AlienWorld(AlienTuning tuning, PlayerTargets targets, IRandomSource random, AlienAssets assets)
        {
            _tuning = tuning;
            Stage = new StrikeStage(assets.Spawner);
            _targets = targets;
            _random = random;
            _steps = new StepNoise(tuning.Hollow, Noise);
            _poison = new PoisonField(tuning.Sporeling);
            _tells = new TimedEffects(assets.Tell, assets.Spawner, TellCapacity);
            _clouds = new TimedEffects(tuning.Sporeling.Cloud, assets.Spawner, CloudCapacity);
        }

        public event Action<Vector3> AmbushTold;

        public StrikeStage Stage { get; }

        public NoiseBoard Noise { get; } = new NoiseBoard();

        public HearingTuning Hearing => _tuning.Hollow;

        public void EmitNoise(Vector3 point, float radius) => Noise.Emit(point, radius, NoiseSeconds);

        public void LeaveRemains(StoryEnemyKind kind, Vector3 position, bool isHarmful)
        {
            if (kind != StoryEnemyKind.Sporeling)
            {
                return;
            }

            ShowCloud(position);
            if (isHarmful)
            {
                _poison.Release(position);
            }
        }

        public void Tick(float deltaTime)
        {
            Noise.Tick(deltaTime);
            _steps.Tick(deltaTime, _targets);
            if (_poison.Tick(deltaTime))
            {
                Sting();
            }

            _tells.Tick(deltaTime);
            _clouds.Tick(deltaTime);
        }

        public void Clear()
        {
            _poison.Clear();
            _tells.Clear();
            _clouds.Clear();
        }

        internal void TellAmbush(Vector3 position, float seconds)
        {
            _tells.Show(position, 1f, seconds);
            AmbushTold?.Invoke(position);
        }

        internal Vector3 RollPoint(Vector3 center, float radius)
        {
            var angle = _random.NextValue() * Mathf.PI * 2f;
            var reach = _random.NextValue() * radius;
            return center + new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach);
        }

        private void Sting()
        {
            for (var index = 0; index < _targets.Count; index++)
            {
                var target = _targets.TargetAt(index);
                if (_poison.Covers(target.Position))
                {
                    var sting = new DamageInfo(_tuning.Sporeling.Damage, false, target.Position, Vector3.zero);
                    target.Victim.ReceiveDamage(sting.WithKind(DamageKind.Acid));
                }
            }
        }

        private void ShowCloud(Vector3 position)
        {
            if (_tuning.Sporeling.Cloud != null)
            {
                _clouds.Show(position, _tuning.Sporeling.CloudScale, _tuning.Sporeling.Seconds);
            }
        }
    }
}
