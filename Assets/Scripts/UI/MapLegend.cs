using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class MapLegend
    {
        private const float Left = 44f;
        private const float RightGap = 28f;
        private const float TitleSize = 72f;
        private const float GoalSize = 40f;
        private const float HeadSize = 26f;
        private const float RowSize = 34f;
        private const float RowHeight = 84f;
        private const float RowTop = -470f;
        private const float IconSize = 72f;
        private const float MinimumSize = 22f;
        private const string Title = "MAP";
        private const string GoalHead = "CURRENT GOAL";
        private const string Hint = "Tap the map to zoom, then drag";

        private static readonly Vector2 _topLeft = new Vector2(0f, 1f);

        private static readonly (MapIconKind Kind, string Text)[] _rows =
        {
            (MapIconKind.Goal, "Goal"),
            (MapIconKind.Workbench, "Workbench, save point"),
            (MapIconKind.Exit, "Exit"),
            (MapIconKind.Boss, "Boss"),
        };

        private readonly HudSkin _skin;
        private readonly Transform _root;
        private readonly TMP_Text _goal;
        private readonly float _width;

        public MapLegend(Transform root, HudSkin skin, MapIcons icons, float columnWidth)
        {
            _root = root;
            _skin = skin;
            _width = columnWidth - Left - RightGap;
            var title = Line("Title", TitleSize, new Rect(0f, -36f, _width, 96f));
            skin.AsTitle(title);
            title.text = Title;
            title.color = UiPalette.Cooling;
            var head = Line("GoalHead", HeadSize, new Rect(0f, -156f, _width, 36f));
            head.text = GoalHead;
            head.color = MapIcons.ColorOf(MapIconKind.Goal);
            _goal = Line("Goal", GoalSize, new Rect(0f, -196f, _width, 220f));
            _goal.alignment = TextAlignmentOptions.TopLeft;
            _goal.fontSizeMin = MinimumSize;
            _goal.fontSizeMax = GoalSize;
            _goal.enableAutoSizing = true;
            for (var index = 0; index < _rows.Length; index++)
            {
                BuildRow(icons, _rows[index], RowTop - (index * RowHeight));
            }

            var hint = Line("Hint", HeadSize, new Rect(0f, RowTop - (_rows.Length * RowHeight) - 24f, _width, 80f));
            hint.text = Hint;
            hint.color = UiPalette.Cooling;
        }

        public void SetGoal(string goal) => _goal.text = goal;

        private void BuildRow(MapIcons icons, (MapIconKind Kind, string Text) row, float top)
        {
            var icon = RuntimeUi.Panel(row.Kind.ToString(), _root, Color.white);
            icon.sprite = icons.SpriteOf(row.Kind);
            RuntimeUi.Place(icon.rectTransform, _topLeft, Vector2.one * IconSize, new Vector2(Left - 8f, top));
            var text = Line("Text", RowSize, new Rect(IconSize + 8f, top, _width - IconSize - 8f, IconSize));
            text.text = row.Text;
            TextFit.OneLine(text, MinimumSize);
        }

        private TMP_Text Line(string label, float size, Rect area)
        {
            var text = SkinParts.Text(label, _root, _skin, size);
            text.alignment = TextAlignmentOptions.MidlineLeft;
            RuntimeUi.Place(text.rectTransform, _topLeft, area.size, new Vector2(Left + area.x, area.y));
            return text;
        }
    }
}
