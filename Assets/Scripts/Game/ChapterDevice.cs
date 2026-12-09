using ALS.Combat;
using ALS.Core;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public sealed class ChapterDevice : MonoBehaviour, IDamageable
    {
        [SerializeField]
        private string _key;

        [SerializeField]
        private string[] _requires;

        [SerializeField]
        private string _prompt;

        [SerializeField]
        private string _message;

        [SerializeField]
        private float _reach;

        [SerializeField]
        private bool _needsShot;

        [SerializeField]
        private GameObject _hideOnActivation;

        [SerializeField]
        private GameObject _showOnActivation;

        private StoryProgress _progress;
        private BannerView _banner;
        private Collider _target;
        private bool _wasNear;

        public void Bind(StoryProgress progress, BannerView banner)
        {
            _progress = progress;
            _banner = banner;
            _target = _needsShot ? GetComponent<Collider>() : null;
            SetVisuals(progress.IsCompleted(_key));
        }

        public void Tick(Vector3 target)
        {
            if (_progress.IsCompleted(_key))
            {
                return;
            }

            var near = (target - transform.position).sqrMagnitude <= _reach * _reach;
            if (near && !_needsShot && IsReady())
            {
                Activate();
            }
            else if (near && !_wasNear && !string.IsNullOrWhiteSpace(_prompt))
            {
                _banner.Show(_prompt);
            }

            _wasNear = near;
        }

        public void ReceiveDamage(DamageInfo info)
        {
            if (info.Amount > 0 && _needsShot && _progress != null && !_progress.IsCompleted(_key) && IsReady())
            {
                Activate();
            }
        }

        private bool IsReady()
        {
            foreach (var key in _requires)
            {
                if (!_progress.IsCompleted(key))
                {
                    return false;
                }
            }

            return true;
        }

        private void Activate()
        {
            _progress.Complete(_key);
            SetVisuals(true);
            if (!string.IsNullOrWhiteSpace(_message))
            {
                _banner.Show(_message);
            }
        }

        private void SetVisuals(bool active)
        {
            if (_target != null)
            {
                _target.enabled = !active;
            }

            if (_hideOnActivation != null)
            {
                _hideOnActivation.SetActive(!active);
            }

            if (_showOnActivation != null)
            {
                _showOnActivation.SetActive(active);
            }
        }
    }
}
