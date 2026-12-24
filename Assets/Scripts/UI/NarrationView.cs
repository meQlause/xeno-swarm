using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class NarrationView : MonoBehaviour
    {
        private const int SortingOrder = 1110;
        private const float SubtitleSize = 44f;
        private const float SubtitleMargin = 0.1f;
        private const float SubtitleBottom = 0.04f;
        private const float SubtitleTop = 0.2f;

        private const string SkipText = "LEWATI";

        private static readonly Vector2 _skipSize = new Vector2(280f, 96f);
        private static readonly Vector2 _skipPlace = new Vector2(-48f, -36f);

        private TMP_Text _subtitle;
        private DialogueBox _dialogue;
        private bool _isDialogue;

        public event Action Tapped;

        public event Action Skipped;

        public bool IsTyping => _isDialogue && _dialogue.IsTyping;

        public static NarrationView Create(float charactersPerSecond)
        {
            var root = OverlayParts.Canvas("Narration", SortingOrder);
            var view = root.AddComponent<NarrationView>();
            view.Build(root.transform, charactersPerSecond);
            root.SetActive(false);
            return view;
        }

        public void Open(bool isDialogue)
        {
            _isDialogue = isDialogue;
            gameObject.SetActive(true);
            _dialogue.Say(string.Empty);
            _subtitle.text = string.Empty;
        }

        public void Say(string line)
        {
            if (_isDialogue)
            {
                _dialogue.Say(line);
                return;
            }

            _subtitle.text = line;
        }

        public void Reveal() => _dialogue.Reveal();

        public void Close() => gameObject.SetActive(false);

        private void Build(Transform root, float charactersPerSecond)
        {
            var screen = OverlayParts.Box(root, "Tap", Vector2.zero, Vector2.one);
            OverlayParts.Fill(screen, Color.clear);
            screen.gameObject.AddComponent<Button>().onClick.AddListener(() => Tapped?.Invoke());
            var min = new Vector2(SubtitleMargin, SubtitleBottom);
            var area = OverlayParts.Box(root, "Subtitle", min, new Vector2(1f - SubtitleMargin, SubtitleTop));
            _subtitle = OverlayParts.Label(area, SubtitleSize);
            HudSkin.Load().AsBody(_subtitle);
            _dialogue = DialogueBox.Create(root, charactersPerSecond);
            BuildSkip(root);
        }

        private void BuildSkip(Transform root)
        {
            var skip = SkinButton.Create(SkipText, root, HudSkin.Load(), _skipSize);
            skip.name = "Skip";
            RuntimeUi.Place((RectTransform)skip.transform, Vector2.one, _skipSize, _skipPlace);
            skip.onClick.AddListener(() => Skipped?.Invoke());
        }
    }
}
