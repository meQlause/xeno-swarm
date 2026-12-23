using System.Collections.Generic;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class StrikeSweep
    {
        private readonly StrikeStage _stage;
        private readonly List<BossArea> _areas = new List<BossArea>();
        private StrikeLook _look;
        private float _elapsed;
        private int _next;
        private bool _isRunning;

        internal StrikeSweep(StrikeStage stage)
        {
            _stage = stage;
        }

        internal void Begin(StrikeLook look, List<BossArea> areas)
        {
            _look = look;
            _areas.Clear();
            _areas.AddRange(areas);
            _elapsed = 0f;
            _next = 0;
            _isRunning = areas.Count > 0;
            for (var index = 0; index < areas.Count; index++)
            {
                var facing = Quaternion.LookRotation(areas[index].Heading);
                _stage.Burst(look.Flourish, areas[index].Origin, facing);
            }

            Tick(0f);
        }

        internal void Stop() => _isRunning = false;

        internal void Tick(float deltaTime)
        {
            if (!_isRunning)
            {
                return;
            }

            _elapsed += deltaTime;
            var share = _look.SweepSeconds > 0f ? Mathf.Clamp01(_elapsed / _look.SweepSeconds) : 1f;
            var goal = Mathf.CeilToInt(share * AreaBrush.MaxPoints);
            for (var index = 0; index < _areas.Count; index++)
            {
                Paint(_areas[index], goal);
            }

            _next = goal;
            _isRunning = share < 1f;
        }

        private void Paint(BossArea area, int goal)
        {
            var count = AreaBrush.CountFor(area, _look.Spacing);
            var last = count * goal / AreaBrush.MaxPoints;
            for (var index = count * _next / AreaBrush.MaxPoints; index < last; index++)
            {
                var pose = AreaBrush.PoseAt(area, index, count);
                _stage.Burst(_look.Strike, pose.position, pose.rotation);
            }
        }
    }
}
