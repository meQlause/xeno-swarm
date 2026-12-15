using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class TeamNoteView : MonoBehaviour
    {
        private const float NoteWidth = 720f;
        private const float NoteHeight = 44f;
        private const float NoteFontSize = 30f;

        private static readonly Vector2 _anchor = new Vector2(0.5f, 0f);
        private static readonly Vector2 _position = new Vector2(0f, 220f);

        [SerializeField]
        private TMP_Text _label;

        public static TeamNoteView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("SpectateNote", parent);
            RuntimeUi.Place(root, _anchor, new Vector2(NoteWidth, NoteHeight), _position);
            var view = root.gameObject.AddComponent<TeamNoteView>();
            view._label = RuntimeUi.Label("Label", root, string.Empty, NoteFontSize);
            view._label.alignment = TextAlignmentOptions.Center;
            view._label.fontStyle = FontStyles.Bold;
            view._label.color = UiPalette.Normal;
            RuntimeUi.Stretch(view._label.rectTransform);
            root.gameObject.SetActive(false);
            return view;
        }

        public void Show(string text)
        {
            _label.text = text;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
