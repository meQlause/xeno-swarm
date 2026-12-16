using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class GameOverScreen : MonoBehaviour
    {
        [SerializeField]
        private PopPanel _popup;

        [SerializeField]
        private TMP_Text _waveLabel;

        [SerializeField]
        private TMP_Text _killsLabel;

        [SerializeField]
        private TMP_Text _timeLabel;

        [SerializeField]
        private Button _retry;

        [SerializeField]
        private UiSound _sound;

        public event Action RetryRequested;

        public void Show(int wave, int kills, float seconds)
        {
            int total = (int)seconds;
            _waveLabel.text = wave.ToString();
            _killsLabel.text = kills.ToString();
            _timeLabel.text = (total / 60) + ":" + (total % 60).ToString("00");
            _popup.Show();
        }

        public void Hide()
        {
            _popup.Hide();
        }

        public void HideRetry() => _retry.gameObject.SetActive(false);

        private void Awake()
        {
            _retry.onClick.AddListener(OnRetry);
        }

        private void OnRetry()
        {
            _sound.Confirm();
            RetryRequested?.Invoke();
        }
    }
}
