using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    public class EggSac : MonoBehaviour
    {
        [SerializeField]
        private EggData _data;

        [SerializeField]
        private Breakable _breakable;

        [SerializeField]
        private Transform _model;

        private Transform _player;
        private IRandomSource _random;
        private Fuse _fuse;
        private Vector3 _baseScale;
        private bool _isArmed;

        public event Action<Vector3> Hatched;

        public event Action<Vector3> CrawlerReleased;

        public void Bind(Transform player, IRandomSource random)
        {
            _player = player;
            _random = random;
            _fuse = new Fuse(_data.HatchSeconds);
            enabled = true;
        }

        private void Awake()
        {
            _baseScale = _model.localScale;
            enabled = false;
        }

        private void Update()
        {
            if (!_isArmed && PropRules.IsWithin(transform.position, _player.position, _data.TriggerRadius))
            {
                _isArmed = true;
                _fuse.Arm();
            }

            if (_isArmed)
            {
                var wave = Mathf.Sin(Time.time * _data.PulseSpeed);
                _model.localScale = _baseScale * (1f + (wave * _data.PulseScale));
            }

            if (_fuse.Tick(Time.deltaTime))
            {
                Hatch();
            }
        }

        private void Hatch()
        {
            var center = _breakable.Position;
            var count = LootRoller.Between(_random, _data.CrawlersMinimum, _data.CrawlersMaximum);
            Hatched?.Invoke(center);
            for (var index = 0; index < count; index++)
            {
                var angle = index * Mathf.PI * 2f / count;
                var offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * _data.SpawnRadius;
                CrawlerReleased?.Invoke(center + offset);
            }

            _breakable.Restore();
        }
    }
}
