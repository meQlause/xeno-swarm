using ALS.Enemies;
using ALS.Map;
using ALS.Navigation;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class WaveRadar : MonoBehaviour
    {
        private const string AliensLeftFormat = "{0} LEFT";
        private const string NextWaveFormat = "NEXT {0}";

        [SerializeField]
        private float _range = 22f;

        private RadarHudView _view;
        private SupplyDropPod _pod;
        private BossSpawner _bosses;
        private Transform _player;
        private Transform _cameraTransform;
        private AlienSight _sight;
        private WaveDirector _director;
        private RadarPin _supplyPin;
        private RadarPin _bossPin;
        private RadarPin _teammatePin;

        public Transform Teammate { get; set; }

        public static WaveRadar Attach(Transform hudParent, Transform player, FlowFieldService navigation)
        {
            var view = RadarHudView.Create(hudParent);
            var radar = view.gameObject.AddComponent<WaveRadar>();
            var mainCamera = Camera.main;
            radar._view = view;
            radar._supplyPin = view.AddPin(MapIconKind.Supply);
            radar._teammatePin = view.AddPin(MapIconKind.Teammate);
            radar._bossPin = view.AddPin(MapIconKind.Boss);
            radar._player = player;
            radar._cameraTransform = mainCamera != null ? mainCamera.transform : null;
            if (navigation != null)
            {
                view.SetTerrainSource(navigation.IsWalkableAt);
            }

            return radar;
        }

        public static bool TryPickTarget(Vector3? podPosition, Vector3? bossPosition, out Vector3 targetPosition)
        {
            if (podPosition.HasValue)
            {
                targetPosition = podPosition.Value;
                return true;
            }

            if (bossPosition.HasValue)
            {
                targetPosition = bossPosition.Value;
                return true;
            }

            targetPosition = default;
            return false;
        }

        public void BindTargets(SupplyDropPod pod, BossSpawner bosses, BurrowSpawner burrows)
        {
            _pod = pod;
            _bosses = bosses;
            _sight = new AlienSight(burrows);
            _director = burrows.Director;
        }

        public void WatchGhosts(GhostField ghosts) => _sight.Ghosts = ghosts;

        private static RadarSample Project(Vector3? place, RadarLens lens) =>
            place.HasValue ? lens.Project(place.Value) : RadarSample.None;

        private void LateUpdate()
        {
            var cameraYaw = _cameraTransform != null ? _cameraTransform.eulerAngles.y : 0f;
            var lens = new RadarLens(_player.position, cameraYaw, _range);
            _view.Render(lens, _player.eulerAngles.y, _sight.Look());
            Vector3? pod = _pod != null && _pod.IsAvailable ? _pod.LandingPosition : null;
            Vector3? boss = _bosses.TryGetActivePosition(out var place) ? place : null;
            _supplyPin.Set(Project(pod, lens));
            _bossPin.Set(Project(boss, lens));
            _teammatePin.Set(Teammate != null ? lens.Project(Teammate.position) : RadarSample.None);
            ShowChip(TryPickTarget(pod, boss, out var target) ? lens.Project(target) : RadarSample.None);
        }

        private void ShowChip(RadarSample target)
        {
            if (!target.HasTarget && _director.State == WaveState.Break)
            {
                _view.ShowCount(NextWaveFormat, Mathf.CeilToInt(_director.BreakLeft));
                return;
            }

            if (!target.HasTarget && _director.Remaining > 0)
            {
                _view.ShowCount(AliensLeftFormat, _director.Remaining);
                return;
            }

            _view.ShowDistance(target);
        }
    }
}
