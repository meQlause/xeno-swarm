using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.UI
{
    public class DamageNumbers : MonoBehaviour
    {
        private const float PopDuration = 0.15f;
        private const float RiseDuration = 0.9f;
        private const float FadeStart = 0.5f;
        private const float FadeDuration = 0.4f;
        private const float RiseDistance = 130f;
        private const float OvershootBack = 1.70158f;

        private readonly List<Floater> _floaters = new List<Floater>();

        [SerializeField]
        private TMP_Text _prefab;

        private RectTransform _root;
        private ObjectPool<TMP_Text> _pool;

        public void Show(Vector3 worldPosition, int amount, bool isCrit)
        {
            var mainCamera = Camera.main;
            if (!mainCamera)
            {
                return;
            }

            var screen = mainCamera.WorldToScreenPoint(worldPosition);
            if (screen.z < 0)
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(_root, screen, null, out var point);
            point.x += Random.Range(-30f, 30f);
            var label = _pool.Get();
            label.SetText("{0}", amount);
            label.fontSize = isCrit ? 76 : 46;
            label.color = isCrit ? UiPalette.Crit : UiPalette.Normal;
            var rect = (RectTransform)label.transform;
            rect.anchoredPosition = point;
            rect.localScale = Vector3.zero;
            _floaters.Add(new Floater(label, rect, point.y, isCrit ? 1.25f : 1));
        }

        private static void GetLabel(TMP_Text label)
        {
            label.gameObject.SetActive(true);
        }

        private static void ReleaseLabel(TMP_Text label)
        {
            label.gameObject.SetActive(false);
        }

        private static void DestroyLabel(TMP_Text label)
        {
            Destroy(label.gameObject);
        }

        private static float EaseOutBack(float value)
        {
            var shifted = value - 1;
            return 1 + ((OvershootBack + 1) * shifted * shifted * shifted) + (OvershootBack * shifted * shifted);
        }

        private static float EaseOutCubic(float value)
        {
            var inverse = 1 - value;
            return 1 - (inverse * inverse * inverse);
        }

        private static void Apply(Floater floater)
        {
            var pop = EaseOutBack(Mathf.Clamp01(floater.Age / PopDuration));
            floater.Rect.localScale = new Vector3(pop, pop, pop) * floater.Scale;
            var rise = EaseOutCubic(Mathf.Clamp01(floater.Age / RiseDuration));
            floater.Rect.anchoredPosition = new Vector2(
                floater.Rect.anchoredPosition.x,
                floater.StartY + (RiseDistance * rise)
            );
            floater.Label.alpha = 1 - Mathf.Clamp01((floater.Age - FadeStart) / FadeDuration);
        }

        private void Awake()
        {
            _root = (RectTransform)transform;
            _pool = new ObjectPool<TMP_Text>(CreateLabel, GetLabel, ReleaseLabel, DestroyLabel);
        }

        private void Update()
        {
            var step = Time.unscaledDeltaTime;
            for (var index = _floaters.Count - 1; index >= 0; index--)
            {
                var floater = _floaters[index];
                floater.Age += step;
                if (floater.Age >= RiseDuration)
                {
                    _pool.Release(floater.Label);
                    _floaters.RemoveAt(index);
                    continue;
                }

                _floaters[index] = floater;
                Apply(floater);
            }
        }

        private TMP_Text CreateLabel()
        {
            return Instantiate(_prefab, _root);
        }

        private struct Floater
        {
            public readonly TMP_Text Label;
            public readonly RectTransform Rect;
            public readonly float StartY;
            public readonly float Scale;
            public float Age;

            public Floater(TMP_Text label, RectTransform rect, float startY, float scale)
            {
                Label = label;
                Rect = rect;
                StartY = startY;
                Scale = scale;
                Age = 0;
            }
        }
    }
}
