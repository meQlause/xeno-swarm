using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class HollowBehaviour : AlienBehaviour
    {
        private const float ArriveDistance = 0.6f;

        private readonly HearingTuning _tuning;
        private readonly AlienWorld _world;
        private readonly HollowHunt _hunt;
        private Vector3 _home;
        private Vector3 _patrolPoint;
        private float _pauseLeft;
        private bool _hasHome;

        internal HollowBehaviour(HearingTuning tuning, AlienWorld world)
        {
            _tuning = tuning;
            _world = world;
            _hunt = new HollowHunt(tuning);
            _hunt.Shrieked += () => _world.EmitNoise(_hunt.Goal, _tuning.ShriekRadius);
        }

        internal override void Reset()
        {
            _hunt.Reset();
            _hasHome = false;
            TakeAlarm();
        }

        internal override AlienIntent Think(AlienSense sense)
        {
            Settle(sense.Position);
            if (TakeAlarm() || sense.Distance <= _tuning.TouchDistance)
            {
                _hunt.Touch(sense.Position + sense.ToTarget);
            }

            var hasHeard = _world.Noise.TryHear(sense.Position, out var noise);
            _hunt.Tick(sense.DeltaTime, hasHeard, noise);
            return _hunt.Mood switch
            {
                HollowMood.Patrol => Patrol(sense),
                HollowMood.Alerted => AlienIntent.Wait,
                HollowMood.Hunt => Hunt(sense),
                HollowMood.Investigate => Walk(sense, _hunt.Goal, _tuning.InvestigateScale),
                _ => Wander(sense, _hunt.Goal),
            };
        }

        private static AlienIntent Walk(AlienSense sense, Vector3 point, float speedScale)
        {
            var offset = point - sense.Position;
            offset.y = 0f;
            var hasArrived = offset.sqrMagnitude <= ArriveDistance * ArriveDistance;
            return new AlienIntent(hasArrived ? AlienMove.Hold : AlienMove.GoTo, speedScale, AlienStrike.None, point);
        }

        private void Settle(Vector3 position)
        {
            if (!_hasHome)
            {
                _hasHome = true;
                _home = position;
                _patrolPoint = position;
                _pauseLeft = _tuning.PatrolPauseSeconds;
            }
        }

        private AlienIntent Hunt(AlienSense sense)
        {
            var isNear = sense.Distance <= _tuning.TouchDistance;
            var strike = isNear ? AlienStrike.Standard : AlienStrike.None;
            var move = new AlienIntent(AlienMove.GoTo, _tuning.HuntScale, strike, _hunt.Goal);
            return move.Showing(AlienForm.Plain, AlienCue.Scream);
        }

        private AlienIntent Patrol(AlienSense sense) => Wander(sense, _home);

        private AlienIntent Wander(AlienSense sense, Vector3 center)
        {
            var walk = Walk(sense, _patrolPoint, _tuning.PatrolScale);
            _pauseLeft = walk.Move == AlienMove.Hold ? _pauseLeft - sense.DeltaTime : _pauseLeft;
            if (_pauseLeft <= 0f)
            {
                _pauseLeft = _tuning.PatrolPauseSeconds;
                _patrolPoint = _world.RollPoint(center, _tuning.PatrolRadius);
            }

            return walk;
        }
    }
}
