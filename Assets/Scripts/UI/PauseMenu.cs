using System;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField]
        private PopPanel _popup;

        [SerializeField]
        private Button _resume;

        [SerializeField]
        private Button _restart;

        [SerializeField]
        private Button _quit;

        [SerializeField]
        private UiSound _sound;

        public event Action Resumed;
        public event Action RestartRequested;
        public event Action QuitRequested;

        public void Show()
        {
            _sound.Pause();
            _popup.Show();
        }

        public void Hide()
        {
            _popup.Hide();
        }

        public void HideRestart() => _restart.gameObject.SetActive(false);

        private void Awake()
        {
            _resume.onClick.AddListener(OnResume);
            _restart.onClick.AddListener(OnRestart);
            _quit.onClick.AddListener(OnQuit);
        }

        private void OnResume()
        {
            Hide();
            _sound.Back();
            Resumed?.Invoke();
        }

        private void OnRestart()
        {
            _sound.Confirm();
            RestartRequested?.Invoke();
        }

        private void OnQuit()
        {
            _sound.Back();
            QuitRequested?.Invoke();
        }
    }
}
