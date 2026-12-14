using ALS.Core;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class StoryRoute : MonoBehaviour
    {
        private const string Folder = "Story/";
        private const string Prefix = "Tujuan: ";
        private const string SightPrefix = "see:";
        private const float Interval = 0.25f;
        private const float ProbeHeight = 40f;

        private RouteStep[] _steps;
        private StoryProgress _progress;
        private BannerView _banner;
        private StoryCutscenes _cutscenes;
        private CutsceneData _data;
        private Transform _player;
        private GameObject _ghost;
        private int _current = -1;
        private int _announced = -1;
        private float _wait;

        public string Goal => _current < 0 ? string.Empty : _steps[_current].Text;

        public static StoryRoute Create(string chapter, BannerView banner, Transform player, StoryCutscenes cutscenes)
        {
            var route = new GameObject("StoryRoute").AddComponent<StoryRoute>();
            var asset = Resources.Load<TextAsset>(Folder + chapter.Replace("ch", "route"));
            route._steps = RouteScript.FromJson(asset != null ? asset.text : null).Steps;
            route._data = Resources.Load<CutsceneData>(Folder + "CutsceneData");
            route._banner = banner;
            route._player = player;
            route._cutscenes = cutscenes;
            return route;
        }

        public void Bind(StoryProgress progress) => _progress = progress;

        public bool TryTarget(out Vector3 target)
        {
            var step = _current < 0 ? null : _steps[_current];
            target = step == null ? default : new Vector3(step.WorldX, _player.position.y, step.WorldZ);
            return step != null;
        }

        private void Update()
        {
            _wait -= Time.deltaTime;
            if (_wait > 0f || _progress == null)
            {
                return;
            }

            _wait = Interval;
            Advance();
            Haunt();
        }

        private void Advance()
        {
            _current = RouteRules.Current(_steps, _progress.IsCompleted);
            if (_current == _announced || _cutscenes.IsBusy)
            {
                return;
            }

            _announced = _current;
            if (_current >= 0)
            {
                _banner.Show(Prefix + _steps[_current].Text);
            }
        }

        private void Haunt()
        {
            if (!TryTarget(out var spot) || !_steps[_current].IsGhost)
            {
                Vanish();
                return;
            }

            if (_ghost == null)
            {
                Appear(spot);
            }

            var away = spot - _player.position;
            var isNear = away.sqrMagnitude <= _data.GhostReach * _data.GhostReach;
            if (isNear && !_cutscenes.IsBusy)
            {
                var key = _steps[_current].Key;
                Vanish();
                _progress.Complete(key);
                _cutscenes.TryNarrate(key);
            }
        }

        private void Appear(Vector3 spot)
        {
            var from = spot + (Vector3.up * ProbeHeight);
            var ignore = QueryTriggerInteraction.Ignore;
            if (Physics.Raycast(from, Vector3.down, out var hit, ProbeHeight * 2f, ~0, ignore))
            {
                var facing = Quaternion.LookRotation(Vector3.ProjectOnPlane(_player.position - spot, Vector3.up));
                _ghost = Instantiate(_data.Ghost, hit.point, facing);
                var glow = _ghost.AddComponent<Light>();
                glow.color = _data.GhostColor;
                glow.range = _data.GhostReach * 2f;
                glow.intensity = _data.GhostGlow;
                _cutscenes.TryNarrate(SightPrefix + _steps[_current].Key, hit.point);
            }
        }

        private void Vanish()
        {
            if (_ghost != null)
            {
                Destroy(_ghost);
                _ghost = null;
            }
        }
    }
}
