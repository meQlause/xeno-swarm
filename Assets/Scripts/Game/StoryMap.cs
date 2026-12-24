using ALS.Core;
using ALS.Enemies;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class StoryMap : MonoBehaviour
    {
        private ChapterDirector _chapter;
        private BossSpawner _bosses;
        private TimeScaleController _scale;
        private Transform _player;
        private MapGrid _grid;
        private MapView _view;
        private HudCurtain _curtain;

        public static void Attach(RadarHudView radar, SkillWorld world, Transform player)
        {
            var map = radar.gameObject.AddComponent<StoryMap>();
            map._chapter = world.Chapter;
            map._bosses = world.Bosses;
            map._scale = world.Scale;
            map._player = player;
            var asset = Resources.Load<TextAsset>("Story/" + world.Chapter.ChapterId.Replace("ch", "map"));
            map._grid = MapGrid.FromJson(asset != null ? asset.text : null);
            map._view = MapView.Create();
            map._curtain = new HudCurtain(radar.GetComponentInParent<Canvas>().rootCanvas);
            map._view.Closed += map.Close;
            radar.AddMapOpener(map.Open);
        }

        private void Open()
        {
            var yaw = Camera.main.transform.eulerAngles.y;
            _scale.Request(TimeScaleSource.Map, 0f);
            _curtain.Set(true);
            _view.Open(_grid, yaw, _chapter.Route.Goal);
            foreach (var checkpoint in _chapter.Checkpoints)
            {
                var isReached = _chapter.Track.IsReached(checkpoint.CheckpointId);
                _view.Mark(MapIconKind.Workbench, checkpoint.transform.position, isReached);
            }

            foreach (var zone in _chapter.Zones)
            {
                if (zone.IsExit)
                {
                    _view.Mark(MapIconKind.Exit, zone.transform.position, true);
                }
            }

            MarkGoal();
            _view.MarkPlayer(_player.position, RadarMath.PlayerArrowAngle(_player.eulerAngles.y, yaw));
        }

        private void MarkGoal()
        {
            if (!ChapterObjective.TryFind(_chapter, _bosses, _player.position, out var target))
            {
                return;
            }

            var isBoss = _bosses.TryGetActivePosition(out _);
            var distance = Vector3.ProjectOnPlane(target - _player.position, Vector3.up).magnitude;
            _view.MarkGoal(isBoss ? MapIconKind.Boss : MapIconKind.Goal, target, RadarMath.DisplayMeters(distance));
        }

        private void Close()
        {
            _view.Hide();
            _curtain.Set(false);
            _scale.Release(TimeScaleSource.Map);
        }

        private void OnDestroy() => _scale?.Release(TimeScaleSource.Map);
    }
}
