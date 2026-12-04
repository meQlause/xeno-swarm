using System;
using UnityEngine;

namespace ALS.Audio
{
    public class Footsteps : MonoBehaviour
    {
        [SerializeField]
        private SoundId _sound;

        private SfxPlayer _sfx;

        public event Action Stepped;

        public void Bind(SfxPlayer sfx)
        {
            _sfx = sfx;
        }

        public void Step()
        {
            if (_sfx)
            {
                _sfx.Play(_sound, transform.position);
            }

            Stepped?.Invoke();
        }
    }
}
