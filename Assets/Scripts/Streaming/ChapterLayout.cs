using System;
using System.Collections.Generic;
using UnityEngine;

namespace ALS.Streaming
{
    [CreateAssetMenu(menuName = "ALS/Streaming/Chapter Layout", fileName = "ChapterLayout")]
    public class ChapterLayout : ScriptableObject
    {
        [SerializeField]
        private List<StreamingArea> _areas = new List<StreamingArea>();

        [SerializeField]
        [Min(0)]
        private int _behind = 1;

        [SerializeField]
        [Min(0)]
        private int _ahead = 1;

        [SerializeField]
        [Min(0f)]
        private float _fadeSeconds = 0.4f;

        [SerializeField]
        [Min(0f)]
        private float _holdSeconds = 0.3f;

        [SerializeField]
        [Min(0.1f)]
        private float _retryDelaySeconds = 2f;

        [SerializeField]
        [Min(1)]
        private int _maxLoadTries = 3;

        public int Count => _areas.Count;

        public int Behind => _behind;

        public int Ahead => _ahead;

        public float FadeSeconds => _fadeSeconds;

        public float HoldSeconds => _holdSeconds;

        public float RetryDelaySeconds => _retryDelaySeconds;

        public int MaxLoadTries => _maxLoadTries;

        public StreamingArea Area(int index)
        {
            return _areas[index];
        }

        public void SetAreas(IEnumerable<StreamingArea> areas)
        {
            _areas = new List<StreamingArea>(areas);
        }

        public int AreaAt(Vector3 position, int current)
        {
            var best = current;
            var bestDistance = current >= 0 ? _areas[current].SqrDistanceTo(position) : float.MaxValue;
            for (var index = 0; index < _areas.Count; index++)
            {
                var distance = _areas[index].SqrDistanceTo(position);
                if (distance < bestDistance)
                {
                    best = index;
                    bestDistance = distance;
                }
            }

            return best;
        }

        public int AreaOfCheckpoint(string checkpointId)
        {
            for (var index = 0; index < _areas.Count; index++)
            {
                if (Array.IndexOf(_areas[index].CheckpointIds, checkpointId) >= 0)
                {
                    return index;
                }
            }

            return -1;
        }
    }
}
