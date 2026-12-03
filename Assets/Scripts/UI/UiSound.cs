using UnityEngine;

namespace ALS.UI
{
    public class UiSound : MonoBehaviour
    {
        [SerializeField]
        private AudioSource _source;

        [SerializeField]
        private AudioClip _click;

        [SerializeField]
        private AudioClip _slamFirst;

        [SerializeField]
        private AudioClip _slamSecond;

        [SerializeField]
        private AudioClip _confirm;

        [SerializeField]
        private AudioClip _back;

        [SerializeField]
        private AudioClip _pause;

        [SerializeField]
        private AudioClip _levelUp;

        [SerializeField]
        private AudioClip _waveStart;

        private int _slamCount;

        public void Click()
        {
            Play(_click);
        }

        public void Confirm()
        {
            Play(_confirm);
        }

        public void Back()
        {
            Play(_back);
        }

        public void Pause()
        {
            Play(_pause);
        }

        public void LevelUp()
        {
            Play(_levelUp);
        }

        public void WaveStart()
        {
            Play(_waveStart);
        }

        public void Slam()
        {
            Play(_slamCount++ % 2 == 0 ? _slamFirst : _slamSecond);
        }

        private void Play(AudioClip clip)
        {
            if (clip)
            {
                _source.PlayOneShot(clip);
            }
        }
    }
}
