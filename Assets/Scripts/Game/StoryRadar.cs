using ALS.Enemies;
using ALS.Navigation;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class StoryRadar : MonoBehaviour
    {
        [SerializeField]
        private float _range = 34f;

        private RadarHudView _view;
        private ChapterDirector _chapter;
        private BossSpawner _bosses;
        private AlienSight _sight;
        private Transform _player;
        private Transform _cameraTransform;
        private RadarPin _workbench;
        private RadarPin _goal;
        private RadarPin _boss;
        private GoalLineView _goalLine;

        public static void Attach(Transform hudParent, SkillWorld world, Transform player, FlowFieldService navigation)
        {
            var view = RadarHudView.Create(hudParent);
            var radar = view.gameObject.AddComponent<StoryRadar>();
            var mainCamera = Camera.main;
            StoryMap.Attach(view, world, player);
            radar._view = view;
            radar._chapter = world.Chapter;
            radar._bosses = world.Bosses;
            radar._sight = new AlienSight(world.Burrows);
            radar._player = player;
            radar._cameraTransform = mainCamera != null ? mainCamera.transform : null;
            radar._workbench = view.AddPin(MapIconKind.Workbench);
            radar._goal = view.AddPin(MapIconKind.Goal);
            radar._goalLine = GoalLineView.Create(hudParent);
            radar._boss = view.AddPin(MapIconKind.Boss);
            if (navigation != null)
            {
                view.SetTerrainSource(navigation.IsWalkableAt);
            }
        }

        private void LateUpdate()
        {
            var cameraYaw = _cameraTransform != null ? _cameraTransform.eulerAngles.y : 0f;
            var lens = new RadarLens(_player.position, cameraYaw, _range);
            _view.Render(lens, _player.eulerAngles.y, _sight.Look());
            var hasTarget = ChapterObjective.TryFind(_chapter, _bosses, lens.Center, out var target);
            var sample = hasTarget ? lens.Project(target) : RadarSample.None;
            var isBoss = hasTarget && _bosses.TryGetActivePosition(out _);
            _goal.Set(isBoss ? RadarSample.None : sample);
            _boss.Set(isBoss ? sample : RadarSample.None);
            _view.ShowDistance(sample);
            _goalLine.Set(_chapter.Route.Goal);
            var hasBench = WorkbenchCompass.TryFindNearest(_chapter.Checkpoints, lens.Center, out var bench);
            _workbench.Set(hasBench ? lens.Project(bench) : RadarSample.None);
        }
    }
}
