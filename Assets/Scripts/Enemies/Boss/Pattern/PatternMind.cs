using System;
using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class PatternMind : BossMind
    {
        private readonly BossPatternData _pattern;
        private readonly BossStrikes _strikes;
        private readonly BossDash _dash;
        private readonly IRandomSource _random = new UnityRandomSource();
        private readonly List<BossArea> _areas = new List<BossArea>();
        private BossPatternBrain _brain;
        private BossWeakSpot _weakSpot;
        private BossPhases _phases;
        private BossGuard _guard;
        private BossSight _sight;
        private BossMove _live;
        private float _shownExposure;

        internal PatternMind(BossRig rig, BossPatternData pattern, AcidSpitter spitter)
            : base(rig, spitter)
        {
            _pattern = pattern;
            _strikes = new BossStrikes(rig.Context.Targets);
            _dash = new BossDash(rig);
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
            _guard = new BossGuard(_weakSpot, Rig.Body);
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
            _sight = new BossSight(Rig.Body.position, target, Rig.Body.forward);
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

            ShowExposure();
        }

        internal override void Stop()
        {
            _brain.Stop();
            Quiet();
        }

        private static BossCueKind KindOf(BossMove move)
        {
            return move.Shape == BossShape.Volley ? BossCueKind.Volley : BossCueKind.Strike;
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
            _shownExposure = 0f;
            Rig.Signals.Cue(new BossCue(BossCueKind.Quiet, 0, 0f, 0f));
        }

        private void Telegraph(BossMove move)
        {
            BossAim.Fill(_areas, move, _sight, _random);
            if (move.Shape == BossShape.Blink)
            {
                _areas.Add(_dash.Landing(_sight, move));
            }

            Cue(BossCueKind.Telegraph, move, move.Timing.Telegraph);
        }

        private void Strike(BossMove move)
        {
            _strikes.Begin();
            Cue(KindOf(move), move, move.Timing.Strike);
            switch (move.Shape)
            {
                case BossShape.Volley:
                    Volley();
                    break;
                case BossShape.Summon:
                    Rig.Signals.Summon(Rig.Body.position, move.SummonKind, move.Count);
                    break;
                case BossShape.Blink:
                    _dash.Jump(_areas[0].Origin, _sight.Target);
                    break;
                case BossShape.Dash:
                case BossShape.Ring:
                    _live = move;
                    Rig.Signals.Stomp();
                    break;
                default:
                    Land(move);
                    break;
            }
        }

        private void Land(BossMove move)
        {
            _strikes.Hit(_areas, move.Damage);
            Rig.Signals.Stomp();
            for (var index = 0; move.LeavesPoison && index < _areas.Count; index++)
            {
                Rig.Signals.Poison(_areas[index].Origin);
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
        }

        private void Settle(BossMove move)
        {
            _live = null;
            Cue(BossCueKind.Settle, move, 0f);
            var exposed = move.ExposeSeconds(_strikes.HasHit);
            if (exposed > 0f)
            {
                _weakSpot.Open(exposed);
                _brain.Stagger(BossAttack.Exposed, exposed);
            }
        }

        private void Cue(BossCueKind kind, BossMove move, float seconds)
        {
            var look = Array.IndexOf(_pattern.Moves, move);
            Rig.Signals.Cue(new BossCue(kind, (look, seconds, move.Speed), _areas));
        }

        private void ShowExposure()
        {
            if (_weakSpot.IsOpen && _weakSpot.OpenLeft > _shownExposure)
            {
                Rig.Signals.Cue(new BossCue(BossCueKind.Expose, 0, _weakSpot.OpenLeft, 0f));
            }

            _shownExposure = _weakSpot.OpenLeft;
        }
    }
}
