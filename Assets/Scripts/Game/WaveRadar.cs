using ALS.Enemies;
using ALS.Map;
using ALS.Navigation;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class WaveRadar : MonoBehaviour
    {
        private static readonly Color _teammateColor = new Color32(120, 255, 150, 255);

        [SerializeField]
        private float _radarRange = 45f;

        [SerializeField]
        private float _terrainRange = 36f;

        private RadarHudView _view;
        private SupplyDropPod _pod;
        private BossSpawner _bosses;
        private Transform _player;
        private Transform _cameraTransform;
        private RadarMarker _teammateMarker;

        public Transform Teammate { get; set; }

        public static WaveRadar Attach(Transform hudParent, Transform player, FlowFieldService navigation)
        {
            var view = RadarHudView.Create(hudParent);
            var radar = view.gameObject.AddComponent<WaveRadar>();
            var mainCamera = Camera.main;
            radar._view = view;
            radar._teammateMarker = view.CreateMarker(_teammateColor);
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

        public void BindTargets(SupplyDropPod pod, BossSpawner bosses)
        {
            _pod = pod;
            _bosses = bosses;
        }

        private RadarSample ProjectTeammate(Vector3 playerPosition, float cameraYaw)
        {
            return Teammate == null
                ? RadarSample.None
                : RadarMath.Project(playerPosition, Teammate.position, cameraYaw, _radarRange);
        }

        private void LateUpdate()
        {
            if (_view == null || _player == null)
            {
                return;
            }

            var playerPosition = _player.position;
            var cameraYaw = _cameraTransform != null ? _cameraTransform.eulerAngles.y : 0f;
            var playerAngle = RadarMath.PlayerArrowAngle(_player.eulerAngles.y, cameraYaw);
            Vector3? podPos = _pod != null && _pod.IsAvailable ? _pod.LandingPosition : null;
            Vector3? bossPos = _bosses != null && _bosses.TryGetActivePosition(out var boss) ? boss : null;
            var hasTarget = TryPickTarget(podPos, bossPos, out var targetPosition);
            var sample = hasTarget
                ? RadarMath.Project(playerPosition, targetPosition, cameraYaw, _radarRange)
                : RadarSample.None;
            _view.UpdateTerrain(playerPosition, cameraYaw, _terrainRange);
            _teammateMarker.Set(ProjectTeammate(playerPosition, cameraYaw));
            _view.SetState(playerAngle, sample);
        }
    }
}
