using UnityEngine;

namespace ALS.Audio
{
    [CreateAssetMenu(menuName = "ALS/Sound Data", fileName = "Sound")]
    public class SoundData : ScriptableObject
    {
        [SerializeField]
        private AudioClip[] _clips;

        [SerializeField]
        [Range(0f, 1f)]
        private float _volume = 1f;

        [SerializeField]
        private float _pitch = 1f;

        [SerializeField]
        [Range(0f, 0.3f)]
        private float _pitchJitter = SoundRules.DefaultPitchJitter;

        [SerializeField]
        private float _cooldown;

        [SerializeField]
        private int _maxVoices = 4;

        [SerializeField]
        [Range(0, 255)]
        private int _priority = 128;

        public AudioClip[] Clips => _clips;

        public float Volume => _volume;

        public float Pitch => _pitch;

        public float PitchJitter => _pitchJitter;

        public int Priority => _priority;

        public SoundRules ToRules()
        {
            return new SoundRules(_cooldown, _maxVoices, _pitchJitter, _clips.Length);
        }
    }
}
