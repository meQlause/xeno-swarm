using System.Collections.Generic;
using UnityEngine;

namespace ALS.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class Footsteps : MonoBehaviour
    {
        private const float PitchMin = 0.9f;
        private const float PitchMax = 1.1f;
        private const float VolumeJitterMin = 0.85f;

        private static readonly Dictionary<AudioClip, float> _lastPlayed = new();

        [SerializeField]
        private AudioClip[] _steps;

        [SerializeField]
        private AudioClip[] _vocals;

        [SerializeField]
        [Range(0, 1)]
        private float _vocalChance = 0.08f;

        [SerializeField]
        private float _sharedCooldown = 0.04f;

        [SerializeField]
        [Range(0, 1)]
        private float _volume = 0.8f;

        private AudioSource _source;
        private int _lastIndex = -1;

        public void Step()
        {
            if (_steps == null || _steps.Length == 0)
            {
                return;
            }

            _lastPlayed.TryGetValue(_steps[0], out float lastTime);
            if (Time.time - lastTime < _sharedCooldown)
            {
                return;
            }

            _lastPlayed[_steps[0]] = Time.time;
            int index = Random.Range(0, _steps.Length);
            if (index == _lastIndex && _steps.Length > 1)
            {
                index = (index + 1) % _steps.Length;
            }

            _lastIndex = index;
            _source.pitch = Random.Range(PitchMin, PitchMax);
            _source.PlayOneShot(_steps[index], _volume * Random.Range(VolumeJitterMin, 1f));
            if (_vocals != null && _vocals.Length > 0 && Random.value < _vocalChance)
            {
                _source.PlayOneShot(_vocals[Random.Range(0, _vocals.Length)], _volume);
            }
        }

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
        }
    }
}
