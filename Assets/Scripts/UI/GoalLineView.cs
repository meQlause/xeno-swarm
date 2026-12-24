using DG.Tweening;
using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class GoalLineView : MonoBehaviour
    {
        private const float TextSize = 32f;
        private const float PulseScale = 0.12f;
        private const float PulseSeconds = 0.5f;
        private const int PulseCount = 4;

        private static readonly Vector2 _topMiddle = new Vector2(0.5f, 1f);
        private static readonly Vector2 _size = new Vector2(860f, 56f);
        private static readonly Vector2 _place = new Vector2(40f, -26f);

        private TMP_Text _label;
        private string _shown;

        public static GoalLineView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("GoalLine", parent);
            RuntimeUi.Place(root, _topMiddle, _size, _place);
            var view = root.gameObject.AddComponent<GoalLineView>();
            view._label = SkinParts.Chip("Plate", root, HudSkin.Load(), TextSize);
            RuntimeUi.Stretch((RectTransform)view._label.transform.parent);
            view._label.color = MapIcons.ColorOf(MapIconKind.Goal);
            root.gameObject.SetActive(false);
            return view;
        }

        public void Set(string goal)
        {
            if (goal == _shown)
            {
                return;
            }

            _shown = goal;
            _label.text = goal;
            gameObject.SetActive(goal.Length > 0);
            transform.DOComplete();
            transform.DOPunchScale(Vector3.one * PulseScale, PulseSeconds, PulseCount).SetUpdate(true);
        }

        private void OnDestroy() => transform.DOKill();
    }
}
