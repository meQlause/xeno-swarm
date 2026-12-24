using ALS.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class DialogueBox : MonoBehaviour
    {
        private const float Left = 0.04f;
        private const float Bottom = 0.04f;
        private const float Top = 0.3f;
        private const float Border = 5f;
        private const float TextLeft = 0.03f;
        private const float TextRight = 0.97f;
        private const float TextBottom = 0.16f;
        private const float TextTop = 0.86f;
        private const float NameWidth = 0.16f;
        private const float NameTop = 1.24f;
        private const float NameSize = 40f;
        private const float LineSize = 46f;
        private const float SmallestLine = 30f;
        private const float HintSize = 26f;
        private const float HintLeft = 0.75f;
        private const float HintTop = 0.18f;
        private const string SpeakerName = "KAI";
        private const string Hint = "ketuk untuk lanjut >>";

        private static readonly Color _frame = new Color(0.3f, 0.85f, 0.9f, 1f);
        private static readonly Color _fill = new Color(0.04f, 0.07f, 0.12f, 0.94f);

        private TMP_Text _line;
        private TMP_Text _speaker;
        private GameObject _hint;
        private float _speed;
        private float _visible;
        private int _length;

        public bool IsTyping => _visible < _length;

        public static DialogueBox Create(Transform root, float charactersPerSecond)
        {
            var frame = OverlayParts.Box(root, "Dialogue", new Vector2(Left, Bottom), new Vector2(1f - Left, Top));
            OverlayParts.Fill(frame, _frame).raycastTarget = false;
            var box = frame.gameObject.AddComponent<DialogueBox>();
            box._speed = charactersPerSecond;
            box.Build(frame);
            return box;
        }

        public void Say(string line)
        {
            var spoken = SpokenLine.Parse(line, SpeakerName);
            _speaker.text = spoken.Speaker;
            _line.text = spoken.Text;
            _line.maxVisibleCharacters = 0;
            _length = spoken.Text.Length;
            _visible = 0f;
            _hint.SetActive(false);
            gameObject.SetActive(_length > 0);
        }

        public void Reveal() => Show(_length);

        private static RectTransform Panel(RectTransform frame, string name, Vector2 min, Vector2 max)
        {
            var edge = OverlayParts.Box(frame, name, min, max);
            OverlayParts.Fill(edge, _frame).raycastTarget = false;
            var inside = OverlayParts.Box(edge, "Fill", Vector2.zero, Vector2.one);
            inside.offsetMin = new Vector2(Border, Border);
            inside.offsetMax = new Vector2(-Border, -Border);
            OverlayParts.Fill(inside, _fill).raycastTarget = false;
            return inside;
        }

        private void Update()
        {
            if (IsTyping)
            {
                Show(_visible + (_speed * Time.unscaledDeltaTime));
            }
        }

        private void Show(float count)
        {
            _visible = Mathf.Min(count, _length);
            _line.maxVisibleCharacters = (int)_visible;
            _hint.SetActive(!IsTyping);
        }

        private void Build(RectTransform frame)
        {
            var body = Panel(frame, "Body", Vector2.zero, Vector2.one);
            var min = new Vector2(TextLeft, TextBottom);
            var area = OverlayParts.Box(body, "Line", min, new Vector2(TextRight, TextTop));
            _line = OverlayParts.Label(area, LineSize);
            _line.alignment = TextAlignmentOptions.TopLeft;
            _line.enableAutoSizing = true;
            _line.fontSizeMin = SmallestLine;
            _line.fontSizeMax = LineSize;
            var hint = OverlayParts.Box(body, "Hint", new Vector2(HintLeft, 0f), new Vector2(TextRight, HintTop));
            OverlayParts.Label(hint, HintSize).text = Hint;
            _hint = hint.gameObject;
            var plate = Panel(frame, "Name", new Vector2(TextLeft, 1f), new Vector2(TextLeft + NameWidth, NameTop));
            var speaker = OverlayParts.Label(OverlayParts.Box(plate, "Text", Vector2.zero, Vector2.one), NameSize);
            speaker.text = SpeakerName;
            speaker.color = _frame;
            _speaker = speaker;
        }
    }
}
