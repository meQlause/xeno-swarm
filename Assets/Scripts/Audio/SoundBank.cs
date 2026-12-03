using UnityEngine;

namespace ALS.Audio
{
    [CreateAssetMenu(menuName = "ALS/Sound Bank", fileName = "SoundBank")]
    public class SoundBank : ScriptableObject
    {
        [SerializeField]
        private SoundData[] _sounds;

        public int Count => _sounds.Length;

        public SoundData this[SoundId id] => _sounds[(int)id];

        public SoundRules[] ToRules()
        {
            var rules = new SoundRules[_sounds.Length];
            for (var index = 0; index < rules.Length; index++)
            {
                rules[index] = _sounds[index].ToRules();
            }

            return rules;
        }
    }
}
