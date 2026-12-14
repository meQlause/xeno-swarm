using ALS.Enemies;
using ALS.Navigation;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class StoryRadar : MonoBehaviour
    {
        [SerializeField]
        private float _radarRange = 45f;

        [SerializeField]
        private float _terrainRange = 36f;

        private RadarHudView _view;
        private ChapterDirector _chapter;
        private BossSpawner _bosses;
        private Transform _player;
        private Transform _cameraTransform;

        public static void Attach(Transform hudParent, SkillWorld world, Transform player, FlowFieldService navigation)
        {
            var view = RadarHudView.Create(hudParent);
            var radar = view.gameObject.AddComponent<StoryRadar>();
            var mainCamera = Camera.main;
            StoryMap.Attach((RectTransform)view.transform, world, player);
            radar._view = view;
            radar._chapter = world.Chapter;
            radar._bosses = world.Bosses;
            radar._player = player;
            radar._cameraTransform = mainCamera != null ? mainCamera.transform : null;
            if (navigation != null)
            {
                view.SetTerrainSource(navigation.IsWalkableAt);
            }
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
            var hasTarget = ChapterObjective.TryFind(_chapter, _bosses, playerPosition, out var targetPosition);
            var sample = hasTarget
                ? RadarMath.Project(playerPosition, targetPosition, cameraYaw, _radarRange)
                : RadarSample.None;
            _view.UpdateTerrain(playerPosition, cameraYaw, _terrainRange);
            _view.SetState(playerAngle, sample);
        }
    }
}
