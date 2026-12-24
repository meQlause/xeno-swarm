using UnityEngine;

namespace ALS.UI
{
    [DefaultExecutionOrder(1001)]
    public class WeaponFlightView : MonoBehaviour
    {
        private const float Width = 250f;
        private const float ShadowBlur = 6f;
        private const float RestHeight = 52f;
        private const float DropHeight = 300f;
        private const float FlightArc = 50f;
        private const float FlightCurve = 2.2f;
        private const float DockArc = 25f;
        private const float DipShare = 0.8f;
        private const float BobHeight = 2.5f;
        private const float BobSpeed = 2.6f;
        private const float StartScale = 0.36f;
        private const float ScaleSeconds = 0.42f;
        private const float ScaleOvershoot = 2.4f;
        private const float TurnSeconds = 0.46f;
        private const float TurnOvershoot = 1.6f;
        private const float TurnDegrees = 250f;
        private const float SwayShare = 2.2f;
        private const float FadeSeconds = 0.06f;
        private const float ShadowDrop = 37f;
        private const float DockedShadowDrop = 5f;
        private const float ShadowSide = 2.5f;

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);

        private WeaponSwapMotion _motion;
        private WeaponPicture _picture;
        private Transform _source;
        private Transform _place;
        private Transform _slot;

        public static Vector3 RestTurn { get; } = new Vector3(12f, -30f, 4f);

        public static WeaponFlightView Create(Transform parent, WeaponSwapMotion motion, Texture picture)
        {
            var root = RuntimeUi.Rect("WeaponFlight", parent);
            RuntimeUi.Place(root, _middle, Vector2.zero, Vector2.zero);
            root.gameObject.AddComponent<Canvas>();
            var view = root.gameObject.AddComponent<WeaponFlightView>();
            view._motion = motion;
            view._picture = new WeaponPicture(root, WeaponHudStyle.Load(), Width, ShadowBlur);
            view._picture.SetPicture(picture);
            root.gameObject.SetActive(false);
            return view;
        }

        public static Vector3 TurnAt(WeaponSwapMotion motion)
        {
            var spin = TurnDegrees * (1f - SwapEase.Overshoot(motion.Age / TurnSeconds, TurnOvershoot));
            return RestTurn + new Vector3(motion.Dip * 0.5f, (motion.Sway * SwayShare) - spin, motion.Dip * 0.25f);
        }

        public void Connect(Transform source, Transform place, Transform slot)
        {
            _source = source;
            _place = place;
            _slot = slot;
        }

        public void Render()
        {
            if (_motion.IsCalloutShown != gameObject.activeSelf)
            {
                gameObject.SetActive(_motion.IsCalloutShown);
            }
        }

        private void LateUpdate()
        {
            var unit = transform.lossyScale.x;
            transform.position = Position(unit);
            var grown = SwapEase.Overshoot(_motion.Age / ScaleSeconds, ScaleOvershoot);
            var scale = Mathf.LerpUnclamped(StartScale, 1f, grown);
            var docked = _slot.localScale.x * ((RectTransform)_slot).sizeDelta.x / Width;
            var size = Mathf.Lerp(scale, docked, _motion.Dock);
            _picture.Root.localScale = new Vector3(size, size, 1f);
            _picture.SetAlpha(Mathf.Clamp01(_motion.Age / FadeSeconds));
            _picture.Lift(0f, new Vector2(ShadowSide, -Mathf.Lerp(ShadowDrop, DockedShadowDrop, _motion.Dock)));
        }

        private Vector3 Position(float unit)
        {
            var rest = _place.position + new Vector3(0f, RestHeight * unit, 0f);
            var isDropped = _motion.Kind == WeaponChangeKind.NewWeapon;
            var from = isDropped ? rest + new Vector3(0f, DropHeight * unit, 0f) : _source.position;
            var flown = 1f - Mathf.Pow(1f - _motion.Flight, FlightCurve);
            var spot = Vector3.Lerp(from, rest, flown);
            var bob = Mathf.Sin(_motion.SinceLanding * BobSpeed) * BobHeight;
            var lift = (Mathf.Sin(Mathf.PI * _motion.Flight) * FlightArc) + bob - (_motion.Dip * DipShare);
            spot += new Vector3(0f, lift * unit, 0f);
            var docked = Vector3.Lerp(spot, _slot.position, _motion.Dock);
            return docked - new Vector3(Mathf.Sin(Mathf.PI * _motion.Dock) * DockArc * unit, 0f, 0f);
        }
    }
}
