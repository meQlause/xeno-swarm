using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class TeamNoteView : MonoBehaviour
    {
        private const float NoteWidth = 720f;
        private const float NoteHeight = 60f;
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
            view._label = SkinParts.Chip("Plate", root, HudSkin.Load(), NoteFontSize);
            RuntimeUi.Stretch((RectTransform)view._label.transform.parent);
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
