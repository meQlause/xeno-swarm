using UnityEngine;

namespace ALS.Enemies
{
    public class CrawlerCorpse
    {
        private readonly CrawlerPose _pose;
        private readonly CrawlerEffects _effects;
        private readonly float _seconds;
        private float _remaining;

        public CrawlerCorpse(CrawlerPose pose, CrawlerEffects effects, float seconds)
        {
            _pose = pose;
            _effects = effects;
            _seconds = seconds;
        }

        public void Begin()
        {
            _remaining = _seconds;
        }

        public bool Tick(float deltaTime, Transform body)
        {
            _remaining -= deltaTime;
            if (_pose.HasLaunchEnded)
            {
                var visual = body.position + body.TransformVector(_pose.Offset);
                _pose.Land();
                _effects.Death.Play(visual, Quaternion.identity);
                _effects.Gibs.Play(visual, Quaternion.identity);
            }

            return _remaining <= 0f;
        }
    }
}
