using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Progression
{
    public class XpOrbField : MonoBehaviour
    {
        [SerializeField]
        private ProgressionData _data;

        [SerializeField]
        private GameObject _orbPrefab;

        private OrbLedger _ledger;
        private GameObject[] _orbs;
        private ExperienceTracker _tracker;
        private StatModifiers _stats;
        private ITargetSource _players;
        private ISpawner _spawner;

        public event Action<Vector3> Collected;

        public void Bind(ExperienceTracker tracker, StatModifiers stats, ITargetSource players, ISpawner spawner)
        {
            _tracker = tracker;
            _stats = stats;
            _players = players;
            _spawner = spawner;
            _ledger = new OrbLedger(_data.OrbCap);
            _orbs = new GameObject[_data.OrbCap];
        }

        public void Drop(Vector3 position)
        {
            if (!enabled)
            {
                return;
            }

            var slot = _ledger.Add(_data.OrbValue);
            if (_orbs[slot] == null)
            {
                _orbs[slot] = _spawner.Spawn(_orbPrefab);
            }

            _orbs[slot].transform.position = new Vector3(position.x, _data.OrbHeight, position.z);
            _orbs[slot].SetActive(true);
        }

        public void Clear()
        {
            for (var slot = 0; slot < _ledger.Capacity; slot++)
            {
                if (_ledger.IsActive(slot))
                {
                    _orbs[slot].SetActive(false);
                }
            }

            _ledger.Clear();
        }

        private void Update()
        {
            if (_players == null || _players.Count == 0)
            {
                return;
            }

            var radius = _data.PickupRadius * (1f + _stats.PickupRadiusBonus);
            for (var slot = 0; slot < _ledger.Capacity; slot++)
            {
                if (_ledger.IsActive(slot))
                {
                    Pull(slot, radius);
                }
            }
        }

        private void Pull(int slot, float radius)
        {
            var orb = _orbs[slot].transform;
            var target = _players.PositionAt(NearestRule.Index(orb.position, _players));
            target.y = _data.OrbHeight;
            var distance = Vector3.Distance(orb.position, target);
            if (distance <= _data.ContactDistance)
            {
                _orbs[slot].SetActive(false);
                Collected?.Invoke(orb.position);
                _tracker.Add(_ledger.Remove(slot));
            }
            else if (distance <= radius)
            {
                orb.position = Vector3.MoveTowards(orb.position, target, _data.PullSpeed * Time.deltaTime);
            }
        }
    }
}
