using System;
using DG.Tweening;
using UnityEngine;

namespace ALS.UI
{
    public class ScreenFade : MonoBehaviour
    {
        private const int SortingOrder = 1000;

        private static readonly Color _backColor = new Color32(4, 9, 14, 255);

        private CanvasGroup _group;
        private ProgressDial _dial;
        private WaitUntil _filled;

        public WaitUntil Filled => _filled;

        public static ScreenFade Create()
        {
            var root = OverlayParts.Canvas("ScreenFade", SortingOrder);
            OverlayParts.Fill(OverlayParts.Box(root.transform, "Back", Vector2.zero, Vector2.one), _backColor);
            var fade = root.AddComponent<ScreenFade>();
            fade._group = root.AddComponent<CanvasGroup>();
            fade._group.blocksRaycasts = false;
            fade._group.alpha = 1f;
            fade._dial = ProgressDial.Create(root.transform);
            fade._filled = new WaitUntil(() => fade._dial.IsFull);
            return fade;
        }

        public void ShowProgress(string kicker, string title, Func<float> progress) =>
            _dial.Begin(kicker, title, progress);

        public void HideProgress() => _dial.gameObject.SetActive(false);

        public YieldInstruction FadeTo(float alpha, float seconds) =>
            _group.DOFade(alpha, seconds).SetUpdate(true).WaitForCompletion();
    }
}
