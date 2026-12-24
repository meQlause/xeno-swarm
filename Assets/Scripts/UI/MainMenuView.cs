using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class MainMenuView : MonoBehaviour
    {
        private const float Left = 110f;
        private const float ColumnWidth = 780f;
        private const float TitleSize = 104f;
        private const float SubtitleSize = 46f;
        private const float SubtitleSpacing = 42f;
        private const float MinimumTitleSize = 60f;
        private const float ButtonHeight = 138f;
        private const float ButtonTop = 304f;
        private const float ButtonStep = 156f;
        private const float BestSize = 34f;
        private const string Title = "XENO SWARM";
        private const string Subtitle = "LAST LIGHT";
        private const string WaveDetail = "Endless survival, new weapons and cards";
        private const string CoopDetail = "Wave survival online for 2 players";

        private static readonly Vector2 _topLeft = new Vector2(0f, 1f);
        private static readonly Vector2 _quitSize = new Vector2(240f, 92f);
        private static readonly Color _mutedColor = new Color(0.72f, 0.86f, 0.9f, 1f);
        private static readonly Color _warmColor = new Color(1f, 0.7f, 0.36f, 1f);

        private HudSkin _skin;
        private Transform _content;
        private TMP_Text _bestWave;
        private TMP_Text _storyDetail;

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

        public void SetBestWave(string label) => _bestWave.text = label;

        public void SetStoryDetail(string detail) => _storyDetail.text = detail;

        private void Build()
        {
            _skin = HudSkin.Load();
            PlanetBackdrop.Create(transform);
            var content = RuntimeUi.Rect("Content", transform);
            RuntimeUi.Stretch(content);
            content.gameObject.AddComponent<SafeArea>();
            _content = content;
            BuildHeader();
            _storyDetail = AddMode("SINGLE PLAYER", 0, () => SinglePlayerPressed?.Invoke());
            AddMode("WAVE MODE", 1, () => WavePressed?.Invoke()).text = WaveDetail;
            AddMode("CO-OP", 2, () => CoopPressed?.Invoke()).text = CoopDetail;
            BuildFooter();
        }

        private void BuildHeader()
        {
            var title = Line("Title", TitleSize, new Rect(Left, -56f, ColumnWidth, 124f));
            _skin.AsTitle(title);
            title.text = Title;
            TextFit.OneLine(title, MinimumTitleSize);
            var subtitle = Line("Subtitle", SubtitleSize, new Rect(Left + 6f, -186f, ColumnWidth, 64f));
            _skin.AsTitle(subtitle);
            subtitle.text = Subtitle;
            subtitle.color = _warmColor;
            subtitle.characterSpacing = SubtitleSpacing;
            TextFit.OneLine(subtitle, SubtitleSize * 0.5f);
        }

        private TMP_Text AddMode(string heading, int row, Action pressed)
        {
            var size = new Vector2(ColumnWidth, ButtonHeight);
            var button = SkinButton.Create(heading, _content, _skin, size);
            var place = new Vector2(Left, -ButtonTop - (row * ButtonStep));
            RuntimeUi.Place((RectTransform)button.transform, _topLeft, size, place);
            button.onClick.AddListener(() => pressed());
            return SkinButton.AddDetail(button, _skin, _mutedColor);
        }

        private void BuildFooter()
        {
            var bottom = -ButtonTop - (3f * ButtonStep) - 8f;
            _bestWave = Line("BestWave", BestSize, new Rect(Left + 6f, bottom, ColumnWidth - 260f, 92f));
            _bestWave.color = _warmColor;
            TextFit.OneLine(_bestWave, BestSize * 0.6f);
            var quit = SkinButton.Create("QUIT", _content, _skin, _quitSize);
            var place = new Vector2(Left + ColumnWidth - _quitSize.x, bottom);
            RuntimeUi.Place((RectTransform)quit.transform, _topLeft, _quitSize, place);
            quit.onClick.AddListener(() => QuitPressed?.Invoke());
        }

        private TMP_Text Line(string label, float size, Rect area)
        {
            var text = SkinParts.Text(label, _content, _skin, size);
            text.alignment = TextAlignmentOptions.MidlineLeft;
            RuntimeUi.Place(text.rectTransform, _topLeft, area.size, area.position);
            return text;
        }
    }
}
