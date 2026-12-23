using System.Collections.Generic;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public sealed class StepNoise
    {
        private const float LingerSeconds = 0.15f;

        private readonly HearingTuning _tuning;
        private readonly NoiseBoard _board;
        private readonly List<Vector3> _last = new List<Vector3>();
        private float _timer;

        public StepNoise(HearingTuning tuning, NoiseBoard board)
        {
            _tuning = tuning;
            _board = board;
        }

        public float Radius(float speed) => speed <= _tuning.QuietSpeed ? _tuning.QuietRadius : _tuning.StepRadius;

        public void Tick(float deltaTime, ITargetSource walkers)
        {
            _timer += deltaTime;
            if (_timer < LingerSeconds)
            {
                return;
            }

            for (var index = 0; index < walkers.Count; index++)
            {
                Listen(index, walkers.PositionAt(index));
            }

            _timer = 0f;
        }

        private void Listen(int walker, Vector3 position)
        {
            if (walker == _last.Count)
            {
                _last.Add(position);
            }

            var travel = position - _last[walker];
            travel.y = 0f;
            _last[walker] = position;
            _board.Emit(position, Radius(travel.magnitude / _timer), LingerSeconds);
        }
    }
}
