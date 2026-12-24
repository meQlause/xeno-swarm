using ALS.Combat;
using ALS.Core;
using ALS.Player;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public sealed class ChapterEnvironment
    {
        private readonly PlayerController _player;
        private readonly IDamageable _damageable;
        private readonly ChapterDevice[] _devices;
        private readonly ChapterWater[] _water;
        private readonly ChapterPursuit[] _pursuits;
        private float _exposure;

        public ChapterEnvironment(Transform map, PlayerController player)
        {
            _player = player;
            _damageable = player.GetComponent<IDamageable>();
            _devices = map.GetComponentsInChildren<ChapterDevice>(true);
            _water = map.GetComponentsInChildren<ChapterWater>(true);
            _pursuits = map.GetComponentsInChildren<ChapterPursuit>(true);
        }

        public void Bind(ChapterSaver saver, BannerView banner)
        {
            foreach (var pursuit in _pursuits)
            {
                pursuit.Bind(saver.Progress, saver.Track);
                pursuit.Resumed += banner.Show;
            }

            foreach (var device in _devices)
            {
                device.Bind(saver.Progress, banner);
            }
        }

        public void Reset()
        {
            _exposure = 0f;
            foreach (var pursuit in _pursuits)
            {
                pursuit.ResetPursuit();
            }
        }

        public void Tick(Vector3 position, float seconds)
        {
            foreach (var device in _devices)
            {
                device.Tick(position);
            }

            foreach (var pursuit in _pursuits)
            {
                pursuit.Tick(position, seconds, _damageable);
            }

            var speed = 1f;
            var damage = 0;
            foreach (var body in _water)
            {
                if (body.IsSubmerged(position))
                {
                    speed = Mathf.Min(speed, body.Speed);
                    damage = Mathf.Max(damage, body.DamagePerSecond);
                }
            }

            _player.EnvironmentSpeed = speed;
            TickExposure(position, damage, seconds);
        }

        private void TickExposure(Vector3 position, int damage, float seconds)
        {
            _exposure = damage == 0 ? 0f : _exposure + seconds;
            if (_exposure >= 1f)
            {
                _exposure -= 1f;
                var hit = new DamageInfo(damage, false, position, Vector3.zero).WithKind(DamageKind.Acid);
                _damageable.ReceiveDamage(hit);
            }
        }
    }
}
