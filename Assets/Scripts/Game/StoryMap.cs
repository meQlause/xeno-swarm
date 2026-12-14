using ALS.Core;
using ALS.Enemies;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class StoryMap : MonoBehaviour
    {
        private const float TargetSize = 34f;
        private const float CheckpointSize = 20f;

        private ChapterDirector _chapter;
        private BossSpawner _bosses;
        private TimeScaleController _scale;
        private Transform _player;
        private MapGrid _grid;
        private MapView _view;

        public static void Attach(RectTransform radar, SkillWorld world, Transform player)
        {
            var map = radar.gameObject.AddComponent<StoryMap>();
            map._chapter = world.Chapter;
            map._bosses = world.Bosses;
            map._scale = world.Scale;
            map._player = player;
            var asset = Resources.Load<TextAsset>("Story/" + world.Chapter.ChapterId.Replace("ch", "map"));
            map._grid = MapGrid.FromJson(asset != null ? asset.text : null);
            map._view = MapView.Create();
            map._view.Closed += map.Close;
            MapView.AddOpener(radar, map.Open);
        }

        private void Open()
        {
            var yaw = Camera.main.transform.eulerAngles.y;
            _scale.Request(TimeScaleSource.Map, 0f);
            _view.Open(_grid, yaw);
            _view.SetGoal(_chapter.Route.Goal);
            foreach (var checkpoint in _chapter.Checkpoints)
            {
                var isReached = _chapter.Track.IsReached(checkpoint.CheckpointId);
                _view.Mark(checkpoint.transform.position, isReached ? Color.gray : Color.white, CheckpointSize);
            }

            foreach (var zone in _chapter.Zones)
            {
                if (zone.IsExit)
                {
                    _view.Mark(zone.transform.position, Color.green, TargetSize);
                }
            }

            if (ChapterObjective.TryFind(_chapter, _bosses, _player.position, out var target))
            {
                _view.Mark(target, new Color(1f, 0.78f, 0.16f), TargetSize);
            }

            _view.MarkPlayer(_player.position, RadarMath.PlayerArrowAngle(_player.eulerAngles.y, yaw));
        }

        private void Close()
        {
            _view.gameObject.SetActive(false);
            _scale.Release(TimeScaleSource.Map);
        }

        private void OnDestroy() => _scale?.Release(TimeScaleSource.Map);
    }
}
