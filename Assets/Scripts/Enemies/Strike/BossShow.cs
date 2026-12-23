using System.Collections.Generic;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class BossShow
    {
        private const float WarningLift = 0.09f;
        private const float FillLift = 0.12f;
        private const float RingStep = 1.4f;

        private readonly StrikeStage _stage;
        private readonly Transform _body;
        private readonly StrikeSweep _sweep;
        private readonly RingFront _front = new RingFront();
        private readonly BossMarkers _warnings = new BossMarkers(WarningLift);
        private readonly BossMarkers _fills = new BossMarkers(FillLift);
        private readonly ExposedGlow _glow = new ExposedGlow(new BossMarkers(WarningLift));
        private readonly List<BossArea> _areas = new List<BossArea>();
        private BossCue _cue;
        private StrikeLook _look;
        private float _elapsed;
        private float _nextRing;
        private int _tellIndex;

        internal BossShow(StrikeStage stage, Transform body)
        {
            _stage = stage;
            _body = body;
            _sweep = new StrikeSweep(stage);
        }

        internal void Dress(Material exposed, float radius)
        {
            Clear();
            _glow.Dress(exposed, radius);
        }

        internal void Play(BossCue cue, StrikeLook look)
        {
            if (cue.Kind == BossCueKind.Expose)
            {
                _glow.Open(cue.Seconds);
                return;
            }

            Rest();
            if (look == null || cue.Kind == BossCueKind.Quiet || cue.Kind == BossCueKind.Settle)
            {
                return;
            }

            _cue = cue;
            _look = look;
            _areas.AddRange(cue.Areas);
            if (cue.Kind == BossCueKind.Telegraph)
            {
                Announce();
            }
            else
            {
                Strike();
            }
        }

        internal void Clear()
        {
            Rest();
            _sweep.Stop();
            _glow.Close();
        }

        internal void Tick(float deltaTime)
        {
            _sweep.Tick(deltaTime);
            _glow.Tick(deltaTime, _body.position);
            if (_look == null)
            {
                return;
            }

            _elapsed += deltaTime;
            if (_cue.Kind == BossCueKind.Telegraph)
            {
                Gather(deltaTime);
            }
            else if (_elapsed <= _cue.Seconds)
            {
                Sustain(deltaTime);
            }
        }

        private void Rest()
        {
            _look = null;
            _elapsed = 0f;
            _nextRing = 0f;
            _areas.Clear();
            _warnings.Clear();
            _fills.Clear();
            _front.Hide();
        }

        private void Announce()
        {
            var pose = _look.GatherPose(_body);
            _stage.Sound(_look.WindUpSound, pose.position);
            _stage.Burst(_look.Gather, pose.position, pose.rotation);
            if (_areas.Count > 0 && _areas[0].Shape == BossShape.Ring)
            {
                _front.Show(_areas[0], _look.Warning);
                return;
            }

            _warnings.Show(_areas, _look.Warning, 1f);
        }

        private void Strike()
        {
            var pose = _look.StrikePose(_body);
            _stage.Sound(_look.StrikeSound, _areas.Count > 0 ? _areas[0].Origin : pose.position);
            if (_areas.Count == 0)
            {
                _stage.Burst(_look.Strike, pose.position, pose.rotation);
            }
            else if (_areas[0].Shape != BossShape.Ring && _areas[0].Shape != BossShape.Dash)
            {
                _sweep.Begin(_look, _areas);
            }
        }

        private void Gather(float deltaTime)
        {
            _stage.Flow(_look.Gather, _look.GatherPose(_body), deltaTime);
            if (_areas.Count == 0 || _areas[0].Shape == BossShape.Ring)
            {
                return;
            }

            var share = Mathf.Clamp01(_elapsed / _cue.Seconds);
            _fills.Show(_areas, _look.Fill, share);
            _tellIndex++;
            var area = _areas[_tellIndex % _areas.Count];
            var count = AreaBrush.CountFor(area, _look.Spacing);
            var spot = (_tellIndex / _areas.Count) % count;
            _stage.Flow(_look.Tell, AreaBrush.PoseAt(area, spot, count), deltaTime);
        }

        private void Sustain(float deltaTime)
        {
            if (_areas.Count == 0)
            {
                return;
            }

            var area = _areas[0];
            if (area.Shape == BossShape.Dash)
            {
                _stage.Flow(_look.Wake, new Pose(_body.position, _body.rotation), deltaTime);
            }
            else if (area.Shape == BossShape.Ring)
            {
                Spread(area.WithReach(area.Reach + (_cue.Speed * _elapsed)));
            }
        }

        private void Spread(BossArea ring)
        {
            _front.Show(ring, _look.Warning);
            if (ring.Reach < _nextRing)
            {
                return;
            }

            _nextRing = ring.Reach + RingStep;
            var count = AreaBrush.CountFor(ring, _look.Spacing);
            for (var index = 0; index < count; index++)
            {
                var pose = AreaBrush.PoseAt(ring, index, count);
                _stage.Burst(_look.Strike, pose.position, pose.rotation);
            }
        }
    }
}
