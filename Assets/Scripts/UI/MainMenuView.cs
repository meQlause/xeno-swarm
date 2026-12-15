using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class MainMenuView : MonoBehaviour
    {
        private const float PanelWidth = 680f;
        private const float PanelHeight = 760f;
        private const float ButtonWidth = 560f;
        private const float ModeButtonHeight = 108f;

        private static readonly Color _backdropColor = new Color(0.03f, 0.05f, 0.08f, 1f);
        private static readonly Color _borderColor = new Color(0.18f, 0.34f, 0.42f, 0.95f);
        private static readonly Color _cardColor = new Color(0.06f, 0.09f, 0.13f, 0.96f);
        private static readonly Color _accentColor = new Color(0.24f, 0.96f, 1f, 0.95f);
        private static readonly Color _storyButtonColor = new Color(0.11f, 0.28f, 0.34f, 1f);
        private static readonly Color _waveButtonColor = new Color(0.28f, 0.18f, 0.11f, 1f);
        private static readonly Color _coopButtonColor = new Color(0.11f, 0.3f, 0.2f, 1f);
        private static readonly Color _quitButtonColor = new Color(0.16f, 0.19f, 0.23f, 1f);
        private static readonly Color _mutedColor = new Color(0.68f, 0.8f, 0.85f, 1f);
        private static readonly Color _bestWaveColor = new Color(1f, 0.7f, 0.1f, 1f);

        private TMP_Text _bestWave;

        public event Action SinglePlayerPressed;
        public event Action WavePressed;
        public event Action CoopPressed;
        public event Action QuitPressed;

        public static MainMenuView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("MainMenu", parent);
            RuntimeUi.Stretch(root);
            var view = root.gameObject.AddComponent<MainMenuView>();
            view.Build();
            return view;
        }

        public void SetBestWave(string label)
        {
            _bestWave.text = label;
        }

        private static void PositionModeButton(Button button, float posY)
        {
            RuntimeUi.Place(
                button.GetComponent<RectTransform>(),
                new Vector2(0.5f, 1f),
                new Vector2(ButtonWidth, ModeButtonHeight),
                new Vector2(0f, posY)
            );
        }

        private static Button AddModeButton(Transform parent, string heading, string detail, Color color)
        {
            var button = RuntimeUi.Button(heading, parent, color, string.Empty);
            var title = RuntimeUi.Label("Heading", button.transform, heading, 30f);
            title.fontStyle = FontStyles.Bold;
            title.alignment = TextAlignmentOptions.Center;
            title.color = UiPalette.Normal;
            RuntimeUi.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(520f, 40f), new Vector2(0f, -18f));
            var desc = RuntimeUi.Label("Detail", button.transform, detail, 17f);
            desc.alignment = TextAlignmentOptions.Center;
            desc.color = _mutedColor;
            RuntimeUi.Place(desc.rectTransform, new Vector2(0.5f, 1f), new Vector2(520f, 28f), new Vector2(0f, -64f));
            return button;
        }

        private static void BuildHeader(Transform parent)
        {
            var title = RuntimeUi.Label("Title", parent, "XENO SWARM: LAST LIGHT", 44f);
            title.fontStyle = FontStyles.Bold;
            title.alignment = TextAlignmentOptions.Center;
            title.color = UiPalette.Normal;
            RuntimeUi.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(620f, 60f), new Vector2(0f, -34f));
            var bar = RuntimeUi.Panel("Accent", parent, _accentColor);
            RuntimeUi.Place(bar.rectTransform, new Vector2(0.5f, 1f), new Vector2(280f, 3f), new Vector2(0f, -98f));
            var subtitle = RuntimeUi.Label("Subtitle", parent, "SELECT DEPLOYMENT MODE", 20f);
            subtitle.alignment = TextAlignmentOptions.Center;
            subtitle.color = _mutedColor;
            RuntimeUi.Place(
                subtitle.rectTransform,
                new Vector2(0.5f, 1f),
                new Vector2(560f, 30f),
                new Vector2(0f, -114f)
            );
        }

        private void Build()
        {
            var backdrop = RuntimeUi.Panel("Backdrop", transform, _backdropColor);
            RuntimeUi.Stretch(backdrop.rectTransform);
            var border = RuntimeUi.Panel("Border", transform, _borderColor);
            RuntimeUi.Place(
                border.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(PanelWidth, PanelHeight),
                Vector2.zero
            );
            var card = RuntimeUi.Panel("Card", border.transform, _cardColor);
            RuntimeUi.Stretch(card.rectTransform, 2f, 2f);
            BuildHeader(card.transform);
            BuildButtons(card.transform);
        }

        private void BuildButtons(Transform parent)
        {
            var single = AddModeButton(
                parent,
                "SINGLE PLAYER",
                "STORY CAMPAIGN  |  PISTOL & AMMO  |  UPGRADES",
                _storyButtonColor
            );
            PositionModeButton(single, -176f);
            single.onClick.AddListener(() => SinglePlayerPressed?.Invoke());
            var wave = AddModeButton(
                parent,
                "WAVE MODE",
                "ENDLESS SURVIVAL  |  OVERHEAT BLASTER  |  CARDS",
                _waveButtonColor
            );
            PositionModeButton(wave, -306f);
            wave.onClick.AddListener(() => WavePressed?.Invoke());
            var coop = AddModeButton(
                parent,
                "CO-OP",
                "ONLINE WAVE SURVIVAL  |  2 PLAYERS  |  JOIN BY IP",
                _coopButtonColor
            );
            PositionModeButton(coop, -436f);
            coop.onClick.AddListener(() => CoopPressed?.Invoke());
            BuildFooter(parent);
        }

        private void BuildFooter(Transform parent)
        {
            _bestWave = RuntimeUi.Label("BestWave", parent, string.Empty, 22f);
            _bestWave.fontStyle = FontStyles.Bold;
            _bestWave.alignment = TextAlignmentOptions.Center;
            _bestWave.color = _bestWaveColor;
            RuntimeUi.Place(
                _bestWave.rectTransform,
                new Vector2(0.5f, 1f),
                new Vector2(560f, 34f),
                new Vector2(0f, -572f)
            );
            var quit = RuntimeUi.Button("Quit", parent, _quitButtonColor, "QUIT");
            RuntimeUi.Place(
                quit.GetComponent<RectTransform>(),
                new Vector2(0.5f, 1f),
                new Vector2(260f, 56f),
                new Vector2(0f, -634f)
            );
            quit.onClick.AddListener(() => QuitPressed?.Invoke());
        }
    }
}
