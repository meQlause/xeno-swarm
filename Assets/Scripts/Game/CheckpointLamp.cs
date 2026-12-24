using DG.Tweening;
using UnityEngine;

namespace ALS.Game
{
    public sealed class CheckpointLamp : MonoBehaviour
    {
        private CheckpointFeel _feel;
        private Light _light;

        public static CheckpointLamp Create(Transform place, CheckpointFeel feel, bool isReached)
        {
            var node = new GameObject("CheckpointLamp");
            node.transform.SetParent(place, false);
            node.transform.localPosition = Vector3.up * feel.LampHeight;
            var lamp = node.AddComponent<CheckpointLamp>();
            lamp._feel = feel;
            lamp._light = node.AddComponent<Light>();
            lamp._light.type = LightType.Point;
            lamp._light.range = feel.LampRange;
            lamp.Settle(isReached);
            return lamp;
        }

        public void Flash()
        {
            _light.DOKill();
            _light.color = _feel.SavedColor;
            DOTween
                .Sequence()
                .SetTarget(_light)
                .SetLink(gameObject)
                .Append(_light.DOIntensity(_feel.FlashIntensity, _feel.FlashSeconds))
                .Append(_light.DOIntensity(_feel.DimIntensity, _feel.FlashSeconds * 2f));
        }

        private void Settle(bool isReached)
        {
            _light.color = isReached ? _feel.SavedColor : _feel.WaitingColor;
            _light.intensity = _feel.DimIntensity;
            if (!isReached)
            {
                _light
                    .DOIntensity(_feel.WaitingIntensity, _feel.BreathSeconds)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetLink(gameObject);
            }
        }
    }
}
