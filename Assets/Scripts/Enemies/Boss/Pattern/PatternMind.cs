using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class PatternMind : BossMind
    {
        private readonly BossRig _rig;
        private readonly BossPatternData _pattern;
        private readonly AcidSpitter _spitter;
        private readonly BossStrikes _strikes;
        private readonly BossDash _dash;
        private readonly BossMarkers _warnings;
        private readonly BossMarkers _glow;
        private readonly IRandomSource _random = new UnityRandomSource();
        private readonly List<BossArea> _areas = new List<BossArea>();
        private BossPatternBrain _brain;
        private BossWeakSpot _weakSpot;
        private BossPhases _phases;
        private BossGuard _guard;
        private BossSight _sight;
        private BossMove _live;

        internal PatternMind(BossRig rig, BossPatternData pattern, AcidSpitter spitter)
        {
            _rig = rig;
            _pattern = pattern;
            _spitter = spitter;
            _strikes = new BossStrikes(rig.Context.Targets);
            _dash = new BossDash(rig);
            _warnings = new BossMarkers(pattern.Warning);
            _glow = new BossMarkers(pattern.Exposed);
        }

        internal override BossAttack Attack =>
            _weakSpot.IsOpen && !_brain.IsCommitted ? BossAttack.Exposed : _brain.Attack;

        internal override bool IsMoving => _brain.IsMoving;

        internal override bool CanTurn => !_brain.IsCommitted && _brain.Stage != BossStage.Recovery;

        internal override float SpeedScale => 1f + (_pattern.PhaseSpeedGain * _phases.Index);

        internal override IDamageGuard Guard => _guard;

        internal override void Begin()
        {
            _weakSpot = new BossWeakSpot(_pattern.WeakSpot);
            _guard = new BossGuard(_weakSpot, _rig.Body);
            _phases = new BossPhases(_pattern.PhaseShares);
            _brain = new BossPatternBrain(_pattern.Moves, _pattern.Interval);
            _brain.Telegraphed += Telegraph;
            _brain.Struck += Strike;
            _brain.Settled += Settle;
            _brain.Stagger(BossAttack.Roar, _pattern.OpeningSeconds);
            Quiet();
        }

        internal override void Tick(float deltaTime, Vector3 target, float healthShare)
        {
            _sight = new BossSight(_rig.Body.position, target, _rig.Body.forward);
            _weakSpot.Tick(deltaTime);
            if (_phases.TryAdvance(healthShare))
            {
                EnterPhase();
            }

            var distance = Vector3.ProjectOnPlane(target - _sight.Origin, Vector3.up).magnitude;
            _brain.Tick(deltaTime, distance, healthShare);
            if (_live != null)
            {
                Sustain(deltaTime);
            }

            ShowGlow();
        }

        internal override void Stop()
        {
            _brain.Stop();
            Quiet();
        }

        private void EnterPhase()
        {
            Quiet();
            _weakSpot.EnterPhase(_phases.Index);
            _weakSpot.Open(_pattern.PhaseExposeSeconds);
            _brain.Stagger(_pattern.PhaseAttack, _pattern.PhaseSeconds);
        }

        private void Quiet()
        {
            _live = null;
            _areas.Clear();
            _warnings.Clear();
            _glow.Clear();
        }

        private void Telegraph(BossMove move)
        {
            BossAim.Fill(_areas, move, _sight, _random);
            if (move.Shape == BossShape.Blink)
            {
                _areas.Add(_dash.Landing(_sight, move));
            }

            _warnings.Show(_areas);
        }

        private void Strike(BossMove move)
        {
            _strikes.Begin();
            _warnings.Clear();
            switch (move.Shape)
            {
                case BossShape.Volley:
                    _rig.Fire(_spitter);
                    break;
                case BossShape.Summon:
                    _rig.Signals.Summon(_rig.Body.position, move.SummonKind, move.Count);
                    break;
                case BossShape.Blink:
                    _dash.Jump(_areas[0].Origin, _sight.Target);
                    break;
                case BossShape.Dash:
                case BossShape.Ring:
                    _live = move;
                    _rig.Signals.Stomp();
                    break;
                default:
                    Land(move);
                    break;
            }
        }

        private void Land(BossMove move)
        {
            _strikes.Hit(_areas, move.Damage);
            _rig.Signals.Stomp();
            for (var index = 0; index < _areas.Count; index++)
            {
                if (_areas[index].Shape == BossShape.Circle)
                {
                    _rig.Context.Effects.Stomp.Play(_areas[index].Origin, Quaternion.identity);
                }

                if (move.LeavesPoison)
                {
                    _rig.Signals.Poison(_areas[index].Origin);
                }
            }
        }

        private void Sustain(float deltaTime)
        {
            var area = _areas[0];
            if (_live.Shape == BossShape.Dash)
            {
                _strikes.Hit(_dash.Advance(area, _live.Speed * deltaTime), _live.Damage);
                return;
            }

            _areas[0] = area.WithReach(Mathf.Min(area.Reach + (_live.Speed * deltaTime), _live.Reach));
            _strikes.Hit(_areas[0], _live.Damage);
            _warnings.Show(_areas[0]);
        }

        private void Settle(BossMove move)
        {
            _live = null;
            _warnings.Clear();
            var exposed = move.ExposeSeconds(_strikes.HasHit);
            if (exposed > 0f)
            {
                _weakSpot.Open(exposed);
                _brain.Stagger(BossAttack.Exposed, exposed);
            }
        }

        private void ShowGlow()
        {
            if (_weakSpot.IsOpen)
            {
                var size = new Vector2(0f, _pattern.MarkerRadius);
                _glow.Show(new BossArea(BossShape.Circle, _rig.Body.position, Vector3.forward, size));
            }
            else
            {
                _glow.Clear();
            }
        }
    }
}
