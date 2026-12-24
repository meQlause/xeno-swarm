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

        private ConfirmDialog _confirm;
        private ConfirmText _restartText;
        private ConfirmText _quitText;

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

        public void Describe(ConfirmText restart, ConfirmText quit)
        {
            _restartText = restart;
            _quitText = quit;
        }

        public void HideRestart() => _restart.gameObject.SetActive(false);

        private void Awake()
        {
            _confirm = ConfirmDialog.Create(transform);
            BackKey.Attach(gameObject, () => true, OnBack);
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

        private void OnBack()
        {
            if (_confirm.IsOpen)
            {
                _confirm.Close();
                return;
            }

            OnResume();
        }

        private void OnRestart()
        {
            _sound.Confirm();
            _confirm.Ask(_restartText, () => RestartRequested?.Invoke());
        }

        private void OnQuit()
        {
            _sound.Back();
            _confirm.Ask(_quitText, () => QuitRequested?.Invoke());
        }
    }
}
