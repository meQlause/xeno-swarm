using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    [DefaultExecutionOrder(1000)]
    public class ReloadDialView : MonoBehaviour
    {
        private const float DialSize = 200f;
        private const float BodyHeight = 0.9f;
        private const float ChipDrop = -88f;
        private const float CountFontSize = 52f;
        private const float MinimumFontSize = 24f;
        private const float TipSize = 26f;
        private const float SecondsPerTenth = 0.1f;
        private const string CountFormat = "{0:1}";
        private const string ReadyText = "READY";

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 _chipSize = new Vector2(124f, 62f);
        private static readonly Vector2 _countSize = new Vector2(104f, 58f);
        private static readonly Color _backColor = new Color32(6, 14, 20, 175);
        private static readonly Color _chipColor = new Color32(6, 14, 20, 225);
        private static readonly Color _readyColor = new Color32(140, 255, 122, 255);

        private ReloadDialSprites _sprites;
        private Camera _camera;
        private Transform _target;
        private CanvasGroup _group;
        private Image _arc;
        private Image _tip;
        private TMP_Text _count;
        private int _shownTenths = -1;

        public static ReloadDialView Create(Transform parent, Camera camera, Transform target)
        {
            var root = RuntimeUi.Rect("ReloadDial", parent);
            RuntimeUi.Place(root, _middle, new Vector2(DialSize, DialSize), Vector2.zero);
            root.SetAsFirstSibling();
            var view = root.gameObject.AddComponent<ReloadDialView>();
            view._camera = camera;
            view._target = target;
            view.Build();
            root.gameObject.SetActive(false);
            return view;
        }

        public void Render(ReloadDialMotion motion)
        {
            var isVisible = motion.Phase != ReloadDialPhase.Hidden;
            if (isVisible != gameObject.activeSelf)
            {
                gameObject.SetActive(isVisible);
            }

            if (!isVisible)
            {
                return;
            }

            _group.alpha = motion.Alpha;
            transform.localScale = new Vector3(motion.Scale, motion.Scale, 1f);
            _arc.fillAmount = ReloadDialSprites.ArcFill(motion.Fill);
            _tip.rectTransform.anchoredPosition = ReloadDialSprites.PointOnArc(motion.Fill, DialSize);
            ShowCount(motion.TenthsLeft);
        }

        private void ShowCount(int tenths)
        {
            if (tenths == _shownTenths)
            {
                return;
            }

            _shownTenths = tenths;
            var isReady = tenths <= 0;
            _arc.color = isReady ? _readyColor : UiPalette.Cooling;
            _count.color = isReady ? _readyColor : UiPalette.Normal;
            _tip.enabled = !isReady;
            if (isReady)
            {
                _count.SetText(ReadyText);
                return;
            }

            _count.SetText(CountFormat, tenths * SecondsPerTenth);
        }

        private void LateUpdate()
        {
            var screen = _camera.WorldToScreenPoint(_target.position + (Vector3.up * BodyHeight));
            transform.position = new Vector3(screen.x, screen.y, 0f);
        }

        private void Build()
        {
            _sprites = ReloadDialSprites.Create();
            gameObject.AddComponent<Canvas>();
            _group = gameObject.AddComponent<CanvasGroup>();
            var back = RuntimeUi.Panel("Back", transform, _backColor);
            back.sprite = _sprites.Back;
            RuntimeUi.Stretch(back.rectTransform);
            _arc = RuntimeUi.Panel("Arc", transform, UiPalette.Cooling);
            _arc.sprite = _sprites.Arc;
            _arc.type = Image.Type.Filled;
            _arc.fillMethod = Image.FillMethod.Radial360;
            _arc.fillOrigin = (int)Image.Origin360.Bottom;
            _arc.fillClockwise = true;
            RuntimeUi.Stretch(_arc.rectTransform);
            _tip = RuntimeUi.Panel("Tip", transform, UiPalette.Normal);
            _tip.sprite = _sprites.Dot;
            RuntimeUi.Place(_tip.rectTransform, _middle, new Vector2(TipSize, TipSize), Vector2.zero);
            BuildChip();
        }

        private void BuildChip()
        {
            var chip = RuntimeUi.Panel("Chip", transform, _chipColor);
            chip.sprite = _sprites.Chip;
            RuntimeUi.Place(chip.rectTransform, _middle, _chipSize, new Vector2(0f, ChipDrop));
            _count = RuntimeUi.Label("Count", chip.transform, string.Empty, CountFontSize);
            _count.fontStyle = FontStyles.Bold;
            _count.alignment = TextAlignmentOptions.Center;
            TextFit.OneLine(_count, MinimumFontSize);
            RuntimeUi.Place(_count.rectTransform, _middle, _countSize, Vector2.zero);
        }

        private void OnDestroy() => _sprites.Release();
    }
}
