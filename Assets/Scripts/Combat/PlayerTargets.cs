using System;
using System.Collections.Generic;
using ALS.Core;
using UnityEngine;

namespace ALS.Combat
{
    public class PlayerTargets : ITargetSource
    {
        private readonly List<PlayerTarget> _targets = new List<PlayerTarget>();

        public event Action<int> CountChanged;

        public int Count => _targets.Count;

        public Vector3 PositionAt(int index) => _targets[index].Position;

        public PlayerTarget TargetAt(int index) => _targets[index];

        public void Add(Transform body)
        {
            _targets.Add(new PlayerTarget(body, body.GetComponent<IDamageable>(), body.GetComponent<IMeleeReach>()));
            CountChanged?.Invoke(_targets.Count);
        }

        public void Remove(Transform body)
        {
            var index = _targets.FindIndex(target => target.Body == body);
            if (index >= 0)
            {
                _targets.RemoveAt(index);
                CountChanged?.Invoke(_targets.Count);
            }
        }

        public bool TryGetNearest(Vector3 origin, out PlayerTarget target)
        {
            var index = NearestRule.Index(origin, this);
            target = index == NearestRule.NoTarget ? default : _targets[index];
            return index != NearestRule.NoTarget;
        }
    }
}
