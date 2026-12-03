using ALS.Core;
using UnityEngine;

namespace ALS.Audio
{
    public class SfxPlayer : MonoBehaviour
    {
        [SerializeField]
        private SoundBank _bank;

        [SerializeField]
        private int _voiceCount = VoiceBudget.DefaultGlobalCap;

        [SerializeField]
        [Range(0f, 1f)]
        private float _spatialBlend = 0.4f;

        [SerializeField]
        private float _minDistance = 25f;

        [SerializeField]
        private float _maxDistance = 90f;

        private AudioSource[] _voices;
        private VoiceBudget _budget;
        private VariationPicker _picker;
        private PitchJitter _jitter;

        public void Bind(IRandomSource random)
        {
            _budget = new VoiceBudget(_bank.ToRules(), _voices.Length);
            _picker = new VariationPicker(random, _bank.Count);
            _jitter = new PitchJitter(random);
        }

        public void Play(SoundId id)
        {
            Emit(id, Vector3.zero, 0f);
        }

        public void Play(SoundId id, Vector3 position)
        {
            Emit(id, position, _spatialBlend);
        }

        private void Awake()
        {
            _voices = new AudioSource[_voiceCount];
            for (var index = 0; index < _voices.Length; index++)
            {
                _voices[index] = CreateVoice();
            }
        }

        private AudioSource CreateVoice()
        {
            var voice = new GameObject("Voice", typeof(AudioSource)).GetComponent<AudioSource>();
            voice.transform.SetParent(transform, false);
            voice.playOnAwake = false;
            voice.rolloffMode = AudioRolloffMode.Linear;
            voice.minDistance = _minDistance;
            voice.maxDistance = _maxDistance;
            return voice;
        }

        private void Emit(SoundId id, Vector3 position, float blend)
        {
            var sound = _bank[id];
            if (sound.Clips.Length == 0)
            {
                return;
            }

            var pitch = sound.Pitch * _jitter.Next(sound.PitchJitter);
            var clip = sound.Clips[_picker.Pick((int)id, sound.Clips.Length)];
            var decision = _budget.TryAcquire((int)id, Time.unscaledTime, clip.length / pitch);
            var voice = decision == VoiceDecision.Allowed ? FindIdle() : null;
            if (voice == null)
            {
                return;
            }

            voice.transform.position = position;
            voice.spatialBlend = blend;
            voice.priority = sound.Priority;
            voice.pitch = pitch;
            voice.volume = sound.Volume;
            voice.clip = clip;
            voice.Play();
        }

        private AudioSource FindIdle()
        {
            foreach (var voice in _voices)
            {
                if (!voice.isPlaying)
                {
                    return voice;
                }
            }

            return null;
        }
    }
}
