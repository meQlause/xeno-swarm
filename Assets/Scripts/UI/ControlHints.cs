using UnityEngine;

namespace ALS.UI
{
    public static class ControlHints
    {
        private const string MoveText = "MOVE";
        private const string AimText = "AIM AND FIRE";
        private const string RollText = "ROLL";
        private const string JumpText = "JUMP";
        private const float ButtonDrop = 72f;
        private const float ButtonShift = 112f;
        private const float StickLift = 140f;

        private static readonly Vector2 _buttonSize = new Vector2(104f, 38f);
        private static readonly Vector2 _stickSize = new Vector2(210f, 44f);

        public static void AttachControls(HudRoot hud)
        {
            Below(hud.Dodge, RollText);
            Beside(hud.Jump, JumpText);
            foreach (var stick in hud.GetComponentsInChildren<StickView>())
            {
                var area = new Rect(stick.Base.anchoredPosition + (Vector2.up * StickLift), _stickSize);
                var parent = (RectTransform)stick.Base.parent;
                ControlHint.Attach(stick.gameObject, parent, stick.IsAim ? AimText : MoveText, area);
            }
        }

        public static void Below(Component button, string text) =>
            Attach(button, text, new Vector2(0f, -ButtonDrop));

        public static void Beside(Component button, string text) =>
            Attach(button, text, new Vector2(-ButtonShift, 0f));

        private static void Attach(Component button, string text, Vector2 place) =>
            ControlHint.Attach(button.gameObject, (RectTransform)button.transform, text, new Rect(place, _buttonSize));
    }
}
