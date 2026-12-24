using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class GameOverScreen : MonoBehaviour
    {
        private const float ButtonWidth = 280f;
        private const float ButtonGap = 20f;
        private const float NoteSize = 34f;
        private const float NoteHeight = 50f;
        private const float NoteLift = 88f;
        private const string MenuText = "MENU";
        private const string BestFormat = "BEST WAVE {0}";
        private const string NewBestText = "NEW BEST WAVE!";
        private const string NextRunFormat = "NEXT RUN IN {0}";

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

        private RectTransform _menu;
        private TMP_Text _note;
        private float _untilNextRun;
        private int _shownSeconds;

        public event Action RetryRequested;

        public event Action MenuRequested;

        public void Show(int wave, int kills, float seconds)
        {
            int total = (int)seconds;
            _waveLabel.text = wave.ToString();
            _killsLabel.text = kills.ToString();
            _timeLabel.text = (total / 60) + ":" + (total % 60).ToString("00");
            _popup.Show();
        }

        public void ShowBest(int best, bool isNew)
        {
            if (isNew)
            {
                _note.text = NewBestText;
                return;
            }

            _note.SetText(BestFormat, best);
        }

        public void CountDown(float seconds)
        {
            _retry.gameObject.SetActive(false);
            _menu.anchoredPosition = new Vector2(0f, _menu.anchoredPosition.y);
            _untilNextRun = seconds;
            _shownSeconds = 0;
        }

        public void Hide()
        {
            _popup.Hide();
        }

        private static void PlaceButton(RectTransform button, Vector2 place)
        {
            button.sizeDelta = new Vector2(ButtonWidth, button.sizeDelta.y);
            button.anchoredPosition = place;
        }

        private void Awake()
        {
            var retry = (RectTransform)_retry.transform;
            var menu = Instantiate(_retry, retry.parent);
            menu.GetComponentInChildren<TMP_Text>().text = MenuText;
            menu.onClick.AddListener(() => MenuRequested?.Invoke());
            _retry.onClick.AddListener(OnRetry);
            _menu = (RectTransform)menu.transform;
            var shift = (ButtonWidth + ButtonGap) * 0.5f;
            PlaceButton(_menu, retry.anchoredPosition + (Vector2.left * shift));
            PlaceButton(retry, retry.anchoredPosition + (Vector2.right * shift));
            _note = SkinParts.Text("Note", retry.parent, HudSkin.Load(), NoteSize);
            _note.alignment = TextAlignmentOptions.Center;
            _note.color = UiPalette.Crit;
            var place = new Vector2(0f, retry.anchoredPosition.y + NoteLift);
            RuntimeUi.Place(_note.rectTransform, Vector2.one * 0.5f, new Vector2(ButtonWidth * 2f, NoteHeight), place);
        }

        private void Update()
        {
            if (_untilNextRun <= 0f)
            {
                return;
            }

            _untilNextRun -= Time.unscaledDeltaTime;
            var seconds = Mathf.CeilToInt(_untilNextRun);
            if (seconds > 0 && seconds != _shownSeconds)
            {
                _shownSeconds = seconds;
                _note.SetText(NextRunFormat, seconds);
            }
        }

        private void OnRetry()
        {
            _sound.Confirm();
            RetryRequested?.Invoke();
        }
    }
}
