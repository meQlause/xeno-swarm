using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class ShotStream
    {
        private readonly ParticleSystem _prefab;
        private readonly ISpawner _spawner;
        private readonly float _holdSeconds;

        private ParticleSystem _stream;
        private Transform _shooter;
        private Vector3 _offset;
        private Quaternion _turn;
        private float _left;

        public ShotStream(ParticleSystem prefab, ISpawner spawner, float holdSeconds)
        {
            _prefab = prefab;
            _spawner = spawner;
            _holdSeconds = holdSeconds;
        }

        public void Hold(Vector3 origin, Vector3 aim, Transform shooter)
        {
            _shooter = shooter;
            _offset = shooter.InverseTransformPoint(origin);
            _turn = Quaternion.Inverse(shooter.rotation) * Quaternion.LookRotation(aim);
            _left = _holdSeconds;
            if (_stream == null)
            {
                _stream = _spawner.Spawn(_prefab);
            }

            Follow();
            if (!_stream.isEmitting)
            {
                _stream.Play();
            }
        }

        public void Tick(float deltaTime)
        {
            if (_left <= 0f)
            {
                return;
            }

            _left -= deltaTime;
            if (_left <= 0f || _shooter == null)
            {
                _left = 0f;
                _stream.Stop();
                return;
            }

            Follow();
        }

        private void Follow()
        {
            _stream.transform.SetPositionAndRotation(_shooter.TransformPoint(_offset), _shooter.rotation * _turn);
        }
    }
}
